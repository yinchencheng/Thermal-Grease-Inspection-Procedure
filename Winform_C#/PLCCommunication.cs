using HslCommunication;
using HslCommunication.Core;
using HslCommunication.Core.Device;
using HslCommunication.ModBus;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace LjdCSSampleApp
{
    internal class PLCCommunication : IDisposable
    {
        private static readonly object _lockObject = new object();
        public static DeviceTcpNet _networkTcpDevice;
        public static bool _plcConnectResult = false;
        private static bool _isDisposed = false;
        private static CancellationTokenSource _cancellationTokenSource;

        // 连接配置
        private static int _reconnectInterval = 60000; // 重连间隔
        private static int _heartbeatInterval = 3000; // 心跳间隔
        private static int _connectTimeout = 200;    // 连接超时

        public PLCCommunication()
        {
            InitializeParameters();
            StartCommunicationThreads();
        }

        /// <summary>
        /// 初始化参数
        /// </summary>
        private void InitializeParameters()
        {
            try
            {
                Parameters.plcParams = XMLHelper.BackSerialize<Parameters.PLCParams>("Parameters/PLCParams.xml");
            }
            catch
            {
                Parameters.plcParams = new Parameters.PLCParams();
                XMLHelper.serialize<Parameters.PLCParams>(Parameters.plcParams, "Parameters/PLCParams.xml");
            }

            _cancellationTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// 启动通信线程
        /// </summary>
        private void StartCommunicationThreads()
        {
            // PLC连接线程
            Thread connectThread = new Thread(async () => await PLCConnectLoopAsync(_cancellationTokenSource.Token))
            {
                IsBackground = true,
                Name = "PLC_Connect_Thread"
            };
            connectThread.Start();

            // PLC读取心跳线程
            Thread readThread = new Thread(async () => await PLCReadLoopAsync(_cancellationTokenSource.Token))
            {
                IsBackground = true,
                Name = "PLC_Read_Thread"
            };
            readThread.Start();
        }

        /// <summary>
        /// PLC连接循环
        /// </summary>
        private async Task PLCConnectLoopAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested && !_isDisposed)
            {
                try
                {
                    if (!_plcConnectResult)
                    {
                        await AttemptPLCConnectionAsync();
                    }

                    await Task.Delay(_reconnectInterval, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    // 任务被取消，正常退出
                    break;
                }
                catch (Exception ex)
                {
                    Frm_主窗体.logger.Error($"PLC连接循环异常: {ex.Message}", false);
                    await Task.Delay(_reconnectInterval, cancellationToken);
                }
            }
        }

        /// <summary>
        /// 尝试连接PLC
        /// </summary>
        private async Task<bool> AttemptPLCConnectionAsync()
        {
            lock (_lockObject)
            {
                if (_plcConnectResult) return true;

                try
                {
                    // 清理之前的连接
                    _networkTcpDevice?.Dispose();
                    _networkTcpDevice = null;

                    // 创建新的Modbus TCP客户端
                    var client = new ModbusTcpNet
                    {
                        IpAddress = Parameters.communication.PlcIpAddress,
                        Port = Parameters.communication.PlcIpPort,
                        Station = 0x01,
                        AddressStartWithZero = true,
                        IsStringReverse = true,
                        DataFormat = DataFormat.CDAB,
                        ConnectTimeOut = _connectTimeout
                    };

                    _networkTcpDevice = client;

                    // 尝试连接
                    var connectResult = _networkTcpDevice.ConnectServer();
                    _plcConnectResult = connectResult.IsSuccess;

                    if (_plcConnectResult)
                    {
                        Frm_主窗体.logger.Success($"PLC连接成功, IP: {Parameters.communication.PlcIpAddress}, Port: {Parameters.communication.PlcIpPort}", false);
                        return true;
                    }
                    else
                    {
                        Frm_主窗体.logger.Error($"PLC连接失败, IP: {Parameters.communication.PlcIpAddress}, Port: {Parameters.communication.PlcIpPort} - {connectResult.ToMessageShowString()}", false);
                        CleanupConnection();
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    Frm_主窗体.logger.Error($"PLC连接异常: {ex.Message}", false);
                    CleanupConnection();
                    return false;
                }
            }
        }

        /// <summary>
        /// PLC读取和心跳循环
        /// </summary>
        private async Task PLCReadLoopAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested && !_isDisposed)
            {
                try
                {
                    if (_plcConnectResult && _networkTcpDevice != null)
                    {
                        await ExecuteHeartbeatAsync();
                    }

                    await Task.Delay(_heartbeatInterval, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    // 任务被取消，正常退出
                    break;
                }
                catch (Exception ex)
                {
                    Frm_主窗体.logger.Error($"PLC心跳循环异常: {ex.Message}", false);
                    await Task.Delay(_heartbeatInterval, cancellationToken);
                }
            }
        }

        /// <summary>
        /// 执行心跳检测
        /// </summary>
        private async Task ExecuteHeartbeatAsync()
        {
            if (string.IsNullOrEmpty(Parameters.plcParams.HeartBeatAdd))
            {
                // 如果没有配置心跳地址，使用简单的连接检查
                await PerformConnectionCheckAsync();
                return;
            }

            try
            {
                //// 写入心跳信号 1
                //var writeResult1 = _networkTcpDevice.Write(Parameters.plcParams.HeartBeatAdd, 1);
                //if (!writeResult1.IsSuccess)
                //{
                //    HandleConnectionLost($"心跳写入失败: {writeResult1.ToMessageShowString()}");
                //    return;
                //}

                //await Task.Delay(1000); // 等待1秒

                //// 写入心跳信号 0
                //var writeResult2 = _networkTcpDevice.Write(Parameters.plcParams.HeartBeatAdd, 0);
                //if (!writeResult2.IsSuccess)
                //{
                //    HandleConnectionLost($"心跳写入失败: {writeResult2.ToMessageShowString()}");
                //    return;
                //}

                //// 心跳成功，更新连接状态
                //_plcConnectResult = true;
            }
            catch (Exception ex)
            {
                HandleConnectionLost($"心跳执行异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 执行连接检查
        /// </summary>
        private async Task PerformConnectionCheckAsync()
        {
            try
            {
                // 简单的读取测试来检查连接
                var testResult = _networkTcpDevice.ReadUInt16("D0");
                _plcConnectResult = testResult.IsSuccess;

                if (!_plcConnectResult)
                {
                    HandleConnectionLost("连接检查失败");
                }
            }
            catch (Exception ex)
            {
                HandleConnectionLost($"连接检查异常: {ex.Message}");
            }

            await Task.Delay(_heartbeatInterval);
        }

        /// <summary>
        /// 处理连接丢失
        /// </summary>
        private void HandleConnectionLost(string reason)
        {
            Frm_主窗体.logger.Warning($"PLC连接丢失: {reason}", false);
            _plcConnectResult = false;
            CleanupConnection();
        }

        /// <summary>
        /// 清理连接资源
        /// </summary>
        private static void CleanupConnection()
        {
            lock (_lockObject)
            {
                try
                {
                    _networkTcpDevice?.Dispose();
                    _networkTcpDevice = null;
                }
                catch (Exception ex)
                {
                    Frm_主窗体.logger.Error($"清理PLC连接资源异常: {ex.Message}", false);
                }
            }
        }

        /// <summary>
        /// 读取PLC双字数据
        /// </summary>
        public static double PlcReadDouble(string readAddress)
        {
            if (!_plcConnectResult || _networkTcpDevice == null)
            {
                Frm_主窗体.logger.Warning("PLC未连接，无法读取数据", false);
                return -1;
            }

            lock (_lockObject)
            {
                try
                {
                    var result = _networkTcpDevice.ReadDouble(readAddress);
                    if (result.IsSuccess)
                    {
                        return result.Content;
                    }
                    else
                    {
                        Frm_主窗体.logger.Error($"读取PLC数据失败: {result.ToMessageShowString()}", false);
                        _plcConnectResult = false;
                        return -1;
                    }
                }
                catch (Exception ex)
                {
                    Frm_主窗体.logger.Error($"读取PLC数据异常: {ex.Message}", false);
                    _plcConnectResult = false;
                    return -1;
                }
            }
        }

        /// <summary>
        /// 写入PLC双字数据
        /// </summary>
        public static bool PlcWriteDouble(string address, double value)
        {
            if (!_plcConnectResult || _networkTcpDevice == null)
            {
                Frm_主窗体.logger.Warning("PLC未连接，无法写入数据", false);
                return false;
            }

            lock (_lockObject)
            {
                try
                {
                    var result = _networkTcpDevice.Write(address, value);
                    if (!result.IsSuccess)
                    {
                        Frm_主窗体.logger.Error($"写入PLC数据失败: {result.ToMessageShowString()}", false);
                        _plcConnectResult = false;
                    }
                    return result.IsSuccess;
                }
                catch (Exception ex)
                {
                    Frm_主窗体.logger.Error($"写入PLC数据异常: {ex.Message}", false);
                    _plcConnectResult = false;
                    return false;
                }
            }
        }

        /// <summary>
        /// 写入PLC布尔数据
        /// </summary>
        public static bool PlcWriteBool(string address, bool value)
        {
            if (!_plcConnectResult || _networkTcpDevice == null)
            {
                Frm_主窗体.logger.Warning("PLC未连接，无法写入数据", false);
                return false;
            }

            lock (_lockObject)
            {
                try
                {
                    var result = _networkTcpDevice.Write(address, value);
                    if (!result.IsSuccess)
                    {
                        Frm_主窗体.logger.Error($"写入PLC布尔数据失败: {result.ToMessageShowString()}", false);
                        _plcConnectResult = false;
                    }
                    return result.IsSuccess;
                }
                catch (Exception ex)
                {
                    Frm_主窗体.logger.Error($"写入PLC布尔数据异常: {ex.Message}", false);
                    _plcConnectResult = false;
                    return false;
                }
            }
        }

        /// <summary>
        /// 获取PLC连接状态
        /// </summary>
        public static bool GetConnectionStatus()
        {
            return _plcConnectResult && _networkTcpDevice != null;
        }

        /// <summary>
        /// 手动重连PLC
        /// </summary>
        public static void ManualReconnect()
        {
            _plcConnectResult = false;
            CleanupConnection();
            Frm_主窗体.logger.Info("手动触发PLC重连", false);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed) return;

            _isDisposed = true;
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();

            CleanupConnection();

            Thread.Sleep(100); // 给线程一些时间退出
        }
    }
}