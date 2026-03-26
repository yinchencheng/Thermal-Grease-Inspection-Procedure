using LjdCSSampleApp;
using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Timers;

public class SerialPortManager : IDisposable
{
    private SerialPort _serialPort;
    private bool _isConnected = false;
    private System.Timers.Timer _reconnectTimer;
    private int _reconnectAttempts = 0;
    private readonly object _lockObject = new object();

    // 自动重连配置
    public int MaxReconnectAttempts { get; set; } = 10; // 最大重连次数
    public int ReconnectInterval { get; set; } = 5000; // 重连间隔(毫秒)
    public bool AutoReconnectEnabled { get; set; } = true; // 是否启用自动重连

    // 当前连接信息
    private string _targetPortName;
    private int _targetBaudRate;

    // 串口连接事件
    public event EventHandler<string> DataReceived;
    public event EventHandler<string> ConnectionStatusChanged;
    public event EventHandler<string> ReconnectAttempt; // 重连尝试事件
    public event EventHandler<string> ErrorOccurred; // 错误事件

    public SerialPortManager()
    {
        _serialPort = new SerialPort();
        ConfigureDefaultSettings();
        InitializeReconnectTimer();
    }

    /// <summary>
    /// 配置默认串口设置
    /// </summary>
    private void ConfigureDefaultSettings()
    {
        _serialPort.BaudRate = 9600;
        _serialPort.DataBits = 8;
        _serialPort.StopBits = StopBits.One;
        _serialPort.Parity = Parity.None;
        _serialPort.Handshake = Handshake.None;
        _serialPort.ReadTimeout = 1000;
        _serialPort.WriteTimeout = 1000;
        //_serialPort.ReceivedBytesThreshold = Parameters.systemParam._CodeLength;

        // 注册数据接收事件
        _serialPort.DataReceived += SerialPort_DataReceived;
        _serialPort.ErrorReceived += SerialPort_ErrorReceived;
    }

    /// <summary>
    /// 初始化重连定时器
    /// </summary>
    private void InitializeReconnectTimer()
    {
        _reconnectTimer = new System.Timers.Timer();
        _reconnectTimer.Elapsed += OnReconnectTimerElapsed;
        _reconnectTimer.AutoReset = false; // 单次触发，避免重叠执行
    }

    /// <summary>
    /// 重连定时器事件处理
    /// </summary>
    private void OnReconnectTimerElapsed(object sender, ElapsedEventArgs e)
    {
        if (AutoReconnectEnabled && !_isConnected)
        {
            AttemptReconnect();
        }
    }

    /// <summary>
    /// 尝试自动重连
    /// </summary>
    private void AttemptReconnect()
    {
        lock (_lockObject)
        {
            if (_isConnected) return;

            _reconnectAttempts++;

            if (_reconnectAttempts > MaxReconnectAttempts)
            {
                OnErrorOccurred($"达到最大重连次数({MaxReconnectAttempts})，停止自动重连。请排查故障后重新尝试！！！");
                StopReconnectTimer();
                return;
            }

            ReconnectAttempt?.Invoke(this, $"尝试第 {_reconnectAttempts} 次重连...");

            // 检查端口是否仍然可用
            if (!IsPortAvailable(_targetPortName))
            {
                OnConnectionStatusChanged($"串口 {_targetPortName} 不可用，等待下次重试");
                StartReconnectTimer();
                return;
            }

            // 执行重连
            bool success = InternalConnect(_targetPortName, _targetBaudRate);

            if (!success)
            {
                // 重连失败，继续下一次尝试
                StartReconnectTimer();
            }
            else
            {
                // 重连成功，重置计数器
                _reconnectAttempts = 0;
                StopReconnectTimer();
            }
        }
    }

    /// <summary>
    /// 检查串口是否可用
    /// </summary>
    private bool IsPortAvailable(string portName)
    {
        try
        {
            string[] availablePorts = SerialPort.GetPortNames();
            foreach (string port in availablePorts)
            {
                if (port.Equals(portName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 连接串口
    /// </summary>
    public bool Connect(string portName, int baudRate = 9600)
    {
        _targetPortName = portName;
        _targetBaudRate = baudRate;
        _reconnectAttempts = 0;

        return InternalConnect(portName, baudRate);
    }

    /// <summary>
    /// 内部连接方法
    /// </summary>
    private bool InternalConnect(string portName, int baudRate)
    {
        try
        {
            if (_isConnected)
                Disconnect();

            _serialPort.PortName = portName;
            _serialPort.BaudRate = baudRate;

            _serialPort.Open();
            _isConnected = true;

            Frm_主窗体.logger.Success($"已连接到 {portName}，波特率 {baudRate}",false);
            return true;
        }
        catch (Exception ex)
        {
            _isConnected = false;
            string errorMessage = $"连接失败: {ex.Message}";
            OnConnectionStatusChanged(errorMessage);
            OnErrorOccurred(errorMessage);
            return false;
        }
    }

    /// <summary>
    /// 断开串口连接
    /// </summary>
    public void Disconnect()
    {
        // 停止自动重连
        AutoReconnectEnabled = false;
        StopReconnectTimer();
        try
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                _isConnected = false;
                OnConnectionStatusChanged("串口已断开");
            }
        }
        catch (Exception ex)
        {
            OnConnectionStatusChanged($"断开连接时出错: {ex.Message}");
        }
    }

    /// <summary>
    /// 强制断开并重新启用自动重连
    /// </summary>
    public void DisconnectAndReconnect()
    {
        Disconnect();
        AutoReconnectEnabled = true;
        StartReconnectTimer();
    }

    /// <summary>
    /// 发送字符串数据（带连接检查）
    /// </summary>
    public bool SendData(string data)
    {
        if (!_isConnected || !_serialPort.IsOpen)
        {
            OnConnectionStatusChanged("串口未连接，无法发送数据");

            // 如果启用了自动重连，触发重连过程
            if (AutoReconnectEnabled)
            {
                OnConnectionLost();
            }
            return false;
        }

        try
        {
            _serialPort.Write(data);
            return true;
        }
        catch (Exception ex)
        {
            OnConnectionStatusChanged($"发送数据失败: {ex.Message}");

            // 发送失败时触发重连
            if (AutoReconnectEnabled)
            {
                OnConnectionLost();
            }
            return false;
        }
    }

    /// <summary>
    /// 发送字节数组数据（带连接检查）
    /// </summary>
    public bool SendBytes(byte[] data)
    {
        if (!_isConnected || !_serialPort.IsOpen)
        {
            OnConnectionStatusChanged("串口未连接，无法发送数据");

            if (AutoReconnectEnabled)
            {
                OnConnectionLost();
            }
            return false;
        }

        try
        {
            _serialPort.Write(data, 0, data.Length);
            return true;
        }
        catch (Exception ex)
        {
            OnConnectionStatusChanged($"发送数据失败: {ex.Message}");

            if (AutoReconnectEnabled)
            {
                OnConnectionLost();
            }
            return false;
        }
    }

    /// <summary>
    /// 连接丢失处理
    /// </summary>
    private void OnConnectionLost()
    {
        lock (_lockObject)
        {
            if (_isConnected)
            {
                try
                {
                    _serialPort.Close();
                }
                catch
                {
                    // 忽略关闭时的异常
                }
                _isConnected = false;
                OnConnectionStatusChanged("连接丢失");
            }

            // 开始重连过程
            if (AutoReconnectEnabled)
            {
                StartReconnectTimer();
            }
        }
    }

    /// <summary>
    /// 启动重连定时器
    /// </summary>
    private void StartReconnectTimer()
    {
        if (_reconnectTimer != null && !_reconnectTimer.Enabled)
        {
            _reconnectTimer.Interval = ReconnectInterval;
            _reconnectTimer.Start();
        }
    }

    /// <summary>
    /// 停止重连定时器
    /// </summary>
    private void StopReconnectTimer()
    {
        _reconnectTimer?.Stop();
    }

    /// <summary>
    /// 串口错误事件处理
    /// </summary>
    private void SerialPort_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
    {
        string errorMessage = $"串口错误: {e.EventType}";
        OnErrorOccurred(errorMessage);

        // 发生错误时触发重连
        if (AutoReconnectEnabled)
        {
            OnConnectionLost();
        }
    }

    /// <summary>
    /// 数据接收事件处理
    /// </summary>
    private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            SerialPort sp = (SerialPort)sender;

            // 确保串口仍然打开
            if (!sp.IsOpen) return;
            Thread.Sleep(150);
            int bytesToRead = sp.BytesToRead;
            if (bytesToRead == 0) return;

            byte[] buffer = new byte[1024];
            sp.Read(buffer, 0, bytesToRead);

            // 将接收到的数据转换为字符串
            string receivedData = Encoding.UTF8.GetString(buffer).TrimEnd('\0');

            // 触发数据接收事件
            DataReceived?.Invoke(this, receivedData);
        }
        catch (Exception ex)
        {
            OnConnectionStatusChanged($"接收数据时出错: {ex.Message}");

            // 接收数据出错时也触发重连
            if (AutoReconnectEnabled)
            {
                OnConnectionLost();
            }
        }
    }

    /// <summary>
    /// 连接状态改变事件
    /// </summary>
    protected virtual void OnConnectionStatusChanged(string status)
    {
        ConnectionStatusChanged?.Invoke(this, status);
    }

    /// <summary>
    /// 错误事件
    /// </summary>
    protected virtual void OnErrorOccurred(string error)
    {
        ErrorOccurred?.Invoke(this, error);
    }

    /// <summary>
    /// 获取连接状态
    /// </summary>
    public bool IsConnected => _isConnected && _serialPort.IsOpen;

    /// <summary>
    /// 设置串口参数
    /// </summary>
    public void SetSerialPortSettings(string portName, int baudRate, int dataBits,StopBits stopBits, Parity parity, Handshake handshake)
    {
        _serialPort.PortName = portName;
        _serialPort.BaudRate = baudRate;
        _serialPort.DataBits = dataBits;
        _serialPort.StopBits = stopBits;
        _serialPort.Parity = parity;
        _serialPort.Handshake = handshake;

        // 更新目标连接信息
        _targetPortName = portName;
        _targetBaudRate = baudRate;
    }

    /// <summary>
    /// 手动触发重连（用于外部调用）
    /// </summary>
    public void ManualReconnect()
    {
        _reconnectAttempts = 0;
        if (AutoReconnectEnabled)
        {
            AttemptReconnect();
        }
    }

    public void Dispose()
    {
        AutoReconnectEnabled = false;
        StopReconnectTimer();
        _reconnectTimer?.Dispose();
        Disconnect();
        _serialPort?.Dispose();
    }

   
}
/*

       using (var serialManager = new SerialPortManager())
       {
           // 配置自动重连参数
           serialManager.AutoReconnectEnabled = true;
           serialManager.MaxReconnectAttempts = 15; // 最多重试15次
           serialManager.ReconnectInterval = 3000;  // 3秒重试一次

           // 订阅事件
           serialManager.ConnectionStatusChanged += (s, status) =>
           {
               Console.WriteLine($"[状态] {DateTime.Now:HH:mm:ss} - {status}");
           };

           serialManager.DataReceived += (s, data) =>
           {
               Console.WriteLine($"[数据] {DateTime.Now:HH:mm:ss} - {data}");
           };

           serialManager.ReconnectAttempt += (s, attempt) =>
           {
               Console.WriteLine($"[重连] {DateTime.Now:HH:mm:ss} - {attempt}");
           };

           serialManager.ErrorOccurred += (s, error) =>
           {
               Console.WriteLine($"[错误] {DateTime.Now:HH:mm:ss} - {error}");
           };

           // 连接串口
           bool connected = serialManager.Connect("COM3", 9600);

           if (!connected)
           {
               Console.WriteLine("初始连接失败，自动重连已启动...");
           }

           // 模拟主程序运行
           Console.WriteLine("按 's' 发送测试数据，按 'r' 手动重连，按 'q' 退出...");

           while (true)
           {
               var key = Console.ReadKey(intercept: true);

               switch (key.KeyChar)
               {
                   case 'q':
                       return;
                   case 's':
                       serialManager.SendData("Test Message\n");
                       break;
                   case 'r':
                       serialManager.ManualReconnect();
                       break;
               }
           }
       }
   

*/