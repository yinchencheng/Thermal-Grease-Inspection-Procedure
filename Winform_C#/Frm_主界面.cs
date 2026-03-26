#define debug // 定义自定义符号
using HslCommunication;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using LjDevExt;
using LjdSampleWrapper;
using Newtonsoft.Json.Linq;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using 昆山曼赫电子科技;

namespace LjdCSSampleApp
{
    public partial class Frm_主窗体 : Form
    {
#if debug
        // 静态变量定义
        public static LjdevExt2dView _View2D = new LjdevExt2dView() { Dock = DockStyle.Fill }; // 2D视图控件
        private static Ljd3DViewEx _View3D = new Ljd3DViewEx() { Dock = DockStyle.Fill }; // 3D视图控件
        public static LjdMeasureEx _MeasureEx = null; // 测量执行对象
#endif
        private bool CamConnect = false; // 相机连接状态标志
        PLCCommunication Communication;
        private SerialPortManager serialManager1; // 串口管理器1
        private SerialPortManager serialManager2; // 串口管理器2
        private System.Windows.Forms.Timer updateTimer1;
        private System.Windows.Forms.Timer updateTimer2;
        public static ColoredLogger logger;
        private string receivedDataCode = string.Empty; // 串口接收进站读码数据缓存
        private string receivedSendCode = string.Empty; // 检测工位出站接收的数据缓存
        private DateTime prodectDetectTime = new DateTime();
        private DateTime prodectEndTime = new DateTime();
        public static event EventHandler<string> SerialDataReceived;
        public static string currentUserRole = "";
        public static string currentUsername = "";
        public static bool mChangeMode = false; // 手动模式标志
        private Form cartoonForm = new Form();
        private ushort m触发顺序逻辑 = 0;

        bool m条码响应 = true;

        public static RegisterHelper.DeviceName deviceName = new RegisterHelper.DeviceName();
        // 创建日志记录器
        /// <summary>
        /// 主窗体构造函数
        /// </summary>
        public Frm_主窗体()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.Manual;
            timer1.Stop();
            timer3.Stop();
            timer3.Interval = 60 * 1000 * 1000;
            logger = new ColoredLogger(logShowBoxs, 50, true);
            LogBilingual(LogType.Info,"", "日志系统初始化完成", false);
            if (!RegisterHelper.CheckAuthorization(ref deviceName))
            {
                Frm_软件注册 frm_ = new Frm_软件注册();
                frm_.ShowDialog();
                if (!RegisterHelper.CheckAuthorization(ref deviceName))
                {
                    logger.Error("软件验证失败", true);
                    Environment.Exit(1);
                }
            }
            toolStripStatusLabel2.Text = RegisterHelper.ShowRemainingAuthTips(deviceName);
            SystemLoadCartoon();
            try
            {
                // 从XML文件反序列化通信参数
                Parameters.communication = XMLHelper.BackSerialize<Parameters.Communication>("Parameters/Communication.xml");
            }
            catch
            {
                // 如果文件不存在或反序列化失败，创建默认参数并序列化到文件
                Parameters.communication = new Parameters.Communication();
                XMLHelper.serialize<Parameters.Communication>(Parameters.communication, "Parameters/Communication.xml");
            }
            try
            {
                // 从XML文件反序列化检测参数
                Parameters.systemParam = XMLHelper.BackSerialize<Parameters.SystemParam>("Parameters/SystemParam.xml");
            }
            catch
            {
                // 如果文件不存在或反序列化失败，创建默认参数并序列化到文件
                Parameters.systemParam = new Parameters.SystemParam();
                XMLHelper.serialize<Parameters.SystemParam>(Parameters.systemParam, "Parameters/SystemParam.xml");
            }
            if (File.Exists(Parameters.systemParam._ProjectFolder + "/DetectParams.xml") == false)
            {
                Parameters.systemParam._ProjectFolder = "检测配置";
            }

            try
            {
                // 从XML文件反序列化检测参数
                Parameters.detectParams = XMLHelper.BackSerialize<Parameters.DetectParams>(Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            }
            catch
            {
                // 如果文件不存在或反序列化失败，创建默认参数并序列化到文件
                Parameters.detectParams = new Parameters.DetectParams();
                XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            }
            UpdateUILanguage();
            Communication = new PLCCommunication(); // PLC通信对象
            Parameters.communication.productName = Path.GetFileName(Parameters.systemParam._ProjectFolder);
            DBHelper.InitializeDatabase();
            // 将2D和3D视图控件添加到面板中
#if debug
            panel_View2D.Controls.Add(_View2D);
            panel_View3D.Controls.Add(_View3D);
#endif
            // 初始化测量执行对象
            mChangeMode = true;
            ReRun_Loading(); // 重新加载测量对象

            // 显示当前项目路径
            lab_工程路径.Text = string.Format("项目路径：{0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);

            // 初始化串口管理器1
            serialManager1 = new SerialPortManager();

            // 配置自动重连参数
            serialManager1.AutoReconnectEnabled = true;
            serialManager1.MaxReconnectAttempts = 5; // 最多重试15次
            serialManager1.ReconnectInterval = 30000;  // 秒重试一次
            serialManager1.ErrorOccurred += OnErrorOccurred1; // 注册数据接收事件
            serialManager1.DataReceived += OnDataReceived1; // 注册数据接收事件
            serialManager1.ConnectionStatusChanged += OnConnectionStatusChanged1; // 注册连接状态改变事件
                                                                                  // 连接串口
            serialManager1.Connect(Parameters.communication.m串口号1, Parameters.communication.m波特率1);
            if (!serialManager1.IsConnected)
            {
                serialManager1.ManualReconnect();
                lab_读码器.ForeColor = Color.Red;
                lab_读码器.Text = $"{Parameters.communication.m串口号1}:Failed";
                LogBilingual(LogType.Error,$"{Parameters.communication.m串口号1}:{Parameters.communication.m波特率1}", "读码器:初始连接失败:", false);
            }
            else
            {
                lab_读码器.ForeColor = Color.Green;
                lab_读码器.Text = $"{Parameters.communication.m串口号1}:Opend";
            }
            // 初始化串口管理器2
            serialManager2 = new SerialPortManager();

            // 配置自动重连参数
            serialManager2.AutoReconnectEnabled = true;
            serialManager2.MaxReconnectAttempts = 5; // 最多重试15次
            serialManager2.ReconnectInterval = 30000;  // 秒重试一次
            serialManager2.ErrorOccurred += OnErrorOccurred2; // 注册数据接收事件
            serialManager2.DataReceived += OnDataReceived2; // 注册数据接收事件
            serialManager2.ConnectionStatusChanged += OnConnectionStatusChanged2; // 注册连接状态改变事件
            serialManager2.Connect(Parameters.communication.m串口号2, Parameters.communication.m波特率2);
            if (!serialManager2.IsConnected)
            {
                serialManager2.ManualReconnect();
                lab_扫码枪.ForeColor = Color.Red;
                lab_扫码枪.Text = $"{Parameters.communication.m串口号2}:Failed";
                LogBilingual(LogType.Error, $"{Parameters.communication.m串口号2}:{Parameters.communication.m波特率2}", "扫码枪:初始连接失败:", false);

            }
            else
            {
                lab_扫码枪.ForeColor = Color.Green;
                lab_扫码枪.Text = $"{Parameters.communication.m串口号2}:Opend";
            }
            cartoonForm.Invoke(new Action(() => { cartoonForm.Close(); }));
            updateTimer1 = new System.Windows.Forms.Timer();
            updateTimer1.Interval = 200; // 100毫秒
            updateTimer1.Tick += UpdateTimer_Tick;

            // 等待窗体加载完成后再启动Timer
            this.Load += (s, e) => updateTimer1.Start();

            updateTimer2 = new System.Windows.Forms.Timer();
            updateTimer2.Interval = 50; // 100毫秒
            updateTimer2.Tick += UpdateTimer_Tick2;

            // 等待窗体加载完成后再启动Timer
            this.Load += (s, e) => updateTimer2.Start();
            LogBilingual(LogType.Success,"", "应用程序启动成功", false);
        }

        /// <summary>
        /// 双语日志记录方法
        /// </summary>
        /// <param name="logType">日志类型</param>
        /// <param name="chineseMessage">中文消息（作为key）</param>
        /// <param name="showTimestamp">是否显示时间戳</param>
        /// <param name="args">格式化参数</param>
        public static void LogBilingual(LogType logType,string Message, string chineseMessage, bool showTimestamp, params object[] args)
        {
            try
            {
                // 获取当前语言
                string currentLang = Parameters.systemParam._Language;
                // 只保留核心兜底：如果当前语言不存在，直接用简体中文（因为简体中文是字典必有的）
                if (!日志词典._logLanguageMap.ContainsKey(currentLang))
                {
                    currentLang = "简体中文";
                }
                // 获取对应语言的翻译
                string translatedMessage = chineseMessage;
                if (日志词典._logLanguageMap[currentLang].ContainsKey(chineseMessage))
                {
                    translatedMessage = 日志词典._logLanguageMap[currentLang][chineseMessage];
                }

                // 格式化消息
                string formattedChinese = string.Format(chineseMessage, args);
                string formattedTranslated = string.Format(translatedMessage, args);
                string bilingualMessage = "";
                if (currentLang == "简体中文")
                {
                    bilingualMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {formattedTranslated},{Message}";
                }
                else
                {
                    // 组合双语日志
                     bilingualMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {formattedChinese} | {formattedTranslated},{Message}";
                }

                // 根据日志类型记录
                switch (logType)
                {
                    case LogType.Info:
                        logger.Info(bilingualMessage, showTimestamp);
                        break;
                    case LogType.Error:
                        logger.Error(bilingualMessage, showTimestamp);
                        break;
                    case LogType.Success:
                        logger.Success(bilingualMessage, showTimestamp);
                        break;
                    case LogType.Warning:
                        logger.Warning(bilingualMessage, showTimestamp);
                        break;
                }
            }
            catch (Exception ex)
            {
                // 日志记录失败时的降级处理
                string fallbackMessage = string.Format(chineseMessage, args);
                switch (logType)
                {
                    case LogType.Info:
                        logger.Info(fallbackMessage, showTimestamp);
                        break;
                    case LogType.Error:
                        logger.Error(fallbackMessage, showTimestamp);
                        break;
                    case LogType.Success:
                        logger.Success(fallbackMessage, showTimestamp);
                        break;
                    case LogType.Warning:
                        logger.Warning(fallbackMessage, showTimestamp);
                        break;
                }
            }
        }

        /// <summary>
        /// 日志类型枚举
        /// </summary>
        public enum LogType
        {
            Info,
            Error,
            Success,
            Warning
        }

        private void SystemLoadCartoon()
        {
            Thread LoadCartoon = new Thread(delegate ()
            {
                cartoonForm.FormBorderStyle = FormBorderStyle.None;
                if (File.Exists("loading.gif"))
                {
                    cartoonForm.Width = SystemInformation.PrimaryMonitorSize.Width / 2 + 1;//宽度;
                    cartoonForm.Height = SystemInformation.PrimaryMonitorSize.Height / 2 + 1;//宽度;
                    PictureBox pictureBox = new PictureBox();
                    //加载图片
                    pictureBox.Load("loading.gif");
                    //设置PictureBox大小
                    pictureBox.Width = SystemInformation.PrimaryMonitorSize.Width / 2 + 1;//宽度;
                    pictureBox.Height = SystemInformation.PrimaryMonitorSize.Height / 2 + 1;//宽度;
                    pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                    cartoonForm.Controls.Add(pictureBox);
                    pictureBox.Dock = DockStyle.Fill;
                }
                else
                {
                    cartoonForm.Width = 200;//宽度;
                    cartoonForm.Height = 200;//宽度;
                    UIProgressIndicator uIProgressIndicator = new UIProgressIndicator();
                    uIProgressIndicator.Location = new System.Drawing.Point(0, 0);
                    uIProgressIndicator.Size = new System.Drawing.Size(200, 200);
                    cartoonForm.Controls.Add(uIProgressIndicator);
                    uIProgressIndicator.Dock = DockStyle.Fill;
                    uIProgressIndicator.Active = true;
                    uIProgressIndicator.BackColor = Color.Black;
                }
                cartoonForm.Icon = new Icon("logo.ico");
                cartoonForm.BackColor = Color.Black;
                cartoonForm.TransparencyKey = Color.Black;
                cartoonForm.ControlBox = false;
                cartoonForm.StartPosition = FormStartPosition.CenterScreen;
                cartoonForm.TopMost = false;
                cartoonForm.ShowDialog();
            });
            LoadCartoon.Start();
        }


        // 退出登录逻辑
        private void Logout()
        {
            currentUserRole = "";
            currentUsername = "";
            UpdateUIBasedOnRole();
        }

        /// <summary>
        /// 串口1数据接收事件处理
        /// </summary>
        private void OnDataReceived1(object sender, string data)
        {
            // 在UI线程上更新接收到的数据
            if (txtReceivedData1.InvokeRequired)
            {
                if (PLCCommunication._plcConnectResult)
                {
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        PLCCommunication._networkTcpDevice.Write("30502", (short)0);
                    }
                    else
                    {
                        PLCCommunication._networkTcpDevice.Write("502", (short)0);
                    }
                }
                txtReceivedData1.Invoke(new Action(() =>
                {
                    txtReceivedData1.Text = data;
                    receivedDataCode = data;
                    if (receivedDataCode.Length > (Parameters.detectParams._CodeJudgeOffset + Parameters.detectParams._CodeJudgeLength))
                    {
                        substring = receivedDataCode.Substring(Parameters.detectParams._CodeJudgeOffset, Parameters.detectParams._CodeJudgeLength);
                    }
                    else
                    {
                        substring = "";
                    }
                      LogBilingual(LogType.Info, $"{Parameters.communication.m串口号1}:{Parameters.communication.m波特率1}: {data}", "读码器接收数据:", false);
                    SerialDataReceived?.Invoke(this, data);
                    if (currentUserRole == "开发员")
                    {
                        receivedSendCode = data;
                        lab_ReadCodeResult.Text = "开发测试中";
                        lab_ReadCodeResult.BackColor = Color.Green;
                        if (PLCCommunication._plcConnectResult)
                        {
                            if (Parameters.systemParam.PLC类型 == 1)
                            {
                                PLCCommunication._networkTcpDevice.Write("30502", (short)1);
                                PLCCommunication._networkTcpDevice.Write("35822", receivedSendCode);
                            }
                            else
                            {
                                PLCCommunication._networkTcpDevice.Write("502", (short)1);
                                PLCCommunication._networkTcpDevice.Write("5822", receivedSendCode);
                            }
                        }
                    }
                    UIdataCode();
                }));
            }
            else
            {
                if (PLCCommunication._plcConnectResult)
                {
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        PLCCommunication._networkTcpDevice.Write("30502", (short)0);
                    }
                    else
                    {
                        PLCCommunication._networkTcpDevice.Write("502", (short)0);
                    }
                }
                txtReceivedData1.Text = data;
                receivedDataCode = data;
                if (receivedDataCode.Length > (Parameters.detectParams._CodeJudgeOffset + Parameters.detectParams._CodeJudgeLength))
                {
                    substring = receivedDataCode.Substring(Parameters.detectParams._CodeJudgeOffset, Parameters.detectParams._CodeJudgeLength);
                }
                else
                {
                    substring = "";
                }
                LogBilingual(LogType.Info, $"{Parameters.communication.m串口号1}:{Parameters.communication.m波特率1}: {data}", "读码器接收数据:", false);
                SerialDataReceived?.Invoke(this, data);
                if (currentUserRole == "开发员")
                {
                    receivedSendCode = data;
                    lab_ReadCodeResult.Text = "开发测试中";
                    lab_ReadCodeResult.BackColor = Color.Green;
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("35822", receivedSendCode);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("5822", receivedSendCode);
                        }
                    }
                }
                UIdataCode();
                // 1. 初始化MES客户端（替换为实际MES服务器地址）

            }
            if (currentUserRole == "开发员")
            {
                receivedDataCode = txtReceivedData1.Text;
                lab_ReadCodeResult.Text = "开发测试中";
                lab_ReadCodeResult.BackColor = Color.Green;
                if (PLCCommunication._plcConnectResult)
                {
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        PLCCommunication._networkTcpDevice.Write("30502", (short)1);
                        PLCCommunication._networkTcpDevice.Write("33500", receivedDataCode);
                    }
                    else
                    {
                        PLCCommunication._networkTcpDevice.Write("502", (short)1);
                        PLCCommunication._networkTcpDevice.Write("3500", receivedDataCode);
                    }
                }
            }
        }
        string substring = "";
        /// <summary>
        /// 串口1连接状态改变事件处理
        /// </summary>
        /// <summary>
        /// 串口1连接状态改变事件处理
        /// </summary>
        private void OnConnectionStatusChanged1(object sender, string status)
        {
            LogBilingual(LogType.Info, $"{Parameters.communication.m串口号1}:{Parameters.communication.m波特率1}: {status}", "读码器接状态改变:", false);
        }
        // <summary>
        /// 串口1连接错误事件处理
        /// </summary>
        private void OnErrorOccurred1(object sender, string status)
        {
            LogBilingual(LogType.Info, $"{Parameters.communication.m串口号1}:{Parameters.communication.m波特率1}: {status}", "连接错误:", false);
        }
        /// <summary>
        /// 串口2数据接收事件处理
        /// </summary>
        private void OnDataReceived2(object sender, string data)
        {
            // 在UI线程上更新接收到的数据
            if (txtReceivedData1.InvokeRequired)
            {
                if (PLCCommunication._plcConnectResult)
                {
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        PLCCommunication._networkTcpDevice.Write("30502", (short)0);
                    }
                    else
                    {
                        PLCCommunication._networkTcpDevice.Write("502", (short)0);
                    }
                }
                txtReceivedData1.Invoke(new Action(() =>
            {
                txtReceivedData1.Text = data;
                receivedDataCode = data;
                if (receivedDataCode.Length > (Parameters.detectParams._CodeJudgeOffset + Parameters.detectParams._CodeJudgeLength))
                {
                    substring = receivedDataCode.Substring(Parameters.detectParams._CodeJudgeOffset, Parameters.detectParams._CodeJudgeLength);
                }
                else
                {
                    substring = "";
                }

                LogBilingual(LogType.Info, $"{Parameters.communication.m串口号2}:{Parameters.communication.m波特率2}: {data}", "扫码抢接收数据:", false);
                SerialDataReceived?.Invoke(this, data);
                UIdataCode();
                if (currentUserRole == "开发员")
                {
                    receivedSendCode = data;
                    lab_ReadCodeResult.Text = "开发测试中";
                    lab_ReadCodeResult.BackColor = Color.Green;
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("35822", receivedSendCode);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("5822", receivedSendCode);
                        }
                    }
                }
            }));

            }
            else
            {
                if (PLCCommunication._plcConnectResult)
                {
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        PLCCommunication._networkTcpDevice.Write("30502", (short)0);
                    }
                    else
                    {
                        PLCCommunication._networkTcpDevice.Write("502", (short)0);
                    }
                }
                txtReceivedData1.Text = data;
                receivedDataCode = data;
                if (receivedDataCode.Length > (Parameters.detectParams._CodeJudgeOffset + Parameters.detectParams._CodeJudgeLength))
                {
                    substring = receivedDataCode.Substring(Parameters.detectParams._CodeJudgeOffset, Parameters.detectParams._CodeJudgeLength);
                }
                else
                {
                    substring = "";
                }

                LogBilingual(LogType.Info, $"{Parameters.communication.m串口号2}:{Parameters.communication.m波特率2}: {data}", "扫码抢接收数据:", false);
                SerialDataReceived?.Invoke(this, data);
                if (currentUserRole == "开发员")
                {
                    receivedSendCode = data;
                    lab_ReadCodeResult.Text = "开发测试中";
                    lab_ReadCodeResult.BackColor = Color.Green;
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("35822", receivedSendCode);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("5822", receivedSendCode);
                        }
                    }
                }
                UIdataCode();
            }

            //UIdataCode();
        }

        private void UIdataCode()
        {
            if (txtReceivedData1.Text != "")
            {
                if (currentUserRole == "开发员")
                {
                    receivedSendCode = txtReceivedData1.Text;
                    lab_ReadCodeResult.Text = "开发测试中";
                    lab_ReadCodeResult.BackColor = Color.Green;
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("35822", receivedDataCode);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)1);
                            PLCCommunication._networkTcpDevice.Write("5822", receivedDataCode);
                        }
                    }
                }
                if (txtReceivedData1.TextLength == Parameters.detectParams._CodeLength)
                {
                    receivedDataCode = txtReceivedData1.Text;
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("33500", receivedDataCode);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("3500", receivedDataCode);
                        }
                    }
                    if(!Parameters.systemParam.mes启用)
                    {
                        substring = receivedDataCode;
                    }
                    if (substring.Contains(Parameters.detectParams._CodeJudgeString))
                    {
                        lab_ReadCodeResult.Text = "解码OK";
                        lab_ReadCodeResult.BackColor = Color.Green;
                        if (PLCCommunication._plcConnectResult)
                        {
                            if (Parameters.systemParam.PLC类型 == 1)
                            {
                                PLCCommunication._networkTcpDevice.Write("30502", (short)1);
                            }
                            else
                            {
                                PLCCommunication._networkTcpDevice.Write("502", (short)1);
                            }
                        }
                        LogBilingual(LogType.Success, receivedDataCode, "读码结果:解析OK:", false);
                    }
                    else
                    {
                        lab_ReadCodeResult.Text = "解码NG";
                        if (PLCCommunication._plcConnectResult)
                        {
                            if (Parameters.systemParam.PLC类型 == 1)
                            {
                                PLCCommunication._networkTcpDevice.Write("30502", (short)2);
                            }
                            else
                            {
                                PLCCommunication._networkTcpDevice.Write("502", (short)2);
                            }
                        }
                        LogBilingual(LogType.Error, receivedDataCode, "读码结果:解码NG:", false);
                        txtReceivedData1.Text = "";
                        receivedDataCode = "";
                        lab_ReadCodeResult.BackColor = Color.Red;
                        return;
                    }
                   
                }
                else if (txtReceivedData1.Text.Contains("NG"))
                {
                    lab_ReadCodeResult.Text = "读码NG";
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)2);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)2);
                        }
                    }
                    LogBilingual(LogType.Error, receivedDataCode, "读码结果:读码NG", false);
                    txtReceivedData1.Text = "";
                    receivedDataCode = "";
                    lab_ReadCodeResult.BackColor = Color.Red;
                }
                else if (txtReceivedData1.TextLength > Parameters.detectParams._CodeLength)
                {
                    lab_ReadCodeResult.Text = "长度超限";
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)2);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)2);
                        }
                    }
                    LogBilingual(LogType.Error, receivedDataCode.Length.ToString() + "NG", "条码长度超限:", false);
                    txtReceivedData1.Text = "";
                    receivedDataCode = "";
                    lab_ReadCodeResult.BackColor = Color.Red;
                    return;
                }
                else if (txtReceivedData1.TextLength < Parameters.detectParams._CodeLength)
                {
                    lab_ReadCodeResult.Text = "长度不足";
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)2);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)2);
                        }
                    }
                    LogBilingual(LogType.Error, receivedDataCode, "条码长度不足NG,清空条码", false);
                    txtReceivedData1.Text = "";
                    receivedDataCode = "";
                    lab_ReadCodeResult.BackColor = Color.Red;
                    return;
                }
                
            }
            if (receivedDataCode == Parameters.detectParams._Code样品)
            {
                LogBilingual(LogType.Info, receivedDataCode, "样品SN，忽略路由检查", false);
                return;
            }

            #region 宝德MES互锁功能处理
            /// <summary>
            /// 宝德MES系统互锁功能处理流程
            /// 功能说明：
            /// 1. 检查上传软件运行状态
            /// 2. 发送二维码到上传软件
            /// 3. 等待上传软件返回状态
            /// 4. 根据返回状态处理测试流程
            /// 5. 发送确认信号
            /// </summary>
            if (Parameters.systemParam._Mes厂商 == "宝德" && Parameters.systemParam.mes启用)
            {
                // 1. 初始化互锁管理器
                var interlockManager = new InterlockManager();
                
                // 2. 执行互锁检查（检查上传软件运行状态）
                 if (!interlockManager.CheckInterlock())
                {
                    // 互锁检查失败，禁止扫码测试
                    logger.Error("扫码测试被禁止，请解决问题后重试！", true);
                    receivedDataCode = "";
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)2);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)2);
                        }
                    }
                    return;
                }

                // 3. 互锁检查通过，发送二维码到上传软件
                interlockManager.SendQrCode(receivedDataCode);
                
                // 4. 轮询等待上传软件返回状态（OK/NG）
                string uploadResult;
                try
                {
                    uploadResult = interlockManager.WaitForUploadResult();
                    logger.Warning($"上传软件返回结果：{uploadResult}", false);
                }
                catch (TimeoutException ex)
                {
                    // 轮询超时，报警并终止测试
                    logger.Error(ex.Message, true);
                    receivedDataCode = "";
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)2);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)2);
                        }
                    }
                    return;
                }

                // 5. 根据返回结果处理测试流程
                if (uploadResult == "OK")
                {
                    // 状态为OK：数据上传正常，设备执行测试流程
                    logger.Success("数据上传正常，设备执行测试流程...", false);
                    // 此处添加：设备正常测试的业务代码
                }
                else if (uploadResult == "NG")
                {
                    // 状态为NG：数据上传异常，设备终止本次测试
                    logger.Error("数据上传异常，设备终止本次测试...", true);
                    receivedDataCode = "";
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30502", (short)2);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("502", (short)2);
                        }
                    }
                    return;
                    // 此处添加：设备终止测试的业务代码
                }

                // 6. 设备收到结果后，发送确认信号1
                interlockManager.SendAckSignal();

            }
            #endregion
            else if (Parameters.systemParam._Mes厂商 == "鸿海")
            {
                if (Parameters.systemParam.mes启用 && Parameters.systemParam.mesOnline)
                {
                    Task.Run(async () =>
                    {
                        var mesClient = new MESApiClient鸿海(Parameters.communication.mesurl);
                        var request = new MESCheckSnRouteRequest
                        {
                            ProductNumber = Parameters.detectParams.productNumber,  // 初始料号（待校验）
                            MachineNo = Parameters.detectParams.machineNo, // 设备编号
                            Sn = receivedDataCode,  // 产品SN
                            GroupName = Parameters.detectParams.groupName, // 组名
                            WoNo = Parameters.detectParams.woNo    // 工单号
                        };
                        var (response, errorMsg) = await mesClient.CheckSnRouteAsync(Parameters.communication.snCheckApi, request);
                        if (!string.IsNullOrEmpty(errorMsg))
                        {
                            LogBilingual(LogType.Error, errorMsg, "检查路由失败,请检查网络通讯！", false);
                            txtReceivedData1.Text = "";
                            receivedDataCode = "";
                            return;
                        }
                        else if (response.Status == "NG")
                        {
                            string successMsg = $"检查路由成功！正确料号：{response.Data.ProductNumber}正确工单：{response.Data.WoNo}";
                            Parameters.detectParams.productNumber = response.Data.ProductNumber;
                            Parameters.detectParams.woNo = response.Data.WoNo;
                        }
                        else
                        {
                            string successMsg = $"检查路由成功！正确料号：{response.Data.ProductNumber}正确工单：{response.Data.WoNo}";
                            Parameters.detectParams.productNumber = response.Data.ProductNumber;
                            Parameters.detectParams.woNo = response.Data.WoNo;
                            LogBilingual(LogType.Success, response.Data.ProductNumber + "," + response.Data.WoNo, "检查路由成功,料号、工单更新", false);
                        }
                    });
                }
                else
                {
                    LogBilingual(LogType.Info, "", "SFC未启用，忽略路由检查", false);
                    return;
                }                
            }
            receivedSendCode = receivedDataCode;
            receivedDataCode = "";
        }
        // <summary>
        /// 串口1连接错误事件处理
        /// </summary>
        private void OnErrorOccurred2(object sender, string status)
        {
            LogBilingual(LogType.Warning,$"{Parameters.communication.m串口号2},{Parameters.communication.m波特率2}:{status}", "扫码枪:连接错误", false);
        }
        /// <summary>
        /// 串口2连接状态改变事件处理
        /// </summary>
        private void OnConnectionStatusChanged2(object sender, string status)
        {
            LogBilingual(LogType.Warning, $"{Parameters.communication.m串口号2},{Parameters.communication.m波特率2}:{status}", "扫码枪:连接状态改变", false);
        }
        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            // Timer自动在UI线程执行，无需Invoke
            UpdateUI();
        }
        
        private void UpdateTimer_Tick2(object sender, EventArgs e)
        {
            if (PLCCommunication._plcConnectResult)
            {
                short sReadCode = 0;
                if (Parameters.systemParam.PLC类型 == 1)
                {
                    sReadCode = PLCCommunication._networkTcpDevice.ReadInt16("30504").Content;
                }
                else
                {
                    sReadCode = PLCCommunication._networkTcpDevice.ReadInt16("504").Content;
                }
                if (sReadCode != 0)
                {
                    if (sReadCode == 1)
                    {
                        prodectDetectTime = DateTime.Now;

                        m触发顺序逻辑 = 0;
                    }
                    m触发顺序逻辑++;
                    if (sReadCode != m触发顺序逻辑)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30504", (short)0);//触发顺序错误
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("504", (short)0);//触发顺序错误
                        }
                        LogBilingual(LogType.Error, sReadCode.ToString() + ":", "拼接模式触发逻辑异常，请复位重启", false);
                        return;
                    }
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        PLCCommunication._networkTcpDevice.Write("30504", (short)0);
                    }
                    else
                    {
                        PLCCommunication._networkTcpDevice.Write("504", (short)0);
                    }
                    if (receivedSendCode == "")
                    {
                        //PLCCommunication._networkTcpDevice.Write("504", (short)0);//条码为空错误
                        LogBilingual(LogType.Error, "","条码数据为空，无法进行PLC触发检测响应,请先扫码", false);
                        return;
                    }
                    LogBilingual(LogType.Info, sReadCode.ToString(), "PLC点位触发:", false);
#if debug
                    int index = _MeasureEx.StartMeasure();
#endif
                }
            }
        }
        /// <summary>
        /// 初始化所有组件和工作线程
        /// </summary>
        private void UpdateUI()
        {
            try
            {
                // 更新PLC连接状态显示
                if (PLCCommunication._plcConnectResult)
                {
                    lab_PLC.Text = "在线 OnLine";
                    lab_PLC.ForeColor = Color.Green;
                }
                else
                {
                    lab_PLC.Text = "离线 OffLine";
                    lab_PLC.ForeColor = Color.Red;
                }
                // 更新相机连接状态显示
                if (CamConnect)
                {
                    lab_Cam3D.Text = "在线 OnLine";
                    lab_Cam3D.ForeColor = Color.Green;
                }
                else
                {
                    lab_Cam3D.Text = "等待 Waiting";
                    lab_Cam3D.ForeColor = Color.Red;
                }
                if (PLCCommunication._plcConnectResult)
                {
                    short sReadCode = 0;
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        sReadCode = PLCCommunication._networkTcpDevice.ReadInt16("30500").Content;
                    }
                    else
                    {
                        sReadCode = PLCCommunication._networkTcpDevice.ReadInt16("500").Content;
                    }
                    if (sReadCode == 1)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30500", (short)0);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("500", (short)0);                          
                        }
                        serialManager1.SendData("T");
                    }
                    //sStartScan = PLCCommunication._networkTcpDevice.ReadInt16("504").Content;
                }
                if (!serialManager1.IsConnected)
                {
                    lab_读码器.ForeColor = Color.Red;
                    lab_读码器.Text = $"{Parameters.communication.m串口号1}:Failed";
                }
                else
                {
                    lab_读码器.ForeColor = Color.Green;
                    lab_读码器.Text = $"{Parameters.communication.m串口号1}:Opend";
                }
                if (!serialManager2.IsConnected)
                {
                    lab_扫码枪.ForeColor = Color.Red;
                    lab_扫码枪.Text = $"{Parameters.communication.m串口号2}:Failed";
                }
                else
                {
                    lab_扫码枪.ForeColor = Color.Green;
                    lab_扫码枪.Text = $"{Parameters.communication.m串口号2}:Opend";
                }
                // 更新时间显示
                lab_Time.Text = System.DateTime.Now.ToString("s");
            }
            catch
            {
                // 忽略更新异常

            }
        }

        /// <summary>
        /// 运行本地图像按钮点击事件
        /// </summary>
        private void btn_RunLocalImage_Click(object sender, EventArgs e)
        {
#if debug
            prodectDetectTime = DateTime.Now;
            if (_MeasureEx == null || !_MeasureEx.IsEnable) { return; }
            bool isImgExist = true;
            if (currentUserRole == "开发员")
            {
                receivedDataCode = txtReceivedData1.Text;
                receivedSendCode = receivedDataCode;
            }
            if (receivedDataCode == "")
            {
                LogBilingual(LogType.Error,"", "条码数据为空，无法进行PLC触发检测响应,请先扫码", false);
                return;
            }
            // 根据测量类型处理图像
            if (_MeasureEx.MeasureType == LMeasureTypeEx.Normal)
            {
                LHeightImage heightImg = new LHeightImage();
                LGrayImage grayImg = new LGrayImage();
                string heightImgPath = System.IO.Path.Combine(tbx_ImgFolder.Text, string.Format("height_{0:D}.png", 1));

                heightImg.Read(tbx_ImgFolder.Text);
                grayImg.Read(tbx_ImgFolder.Text.Replace("height", "gray"));
                isImgExist = heightImg.IsEnable();
                _MeasureEx.Execute(heightImg, grayImg, true, true);
            }
            else
            {
                // 组合图像处理
                LHeightImage[] heightImgs = new LHeightImage[_MeasureEx.CombineImageCount];
                LGrayImage[] grayImgs = new LGrayImage[heightImgs.Length];
                for (int i = 0; i < heightImgs.Length && isImgExist; i++)
                {
                    string tmpHeightPath = System.IO.Path.Combine(tbx_ImgFolder.Text, ((char)('A' + i)).ToString(), string.Format("height_{0:D}.png", 1));
                    heightImgs[i].Read(tmpHeightPath);
                    grayImgs[i].Read(tmpHeightPath.Replace("height", "gray"));
                    isImgExist = heightImgs[i].IsEnable();
                }
                if (isImgExist)
                {
                    _MeasureEx.Execute(heightImgs, grayImgs, true, true);
                }
            }
            if (!isImgExist)
            {
                LogBilingual(LogType.Error,"", "目标图像不存在或图像文件无效",true);
            }
#endif
        }


        /// <summary>
        /// 开始图像接收按钮点击事件
        /// </summary>
        private void btn_StartImageReceiving_Click(object sender, EventArgs e)
        {
#if debug
            if (_MeasureEx != null && _MeasureEx.StartImageReceiving() == 0)
            {
                CamConnect = true;
            }
            else
            {
                CamConnect = false;
            }
#endif
        }

        /// <summary>
        /// 开始测量按钮点击事件
        /// </summary>
        private void btn_StartMeasure_Click(object sender, EventArgs e)
        {
#if debug
            _MeasureEx.StartMeasure();
#endif
        }

        private void ReRun_Loading()
        {
#if debug
            if (mChangeMode)
            {
                mChangeMode = false;
                
                numericUpDown1.Value = Parameters.detectParams._CodeLength;
                txtCodeJudgeString.Text = Parameters.detectParams._CodeJudgeString;
                if (PLCCommunication._plcConnectResult && Parameters.systemParam.mesEAP同步)
                {
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        for (int i = 0; i < Parameters.detectParams.m拍照次数 + 2; i++)
                        {
                            PLCCommunication._networkTcpDevice.Write((10100 + i * 2).ToString(), (Int32)(Parameters.detectParams.m拍照点位X[i] * 1000));
                            PLCCommunication._networkTcpDevice.Write((10300 + i * 2).ToString(), (Int32)(Parameters.detectParams.m拍照点位Y[i] * 1000));
                            PLCCommunication._networkTcpDevice.Write((10500 + i * 2).ToString(), (Int32)(Parameters.detectParams.m拍照点位Z[i] * 1000));
                        }
                        PLCCommunication._networkTcpDevice.Write("32000", (ushort)(Parameters.detectParams.m拍照次数 + 2));
                        if (Parameters.detectParams.m读码器启用)
                        {
                            PLCCommunication._networkTcpDevice.Write("14222", (ushort)1);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("14222", (ushort)1);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < Parameters.detectParams.m拍照次数 + 2; i++)
                        {
                            PLCCommunication._networkTcpDevice.Write((2100 + i * 2).ToString(), (float)(Parameters.detectParams.m拍照点位X[i]));
                            PLCCommunication._networkTcpDevice.Write((2200 + i * 2).ToString(), (float)(Parameters.detectParams.m拍照点位Y[i]));
                            PLCCommunication._networkTcpDevice.Write((2300 + i * 2).ToString(), (float)(Parameters.detectParams.m拍照点位Z[i]));
                        }
                        PLCCommunication._networkTcpDevice.Write("2000", (Int16)Parameters.detectParams.m拍照次数);
                        PLCCommunication._networkTcpDevice.Write("2002", (Int16)1);
                        PLCCommunication._networkTcpDevice.Write("2004", Parameters.detectParams.m读码器启用 ? (Int16)1 : (Int16)0);
                    }
                }
                if (_MeasureEx != null)
                {
                    _MeasureEx.StopImageReceiving();
                    CamConnect = false;
                    _MeasureEx?.Dispose();
                }
                _MeasureEx = new LjdMeasureEx(Parameters.systemParam._ProjectName, Parameters.systemParam._ProjectFolder, Parameters.communication.TcpClientIpAddress,
                    Parameters.communication.useLJSEnable, Parameters.communication.TcpClientEnable ? ((ushort)Parameters.communication.TcpClientIpPort) : (ushort)0, true, true, "");
                _MeasureEx.ImageExecuted += _MeasureEx_ImageExecuted;

                if (Frm_主窗体._MeasureEx == null) { return; }
                //Frm_主界面._MeasureEx.CsvFile = Parameters.communication.CSVSavePath;
                int returnCode = _MeasureEx.StartImageReceiving();
                if (returnCode == 0)
                {
                    CamConnect = true;
                    LogBilingual(LogType.Success, returnCode.ToString(), "3D相机初始化成功:", false);
                }
                else
                {
                    CamConnect = false;
                    LogBilingual(LogType.Error, returnCode.ToString(), "3D相机初始化失败:", false);
                }
                if (!Directory.Exists(Parameters.communication.CSVSavePath))
                {
                    Directory.CreateDirectory(Parameters.communication.CSVSavePath);
                }
                if (!Directory.Exists(Parameters.communication.ImagePath))
                {
                    Directory.CreateDirectory(Parameters.communication.ImagePath);
                }
                #region 宝德MES配置文件读取
                /// <summary>
                /// 宝德MES系统配置文件读取
                /// 功能说明：
                /// 1. 读取宝德MES系统的CSV配置文件
                /// 2. 提取配置参数（如二维码校验设置、长度等）
                /// 3. 更新界面控件显示
                /// </summary>
                if (Parameters.systemParam._Mes厂商 == "宝德" && Parameters.systemParam.mes启用)
                {
                    // 构建CSV配置文件路径
                    string csvFilePath = Path.Combine(Parameters.systemParam.CCD管控参数Path, Parameters.communication.productName + ".csv");
                    
                    // 读取CSV文件并提取配置参数
                    InterlockManager.ReadCsvAndExtractColumns(csvFilePath);
                    
                    // 更新界面控件显示
                    numericUpDown1.Value = Parameters.detectParams._CodeLength;
                    txtCodeJudgeString.Text = Parameters.detectParams._CodeJudgeString;

                }
                #endregion
            }
#endif
            //    Task.Run(() =>
            //{
            //    if (PLCCommunication._plcConnectResult && Parameters.systemParam.mesEAP同步)
            //    {
            //        for (int i = 0; i < Parameters.detectParams.m拍照次数 + 2; i++)
            //        {
            //            PLCCommunication._networkTcpDevice.Write((10100 + i * 2).ToString(), (ushort)(Parameters.detectParams.m拍照点位X[i] * 1000));
            //            PLCCommunication._networkTcpDevice.Write((100 + i * 2).ToString(), (ushort)(Parameters.detectParams.m拍照点位Y[i] * 1000));
            //            PLCCommunication._networkTcpDevice.Write((10500 + i * 2).ToString(), (ushort)(Parameters.detectParams.m拍照点位Z[i] * 1000));
            //        }
            //        PLCCommunication._networkTcpDevice.Write("32000", (ushort)(Parameters.detectParams.m拍照次数 + 2));
            //    }
            //    if (PLCCommunication._plcConnectResult && Parameters.systemParam.mes配方同步)
            //    {
            //        for (int i = 0; i < 4; i++)
            //        {
            //            Parameters.detectParams.m高度上限[i] = PLCCommunication._networkTcpDevice.ReadInt16((35864 + i * 2).ToString()).Content / 1000.0;
            //            Parameters.detectParams.m高度下限[i] = PLCCommunication._networkTcpDevice.ReadInt16((35865 + i * 2).ToString()).Content / 1000.0;
            //        }
            //        Parameters.detectParams.m平面度Max = PLCCommunication._networkTcpDevice.ReadInt16("35975").Content;
            //        Parameters.detectParams.m平面度Min = PLCCommunication._networkTcpDevice.ReadInt16("35976").Content;
            //        for (int i = 0; i < 10; i++)
            //        {
            //            Parameters.detectParams.m位置度上限[i] = PLCCommunication._networkTcpDevice.ReadInt16((36047 + i * 2).ToString()).Content / 1000.0;
            //            Parameters.detectParams.m位置度下限[i] = PLCCommunication._networkTcpDevice.ReadInt16((36048 + i * 2).ToString()).Content / 1000.0;
            //        }
            //        Parameters.detectParams.m开工ID = PLCCommunication._networkTcpDevice.ReadString("35760", 6).Content.Trim('\0');
            //        Parameters.detectParams.m线别 = PLCCommunication._networkTcpDevice.ReadString("35791", 10).Content.Trim('\0');
            //        Parameters.detectParams.m成代 = PLCCommunication._networkTcpDevice.ReadString("35801", 8).Content.Trim('\0');
            //        Parameters.detectParams.m制单 = PLCCommunication._networkTcpDevice.ReadString("35809", 5).Content.Trim('\0');
            //        Parameters.detectParams.m工单 = PLCCommunication._networkTcpDevice.ReadString("35814", 8).Content.Trim('\0');
            //        XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            //        PLCCommunication._networkTcpDevice.Write("552", (short)0);
            //    }
            //});
        }

        /// <summary>
        /// 图像执行完成事件处理
        /// </summary>
        private void _MeasureEx_ImageExecuted(LjdMeasureEx sender)
        {
#if debug
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action<LjdMeasureEx>(_MeasureEx_ImageExecuted), new object[] { sender });
                    return;
                }
                if (!Directory.Exists(Parameters.communication.CSVSavePath))
                {
                    Directory.CreateDirectory(Parameters.communication.CSVSavePath);
                }
                if (!Directory.Exists(Parameters.communication.ImagePath))
                {
                    Directory.CreateDirectory(Parameters.communication.ImagePath);
                }
                if (_MeasureEx == null || _MeasureEx.ExecuteResult == null || !_MeasureEx.ExecuteResult.IsEnable) { return; }
                if (PLCCommunication._plcConnectResult)
                {
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        PLCCommunication._networkTcpDevice.Write("30506", (short)1);
                    }
                    else
                    {
                        PLCCommunication._networkTcpDevice.Write("506", (short)1);
                    }
                }
                bool m检测总结果 = false;
                bool[] m位置度结果 = new bool[8] { true, true, true, true, true, true, true, true };
                bool m位置度总结果 = true;
                bool m高度均值结果 = true;
                bool m平面度均值结果 = true;
                bool m同心度总结果 = true;

                bool m长度检测结果 = true;
                bool m宽度检测结果 = true;
                bool m直径检测结果 = true;
                bool m面积检测结果 = true;
                bool m凹坑检测结果 = true;

                string TestResult = "Pass";
                string NgCode = ""; // 合格时为空
                StringBuilder CodeDetail = new StringBuilder();
                // 更新执行计数和执行时间显示
                lbl_ExecuteTimeCostMs.Text = string.Format("{0:F2} ms", _MeasureEx.ExecuteTimeCost.TotalMilliseconds);

                // 获取并显示执行结果文本
                tbx_ExecuteResultText.Text = _MeasureEx.GetDisplayText(out string[] resultText, out string[] judgeText) ?
                    string.Format("{0:S}{1:S}",
                    judgeText != null && judgeText.Length > 0 ? string.Join("", judgeText) : "",
                    resultText != null && resultText.Length > 0 ? string.Join("", resultText) : "") : "";
                double[] xPosizations = new double[4];
                double[] yPosizations = new double[4];
                for (ushort i = 0; i < xPosizations.Length; i++)
                {
                    if (Parameters.detectParams.m位置度数据保存 && Parameters.detectParams.m方形导热膏)
                    {
                        ExtractPosizationWithRegex(ref xPosizations, i, resultText[14 + i * 2]);
                        ExtractPosizationWithRegex(ref yPosizations, i, resultText[14 + i * 2 + 1]);
                        xPosizations[i] += (short)(Parameters.detectParams.m位置补偿[i]);
                        yPosizations[i] += (short)(Parameters.detectParams.m位置补偿[i + 5]);
                        if (xPosizations[i] > Parameters.detectParams.m位置度上限[i] || xPosizations[i] < Parameters.detectParams.m位置度下限[i])
                        {
                            m位置度结果[i * 2] = false;
                            NgCode = "C17";
                            LogBilingual(LogType.Error,$"{i}:{xPosizations[i].ToString("f4")}", $"位置X坐标", false);
                        }

                        if (yPosizations[i] > Parameters.detectParams.m位置度上限[i + 5] || yPosizations[i] < Parameters.detectParams.m位置度下限[i + 5])
                        {
                            m位置度结果[i * 2 + 1] = false;
                            LogBilingual(LogType.Error,$"{i}:{yPosizations[i].ToString("f4")}", $"位置Y坐标", false);
                        }
                    }
                    else
                    {
                        xPosizations[i] = 0;
                        yPosizations[i] = 0;
                    }
                }

                // 提取高度数据并写入PLC
                List<double> HeightsList = new List<double>();
                List<double> averages = new List<double>();
                for (ushort i = 0; i < resultText.Length; i++)
                {
                    ExtractHeightsWithRegex(ref HeightsList, ref averages, resultText[i]);
                }
                for (ushort i = 0; i < HeightsList.Count; i++)
                {
                    if (Parameters.detectParams.m高度数据保存)
                    {
                        HeightsList[i] += (ushort)(Parameters.detectParams.m高度一致性补偿);
                    }
                    else
                    {
                        HeightsList[i] = 0;
                    }
                }
                for (ushort i = 0; i < averages.Count; i++)
                {
                    averages[i] += (double)(Parameters.detectParams.m高度补偿[i] + Parameters.detectParams.m高度一致性补偿);
                }
                double[] heights高度 = HeightsList.ToArray();
                double[] heights均值 = averages.ToArray();
                Parameters.detectParams.m高度工具数 = heights均值.Length;
                Parameters.detectParams.m高度测量数 = heights高度.Length;
                // 提取平面度数据并写入PLC\
                List<double> FlatnessList = new List<double>();
                double CircleDistance = 0;
                double d长度 = 0;
                double d宽度 = 0;
                double d面积 = 0;
                double d凹坑 = 0;
                double d直径 = 0;
                for (ushort i = 0; i < resultText.Length; i++)
                {
                    ExtractFlatnessWithRegex(ref FlatnessList, resultText[i]);
                    ExtractThermalPasteArea(ref d面积, resultText[i]);
                    ExtractThermalArea(ref d凹坑, resultText[i]);

                    if (!Parameters.detectParams.m方形导热膏)
                    {
                        ExtractPosizationWithCircle(ref CircleDistance, resultText[i]);
                        ExtractThermalPasteDiameter(ref d直径, resultText[i]);
                    }
                    else
                    {
                        ExtractPosizationWithHeight(ref d长度, resultText[i]);
                        ExtractPosizationWithWight(ref d宽度, resultText[i]);
                    }
                }

                // 根据规格判断导热膏检测结果
                if (!Parameters.detectParams.m方形导热膏)
                {
                    m直径检测结果 = d直径 >= Parameters.detectParams.m检测规格下限[0] && d直径 <= Parameters.detectParams.m检测规格上限[0];
                    // 日志记录
                    if (m直径检测结果)
                        LogBilingual(LogType.Info, $"OK:{d直径.ToString("f4")}", $"直径结果:{d直径.ToString("f4")}", false);
                    else
                        LogBilingual(LogType.Error, $"NG:{d直径.ToString("f4")}", $"直径结果", false);
                }
                else
                {
                    m长度检测结果 = d长度 >= Parameters.detectParams.m检测规格下限[1] && d长度 <= Parameters.detectParams.m检测规格上限[1];
                    m宽度检测结果 = d宽度 >= Parameters.detectParams.m检测规格下限[2] && d宽度 <= Parameters.detectParams.m检测规格上限[2];
                    // 日志记录
                    if (m长度检测结果)
                        LogBilingual(LogType.Info, $"OK:{d长度.ToString("f4")}", $"长度结果:{d长度.ToString("f4")}", false);
                    else
                        LogBilingual(LogType.Error, $"NG:{d长度.ToString("f4")}", $"长度结果", false);
                    
                    if (m宽度检测结果)
                        LogBilingual(LogType.Info, $"OK:{d宽度.ToString("f4")}", $"宽度结果:{d宽度.ToString("f4")}", false);
                    else
                        LogBilingual(LogType.Error, $"NG:{d宽度.ToString("f4")}", $"宽度结果", false);
                }
                m面积检测结果 = d面积 >= Parameters.detectParams.m检测规格下限[3] && d面积 <= Parameters.detectParams.m检测规格上限[3];
                m凹坑检测结果 = d凹坑 >= Parameters.detectParams.m检测规格下限[4] && d凹坑 <= Parameters.detectParams.m检测规格上限[4];
                
                // 日志记录
                if (m面积检测结果)
                    LogBilingual(LogType.Info, $"OK:{d面积.ToString("f4")}", $"面积结果:{d面积.ToString("f4")}", false);
                else
                    LogBilingual(LogType.Error, $"NG:{d面积.ToString("f4")}", $"面积结果", false);
                
                if (m凹坑检测结果)
                    LogBilingual(LogType.Info, $"OK:{d凹坑.ToString("f4")}", $"凹坑结果:{d凹坑.ToString("f4")}", false);
                else
                    LogBilingual(LogType.Error, $"NG:{d凹坑.ToString("f4")}", $"凹坑结果", false);

                double[] heights平面度 = FlatnessList.ToArray();
                for (ushort i = 0; i < heights平面度.Length; i++)
                {
                    if (Parameters.detectParams.m平面度数据保存)
                    {
                        heights平面度[i] += (ushort)(Parameters.detectParams.m平面度补偿[i] + Parameters.detectParams.m平面度一致性补偿);
                    }
                    else
                    {
                        heights平面度[i] = 0;
                    }
                }

                Parameters.detectParams.m平面度测量数 = heights平面度.Length;
                double heightsAvg = heights高度.Average(x => (double)x);
                double heightsMin = heights高度.Min(x => (double)x);
                double heightsMax = heights高度.Max(x => (double)x);

                double flatnesssAvg = heights平面度.Average(x => (double)x);
                double flatnesssMin = heights平面度.Min(x => (double)x);
                double flatnesssMax = heights平面度.Max(x => (double)x);


                if (Parameters.detectParams.m高度数据保存)
                {
                    for (ushort i = 0; i < averages.Count; i++)
                    {
                        if (averages[i] > Parameters.detectParams.m高度上限[i] || averages[i] < Parameters.detectParams.m高度下限[i]
                            //||heightsMin / 1000.0 > Parameters.detectParams.m高度Max || heightsMin / 1000.0 < Parameters.detectParams.m高度Min 
                            //|| heightsMax / 1000.0 > Parameters.detectParams.m高度Max || heightsMax / 1000.0 < Parameters.detectParams.m高度Min
                            )//高度NG
                        {
                            m高度均值结果 = false;
                            NgCode = "C18";
                            if (CodeDetail.Length > 0)
                            {
                                CodeDetail.Append(",");
                            }
                            CodeDetail.Append("高度" + (i * 25 + 1) + "-" + ((i + 1) * 25) + "均值不良");
                            LogBilingual(LogType.Error,$"{i}:NG ,{averages[i].ToString("f4")}", $"高度均值检测结果", false);
                            //logger.Error($"高度检测结果NG,MAX:{heightsMax / 1000.0},MIN:{heightsMin / 1000.0},Average:{heightsAvg / 1000.0}", false);
                        }
                        else
                        {
                            LogBilingual(LogType.Info, $"{i}:OK ,{averages[i].ToString("f4")}", $"高度均值检测结果", false);
                            //logger.Info($"高度检测结果OK,MAX:{heightsMax / 1000.0},MIN:{heightsMin / 1000.0},Average:{heightsAvg / 1000.0}", false);
                        }
                    }
                }
                if (!Parameters.detectParams.m方形导热膏)
                {
                    if (CircleDistance > Parameters.detectParams.m位置度上限[9])
                    {
                        m同心度总结果 = false;
                        NgCode = "C19";
                        if (CodeDetail.Length > 0)
                        {
                            CodeDetail.Append(",");
                        }
                        CodeDetail.Append("同心度不良");
                        LogBilingual(LogType.Error,$"NG:{CircleDistance.ToString("f4")}", $"同心度结果", false);
                    }
                    else
                    {
                        LogBilingual(LogType.Info,$"OK:{CircleDistance.ToString("f4")}", $"同心度结果:{CircleDistance.ToString("f4")}", false);
                    }
                }
                if (Parameters.detectParams.m平面度数据保存)
                {
                    for (ushort i = 0; i < heights平面度.Length; i++)
                    {
                        if (heights平面度[i] > Parameters.detectParams.m平面度Max || heights平面度[i] < Parameters.detectParams.m平面度Min
                        )//平面度NG
                        {
                            NgCode = "C20";
                            if (CodeDetail.Length > 0)
                            {
                                CodeDetail.Append(",");
                            }
                            CodeDetail.Append("平面度均值不良");
                            LogBilingual(LogType.Error,$"{i + 1}:NG ,{heights平面度[i]}", "平面度均值检测结果", false);
                            m平面度均值结果 = false;
                        }
                        else
                        {
                            LogBilingual(LogType.Info, $"{i + 1}:OK ,{heights平面度[i].ToString("f4")}", "平面度均值检测结果", false);

                        }
                    }
                }

                for (ushort i = 0; i < m位置度结果.Length; i++)
                {
                    if (!m位置度结果[i])
                    {
                        m位置度总结果 = false;
                        break;
                    }
                }
                if (_MeasureEx.IsJudgeAllOK && m位置度总结果 && m高度均值结果 && m平面度均值结果 && m平面度均值结果)
                {
                    m检测总结果 = true;
                }
                if (m检测总结果)
                {
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30510", (short)1);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("510", (short)1);
                        }
                    }
                    LogBilingual(LogType.Info, $":OK", "检测结果", false);
                    TestResult = "PASS";
                }
                else
                {
                    if (PLCCommunication._plcConnectResult)
                    {
                        if (Parameters.systemParam.PLC类型 == 1)
                        {
                            PLCCommunication._networkTcpDevice.Write("30510", (short)2);
                        }
                        else
                        {
                            PLCCommunication._networkTcpDevice.Write("510", (short)2);
                        }
                    }
                    LogBilingual(LogType.Info, $":NG", "检测结果", false);
                    TestResult = "FAIL";
                }
                lbl_JudgeAll.Text = m检测总结果 ? "OK" : "NG";
                lbl_JudgeAll.BackColor = m检测总结果 ? Color.LimeGreen : Color.Red;

                int m测试顺序 = 0;
                prodectEndTime = System.DateTime.Now;
                try
                {
                    // 更新2D和3D视图显示
                    LjdExecuteResult result = _MeasureEx.ExecuteResult;
                    if (result.DstHeightImages.Length > 1)
                    {
                        _View2D.SetImage(result.DstHeightImages, result.DstGrayImages);
                        _View3D.SetImageEx(result.DstHeightImages, result.DstGrayImages);
                        _View2D.ColorRangeFitCommand();
                        _View2D.SetToolInfo(result.Results);
                        _View3D.LJView3D.ColorRangeFitCommand.Execute();
                        _View3D.LJView3D.SetToolInfo(result.Results);
                        SaveRawImage(result.DstHeightImage, result.DstGrayImage);

                    }
                    else
                    {
                        _View2D.SetImage(result.DstHeightImage, result.DstGrayImage);
                        _View3D.SetImageEx(result.DstHeightImage, result.DstGrayImage);
                        _View2D.ColorRangeFitCommand(); // 2D视图颜色范围适配
                        _View2D.SetToolInfo(result.Results); // 设置2D视图工具信息
                        _View3D.LJView3D.ColorRangeFitCommand.Execute(); // 3D视图颜色范围适配
                        _View3D.LJView3D.SetToolInfo(result.Results); // 设置3D视图工具信息
                        SaveRawImage(result.DstHeightImage, result.DstGrayImage);
                    }
                }
                catch
                {
                    LogBilingual(LogType.Error, $"", "UI更新失败，请联系工程师排查", false);
                }

                string receivedCode = receivedSendCode;
                if (Parameters.systemParam._Mes厂商 == "鸿海" && Parameters.systemParam.mesOnline)
                {
                    Task.Run(async () =>
                    {
                        try
                        {
                            // 1. 初始化MES客户端（替换为你的MES服务器地址）
                            MESApiClient鸿海 mesClient = new MESApiClient鸿海(Parameters.communication.mesurl);
                            // 2. 构造请求参数（匹配API文档范例）
                            MesUploadRequest request = new MesUploadRequest();

                            request.productNumber = Parameters.detectParams.productNumber; // 产品料号（范例：XXXXXXXX）
                            request.machineNo = Parameters.detectParams.machineNo;     // 机台号（范例：F-S.XXXXXX）
                            request.jigNo = Parameters.detectParams.JigNo;            // 治具号（范例：xxxx）
                            request.sn = receivedCode;         // SN（范例：Xxxxxxxx）
                            request.groupName = Parameters.detectParams.groupName;    // 工站号（范例：XXXXXXXX）
                            request.result = TestResult;              // 测试结果
                            request.startTime = prodectDetectTime.ToString("yyyyMMddHHmmss"); // 起始时间（API范例格式）
                            request.endTime = prodectEndTime.ToString("yyyyMMddHHmmss");   // 结束时间（API范例格式）
                            request.testUser = Parameters.detectParams.testUser;           // 作业员（API范例：G12333）

                            request.datas.AddRange(new List<FieldItem>
                            {
                                new FieldItem { FIELD_NAME = "TestHeightsResult", UNIT = "bool", FIELD_VALUE = m平面度均值结果.ToString() },
                                new FieldItem { FIELD_NAME = "TestFlatnessResult", UNIT = "bool", FIELD_VALUE = m高度均值结果.ToString() },
                                new FieldItem { FIELD_NAME = "TestConcentricityResult", UNIT = "bool", FIELD_VALUE = m同心度总结果.ToString() },
                                new FieldItem { FIELD_NAME = "TestPosizationResult", UNIT = "bool", FIELD_VALUE = m位置度总结果.ToString() },
                                new FieldItem { FIELD_NAME = "Concentricity", UNIT = "mm", FIELD_VALUE = CircleDistance }, // 同心度实测值（非limit）
                                new FieldItem { FIELD_NAME = "HeightsAverage", UNIT = "mm", FIELD_VALUE = heightsAvg },
                                new FieldItem { FIELD_NAME = "HeightsMax", UNIT = "mm", FIELD_VALUE = heightsMax },
                                new FieldItem { FIELD_NAME = "HeightsMin", UNIT = "mm", FIELD_VALUE = heightsMin },
                                new FieldItem { FIELD_NAME = "FlatnessAverage", UNIT = "mm", FIELD_VALUE = flatnesssAvg },
                                new FieldItem { FIELD_NAME = "FlatnessMax", UNIT = "mm", FIELD_VALUE = flatnesssMax },
                                new FieldItem { FIELD_NAME = "FlatnessMin", UNIT = "mm", FIELD_VALUE = flatnesssMin }
                           });

                            // 高度数组（按索引命名，区分每个测点）
                            for (int i = 0; i < heights高度.Length; i++)
                            {
                                request.datas.Add(new FieldItem
                                {
                                    FIELD_NAME = $"Heights_{i}", // 如Heights_0、Heights_1
                                    UNIT = "mm",
                                    FIELD_VALUE = heights高度[i]
                                });
                            }

                            // 平面度数组
                            for (int i = 0; i < heights平面度.Length; i++)
                            {
                                request.datas.Add(new FieldItem
                                {
                                    FIELD_NAME = $"Flatness_{i}",
                                    UNIT = "mm",
                                    FIELD_VALUE = heights平面度[i]
                                });
                            }

                            // 位置度X/Y偏差数组
                            for (int i = 0; i < xPosizations.Length; i++)
                            {
                                request.datas.Add(new FieldItem { FIELD_NAME = $"DeltaX_{i}", UNIT = "mm", FIELD_VALUE = xPosizations[i] });
                                request.datas.Add(new FieldItem { FIELD_NAME = $"DeltaY_{i}", UNIT = "mm", FIELD_VALUE = yPosizations[i] });
                            }

                            // ========== 3. 处理Limit/上下限字段 → 放入setting ==========
                            // 基础Limit字段
                            request.setting.AddRange(new List<FieldItem>
                            {
                                new FieldItem { FIELD_NAME = "ConcentricityLimit", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m位置度上限[9] },
                            });

                            // 高度上下限（数组整体传入，或按索引拆分）
                            request.setting.Add(new FieldItem { FIELD_NAME = "HeightsUpperLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m高度上限 });
                            request.setting.Add(new FieldItem { FIELD_NAME = "HeightsLowerLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m高度下限 });

                            // 平面度上下限
                            request.setting.Add(new FieldItem { FIELD_NAME = "FlatnessUpperLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m平面度上限 });
                            request.setting.Add(new FieldItem { FIELD_NAME = "FlatnessLowerLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m平面度下限 });

                            // 位置度X/Y上下限（先初始化数组，再添加）
                            double[] XUpperLimits = new double[4];
                            double[] XLowerLimits = new double[4];
                            double[] YUpperLimits = new double[4];
                            double[] YLowerLimits = new double[4];
                            for (int i = 0; i < 4; i++)
                            {
                                XUpperLimits[i] = Parameters.detectParams.m位置度上限[i];
                                XLowerLimits[i] = Parameters.detectParams.m位置度下限[i];
                                YUpperLimits[i] = Parameters.detectParams.m位置度上限[i + 4];
                                YLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];
                            }
                            request.setting.Add(new FieldItem { FIELD_NAME = "XUpperLimits", UNIT = "mm", FIELD_VALUE = XUpperLimits });
                            request.setting.Add(new FieldItem { FIELD_NAME = "XLowerLimits", UNIT = "mm", FIELD_VALUE = XLowerLimits });
                            request.setting.Add(new FieldItem { FIELD_NAME = "YUpperLimits", UNIT = "mm", FIELD_VALUE = YUpperLimits });
                            request.setting.Add(new FieldItem { FIELD_NAME = "YLowerLimits", UNIT = "mm", FIELD_VALUE = YLowerLimits });
                            var (response, errorMsg) = await mesClient.UploadMachineDataAsync(Parameters.communication.dataLoadApi, request);
                            if (!string.IsNullOrEmpty(errorMsg))
                            {
                                LogBilingual(LogType.Error, $"{errorMsg}", "上传检测数据失败,请检查网络通讯", false);
                            }
                            else
                            {
                                LogBilingual(LogType.Error, $"{response.Msg}", "上传检测数据成功！MES提示", false);
                                if (Parameters.systemParam.mes启用)
                                {
                                    if (receivedCode != Parameters.detectParams._Code样品)
                                    {
                                        var UploadSnData = new MESApiClient鸿海(Parameters.communication.mesurl);
                                        var requestUploadSnData = new MESUpdateSnRequest
                                        {
                                            MachineNo = Parameters.detectParams.machineNo, // 设备编号
                                            Sn = receivedCode,  // 产品SN
                                            GroupName = Parameters.detectParams.groupName, // 组名
                                            Result = TestResult,       // 测试结果（PASS/FAIL）
                                            TestUser = Parameters.detectParams.testUser,    // 测试人员
                                            WoNo = Parameters.detectParams.woNo    // 工单号
                                        };
                                        var (responserequestUploadSnData, errorMsgrequestUploadSnData) = await UploadSnData.UploadSnDataAsync(Parameters.communication.updatesfcApi, requestUploadSnData);
                                        if (!string.IsNullOrEmpty(errorMsg))
                                        {
                                            LogBilingual(LogType.Error, $"{errorMsg}", "更新路由失败！请检查网络通讯:", false);
                                        }
                                        else
                                        {
                                            LogBilingual(LogType.Error, $"{errorMsg}", "更新路由成功:", false);
                                        }
                                    }
                                    else
                                    {
                                        logger.Info($"样品SN,忽略更新路由", false);
                                        LogBilingual(LogType.Warning, $"{receivedCode}", "样品SN,忽略更新路由:", false);
                                    }
                                }
                                else
                                {
                                    LogBilingual(LogType.Warning, $"{receivedCode}", "SFC未启用,忽略更新路由:", false);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogBilingual(LogType.Error, $"{receivedCode}:{ex.Message}", "上传检测数据异常:", false);
                        }
                    });
                }
                else if (Parameters.systemParam._Mes厂商 == "泽鸿" && Parameters.systemParam.mesOnline)
                {
                    Task.Run(async () =>
                    {
                        try
                        {
                            // 1. 初始化MES客户端（替换为你的MES服务器地址）
                            MESApiClient鸿海 mesClient = new MESApiClient鸿海(Parameters.communication.mesurl);
                            // 2. 构造请求参数（匹配API文档范例）
                            MesUploadRequest泽鸿 request = new MesUploadRequest泽鸿();

                            request.States = Parameters.detectParams.productNumber; // 产品料号（范例：XXXXXXXX）
                            request.Barcode = Parameters.detectParams.machineNo;     // 机台号（范例：F-S.XXXXXX）
                            request.States = TestResult;              // 测试结果
                            request.Testtime = prodectDetectTime.ToString("yyyy-MM-dd HH:mm:ss"); // 起始时间（API范例格式）        

                            request.Test_list.AddRange(new List<FieldItem>
                            {
                                new FieldItem { FIELD_NAME = "TestHeightsResult", UNIT = "bool", FIELD_VALUE = m平面度均值结果.ToString() },
                                new FieldItem { FIELD_NAME = "TestFlatnessResult", UNIT = "bool", FIELD_VALUE = m高度均值结果.ToString() },
                                new FieldItem { FIELD_NAME = "TestConcentricityResult", UNIT = "bool", FIELD_VALUE = m同心度总结果.ToString() },
                                new FieldItem { FIELD_NAME = "TestPosizationResult", UNIT = "bool", FIELD_VALUE = m位置度总结果.ToString() },
                                new FieldItem { FIELD_NAME = "Concentricity", UNIT = "mm", FIELD_VALUE = CircleDistance }, // 同心度实测值（非limit）
                                new FieldItem { FIELD_NAME = "HeightsAverage", UNIT = "mm", FIELD_VALUE = heightsAvg },
                                new FieldItem { FIELD_NAME = "HeightsMax", UNIT = "mm", FIELD_VALUE = heightsMax },
                                new FieldItem { FIELD_NAME = "HeightsMin", UNIT = "mm", FIELD_VALUE = heightsMin },
                                new FieldItem { FIELD_NAME = "FlatnessAverage", UNIT = "mm", FIELD_VALUE = flatnesssAvg },
                                new FieldItem { FIELD_NAME = "FlatnessMax", UNIT = "mm", FIELD_VALUE = flatnesssMax },
                                new FieldItem { FIELD_NAME = "FlatnessMin", UNIT = "mm", FIELD_VALUE = flatnesssMin }
                           });

                            // 高度数组（按索引命名，区分每个测点）
                            for (int i = 0; i < heights高度.Length; i++)
                            {
                                request.Test_list.Add(new FieldItem
                                {
                                    FIELD_NAME = $"Heights_{i}", // 如Heights_0、Heights_1
                                    UNIT = "mm",
                                    FIELD_VALUE = heights高度[i]
                                });
                            }

                            // 平面度数组
                            for (int i = 0; i < heights平面度.Length; i++)
                            {
                                request.Test_list.Add(new FieldItem
                                {
                                    FIELD_NAME = $"Flatness_{i}",
                                    UNIT = "mm",
                                    FIELD_VALUE = heights平面度[i]
                                });
                            }

                            // 位置度X/Y偏差数组
                            for (int i = 0; i < xPosizations.Length; i++)
                            {
                                request.Test_list.Add(new FieldItem { FIELD_NAME = $"DeltaX_{i}", UNIT = "mm", FIELD_VALUE = xPosizations[i] });
                                request.Test_list.Add(new FieldItem { FIELD_NAME = $"DeltaY_{i}", UNIT = "mm", FIELD_VALUE = yPosizations[i] });
                            }

                            // ========== 3. 处理Limit/上下限字段 → 放入setting ==========
                            // 基础Limit字段
                            request.Test_list.AddRange(new List<FieldItem>
                            {
                                new FieldItem { FIELD_NAME = "ConcentricityLimit", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m位置度上限[9] },
                            });

                            // 高度上下限（数组整体传入，或按索引拆分）
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "HeightsUpperLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m高度上限 });
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "HeightsLowerLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m高度下限 });

                            // 平面度上下限
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "FlatnessUpperLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m平面度上限 });
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "FlatnessLowerLimits", UNIT = "mm", FIELD_VALUE = Parameters.detectParams.m平面度下限 });

                            // 位置度X/Y上下限（先初始化数组，再添加）
                            double[] XUpperLimits = new double[4];
                            double[] XLowerLimits = new double[4];
                            double[] YUpperLimits = new double[4];
                            double[] YLowerLimits = new double[4];
                            for (int i = 0; i < 4; i++)
                            {
                                XUpperLimits[i] = Parameters.detectParams.m位置度上限[i];
                                XLowerLimits[i] = Parameters.detectParams.m位置度下限[i];
                                YUpperLimits[i] = Parameters.detectParams.m位置度上限[i + 4];
                                YLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];
                            }
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "XUpperLimits", UNIT = "mm", FIELD_VALUE = XUpperLimits });
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "XLowerLimits", UNIT = "mm", FIELD_VALUE = XLowerLimits });
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "YUpperLimits", UNIT = "mm", FIELD_VALUE = YUpperLimits });
                            request.Test_list.Add(new FieldItem { FIELD_NAME = "YLowerLimits", UNIT = "mm", FIELD_VALUE = YLowerLimits });
                            var  errorMsg = await mesClient.UploadMachineDataAsync泽鸿(Parameters.communication.dataLoadApi, request);
                            if (!string.IsNullOrEmpty(errorMsg))
                            {
                                LogBilingual(LogType.Error, $"{errorMsg}", "上传检测数据失败,请检查网络通讯", false);
                            }
                            else
                            {
                                LogBilingual(LogType.Error, $"{errorMsg}", "上传检测数据成功！MES提示", false);
                                if (Parameters.systemParam.mes启用)
                                {
                                    if (receivedCode != Parameters.detectParams._Code样品)
                                    {
                                        var UploadSnData = new MESApiClient鸿海(Parameters.communication.mesurl);
                                        var requestUploadSnData = new MESUpdateSnRequest
                                        {
                                            MachineNo = Parameters.detectParams.machineNo, // 设备编号
                                            Sn = receivedCode,  // 产品SN
                                            GroupName = Parameters.detectParams.groupName, // 组名
                                            Result = TestResult,       // 测试结果（PASS/FAIL）
                                            TestUser = Parameters.detectParams.testUser,    // 测试人员
                                            WoNo = Parameters.detectParams.woNo    // 工单号
                                        };
                                        var (responserequestUploadSnData, errorMsgrequestUploadSnData) = await UploadSnData.UploadSnDataAsync(Parameters.communication.updatesfcApi, requestUploadSnData);
                                        if (!string.IsNullOrEmpty(errorMsg))
                                        {
                                            LogBilingual(LogType.Error, $"{errorMsg}", "更新路由失败！请检查网络通讯:", false);
                                        }
                                        else
                                        {
                                            LogBilingual(LogType.Error, $"{errorMsg}", "更新路由成功:", false);
                                        }
                                    }
                                    else
                                    {
                                        logger.Info($"样品SN,忽略更新路由", false);
                                        LogBilingual(LogType.Warning, $"{receivedCode}", "样品SN,忽略更新路由:", false);
                                    }
                                }
                                else
                                {
                                    LogBilingual(LogType.Warning, $"{receivedCode}", "SFC未启用,忽略更新路由:", false);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogBilingual(LogType.Error, $"{receivedCode}:{ex.Message}", "上传检测数据异常:", false);
                        }
                    });
                }
                    #region 宝德MES数据记录
                    /// <summary>
                    /// 宝德MES系统数据记录
                    /// 功能说明：
                    /// 1. 创建宝德MES数据记录对象
                    /// 2. 填充基本检测数据
                    /// 3. 填充详细测量数据（高度、平面度、位置度等）
                    /// 4. 保存数据到CSV文件
                    /// 5. 记录操作日志
                    /// </summary>
                    string customBaseDir = Parameters.communication.CSVSavePath; // 可选：自定义存储目录
                if (Parameters.systemParam._Mes厂商 == "宝德")
                {
                    using (var csvLogger = new CsvDataHelper宝德(customBaseDir))
                    {
                        try
                        {
                            //2. 创建并填充检测数据对象
                            string duration = (prodectEndTime - prodectDetectTime).TotalSeconds.ToString() + "/s";
                            var measurementData = new CsvDataHelper宝德.MeasurementData
                            {
                                Serial = receivedCode,
                                Assy_PN = Parameters.systemParam.m制单,
                                Date_Time = prodectDetectTime.ToString("yyyy-MM-dd HH:mm:ss"), // 严格遵循格式
                                Station = Parameters.systemParam.m主机名称,
                                FailCode = TestResult,
                                Duration = duration,
                                Operator = Parameters.detectParams.m测试人员,
                                Work_Order = Parameters.detectParams.m工单,

                                TestFlatnessResult = m平面度均值结果.ToString(),
                                TestHeightsResult = m高度均值结果.ToString(),
                                TestConcentricityResult = m同心度总结果.ToString(),
                                TestPositionResult = m位置度总结果.ToString()
                            };
                            // 4. 填充平面度相关数据（20个平面度值 + 均值/最大/最小 + 上下限）
                            measurementData.HeightsAverage = heightsAvg;
                            measurementData.HeightsMax = heightsMax;
                            measurementData.HeightsMin = heightsMin;
                            measurementData.FlatnessAverage = flatnesssAvg;
                            measurementData.FlatnessMax = flatnesssMax;
                            measurementData.FlatnessMin = flatnesssMin;
                            measurementData.Concentricity = CircleDistance;
                            measurementData.ConcentricityLimit = Parameters.detectParams.m位置度上限[9];
                            for (ushort i = 0; i < Parameters.detectParams.m高度工具数; i++)
                            {
                                measurementData.HeightsAverages[i] = averages[i]; // 示例值                                                                                                 
                            }
                            for (ushort i = 0; i < Parameters.detectParams.m平面度测量数; i++)
                            {
                                measurementData.Flatness[i] = heights平面度[i]; // 示例值                                                                                                 
                            }
                            // 赋值100个高度值（索引0-99）
                            for (ushort i = 0; i < Parameters.detectParams.m高度测量数; i++)
                            {
                                measurementData.Heights[i] = heights高度[i]; // 示例值                                                          
                            }
                            for (ushort i = 0; i < 4; i++)
                            {
                                measurementData.DeltaX[i] = xPosizations[i];// ▲Xi
                                measurementData.DeltaY[i] = yPosizations[i]; // ▲Yi
                            }
                            for (ushort i = 0; i < Parameters.detectParams.m平面度测量数; i++)
                            {
                                measurementData.FlatnessUpperLimits[i] = Parameters.detectParams.m平面度Max; // 上限
                                measurementData.FlatnessLowerLimits[i] = Parameters.detectParams.m平面度Min; // 下限                                                                                                     
                            }
                            for (ushort i = 0; i < Parameters.detectParams.m高度工具数; i++)
                            {
                                measurementData.HeightsUpperLimits[i] = Parameters.detectParams.m高度上限[i]; // 上限
                                measurementData.HeightsLowerLimits[i] = Parameters.detectParams.m高度下限[i]; // 下限
                            }

                            for (ushort i = 0; i < 4; i++)
                            {
                                measurementData.XUpperLimits[i] = Parameters.detectParams.m位置度上限[i];        // Xi上限
                                measurementData.XLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];        // Xi下限
                                measurementData.YUpperLimits[i] = Parameters.detectParams.m位置度上限[i];        // Yi上限
                                measurementData.YLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];        // Yi下限
                            }
                            // 6. 记录数据到CSV（自动按 "日期/产品名" 组织文件）
                            csvLogger.LogData(measurementData, Parameters.communication.productName, ref m测试顺序);
                            LogBilingual(LogType.Success, $"{receivedSendCode}", "CSV插入成功:", false);
                        }
                        catch (Exception ex)
                        {
                            LogBilingual(LogType.Error, $"{ex.Message}", "CSV插入失败,请检查占用:", false);
                        }
                    }
                }
                #endregion
                else
                {
                    using (var csvLogger = new CsvDataLogger(customBaseDir))
                    {
                        try
                        {
                            //2. 创建并填充检测数据对象
                            var measurementData = new CsvDataLogger.MeasurementData
                            {
                                TestTime = prodectDetectTime.ToString("yyyy-MM-dd HH:mm:ss"), // 严格遵循格式
                                machineNo = Parameters.detectParams.machineNo,
                                sn = receivedCode,
                                groupName = Parameters.detectParams.groupName,
                                result = TestResult,
                                testUser = Parameters.detectParams.testUser,
                                woNo = Parameters.detectParams.woNo,
                                TestFlatnessResult = m平面度均值结果.ToString(),
                                TestHeightsResult = m高度均值结果.ToString(),
                                TestConcentricityResult = m同心度总结果.ToString(),
                                TestPoszationResult = m位置度总结果.ToString(),
                                // 导热膏结果相关属性
                                TestThermalPasteLengthResult = m长度检测结果.ToString(),
                                TestThermalPasteWidthResult = m宽度检测结果.ToString(),
                                TestThermalPasteAreaResult = m面积检测结果.ToString(),
                                TestThermalPasteDiameterResult = m直径检测结果.ToString(),
                                TestThermalPastePitResult = m凹坑检测结果.ToString()
                            };
                            // 4. 填充平面度相关数据（20个平面度值 + 均值/最大/最小 + 上下限）
                            measurementData.HeightsAverage = heightsAvg;
                            measurementData.HeightsMax = heightsMax;
                            measurementData.HeightsMin = heightsMin;
                            measurementData.FlatnessAverage = flatnesssAvg;
                            measurementData.FlatnessMax = flatnesssMax;
                            measurementData.FlatnessMin = flatnesssMin;
                            measurementData.Concentricity = CircleDistance;

                            // 导热膏数值相关属性
                            measurementData.ThermalPasteLength = d长度;
                            measurementData.ThermalPasteWidth = d宽度;
                            measurementData.ThermalPasteArea = d面积;
                            measurementData.ThermalPasteDiameter = d直径;
                            measurementData.ThermalPastePit = d凹坑;

                            measurementData.ConcentricityLimit = Parameters.detectParams.m位置度上限[9];
                            for (ushort i = 0; i < Parameters.detectParams.m高度工具数; i++)
                            {
                                measurementData.HeightsAverages[i] = averages[i]; // 示例值                                                                                                 
                            }
                            for (ushort i = 0; i < Parameters.detectParams.m平面度测量数; i++)
                            {
                                measurementData.Flatness[i] = heights平面度[i]; // 示例值                                                                                                 
                            }
                            // 赋值100个高度值（索引0-99）
                            for (ushort i = 0; i < Parameters.detectParams.m高度测量数; i++)
                            {
                                measurementData.Heights[i] = heights高度[i]; // 示例值                                                          
                            }
                            for (ushort i = 0; i < 4; i++)
                            {
                                measurementData.DeltaX[i] = xPosizations[i];// ▲Xi
                                measurementData.DeltaY[i] = yPosizations[i]; // ▲Yi
                            }
                            for (ushort i = 0; i < Parameters.detectParams.m平面度测量数; i++)
                            {
                                measurementData.FlatnessUpperLimits[i] = Parameters.detectParams.m平面度Max; // 上限
                                measurementData.FlatnessLowerLimits[i] = Parameters.detectParams.m平面度Min; // 下限                                                                                                     
                            }
                            for (ushort i = 0; i < Parameters.detectParams.m高度工具数; i++)
                            {
                                measurementData.HeightsUpperLimits[i] = Parameters.detectParams.m高度上限[i]; // 上限
                                measurementData.HeightsLowerLimits[i] = Parameters.detectParams.m高度下限[i]; // 下限
                            }

                            for (ushort i = 0; i < 4; i++)
                            {
                                measurementData.XUpperLimits[i] = Parameters.detectParams.m位置度上限[i];        // Xi上限
                                measurementData.XLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];        // Xi下限
                                measurementData.YUpperLimits[i] = Parameters.detectParams.m位置度上限[i];        // Yi上限
                                measurementData.YLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];        // Yi下限
                            }
                            // 6. 记录数据到CSV（自动按 "日期/产品名" 组织文件）
                            csvLogger.LogData(measurementData, Parameters.communication.productName, ref m测试顺序);
                            LogBilingual(LogType.Success, $"{receivedSendCode}", "CSV插入成功:", false);
                        }
                        catch (Exception ex)
                        {
                            LogBilingual(LogType.Error, $"{ex.Message}", "CSV插入失败,请检查占用:", false);
                        }
                    }
                }
                #region
                
                //Task.Run(() =>
                //{
                //    if (PLCCommunication._plcConnectResult)
                //    {
                //        PLCCommunication._networkTcpDevice.Write("35758", (ushort)m测试顺序);
                //        PLCCommunication._networkTcpDevice.Write("35759", Parameters.detectParams.m开工ID);
                //        PLCCommunication._networkTcpDevice.Write("35765", prodectDetectTime.ToString("yyMMddHHmmss"));
                //        PLCCommunication._networkTcpDevice.Write("35771", Parameters.detectParams.m主机名称);
                //        PLCCommunication._networkTcpDevice.Write("35781", Parameters.detectParams.m测试人员);
                //        PLCCommunication._networkTcpDevice.Write("35791", Parameters.detectParams.m线别);
                //        PLCCommunication._networkTcpDevice.Write("35801", Parameters.detectParams.m成代);
                //        PLCCommunication._networkTcpDevice.Write("35809", Parameters.detectParams.m制单);
                //        PLCCommunication._networkTcpDevice.Write("35814", Parameters.detectParams.m工单);
                //        PLCCommunication._networkTcpDevice.Write("35822", receivedCode);
                //        if (m检测总结果)
                //        {
                //            PLCCommunication._networkTcpDevice.Write("35837", (ushort)1);
                //        }
                //        else
                //        {
                //            PLCCommunication._networkTcpDevice.Write("35837", (ushort)2);
                //        }
                //        PLCCommunication._networkTcpDevice.Write("35838", Parameters.detectParams.mSfcSoftVer);
                //        PLCCommunication._networkTcpDevice.Write("35841", NgCode);
                //        PLCCommunication._networkTcpDevice.Write("34400.10", !m检测总结果);
                //        PLCCommunication._networkTcpDevice.Write("34400.14", !m高度均值结果);
                //        PLCCommunication._networkTcpDevice.Write("34407.13", !m平面度均值结果);
                //        PLCCommunication._networkTcpDevice.Write("34411.12", !m位置度总结果);
                //        PLCCommunication._networkTcpDevice.Write("35863", heightsAvg * 1000);
                //        PLCCommunication._networkTcpDevice.Write("35864", heightsMax * 1000);
                //        PLCCommunication._networkTcpDevice.Write("35865", heightsMin * 1000);
                //        PLCCommunication._networkTcpDevice.Write("35866", heights高度 * 1000);
                //        PLCCommunication._networkTcpDevice.Write("35966", (ushort)(Parameters.detectParams.m高度上限[0] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35967", (ushort)(Parameters.detectParams.m高度上限[1] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35968", (ushort)(Parameters.detectParams.m高度上限[2] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35969", (ushort)(Parameters.detectParams.m高度上限[3] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35970", (ushort)(Parameters.detectParams.m高度下限[0] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35971", (ushort)(Parameters.detectParams.m高度下限[1] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35972", (ushort)(Parameters.detectParams.m高度下限[2] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35973", (ushort)(Parameters.detectParams.m高度下限[3] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("35974", flatnesssAvg * 1000);
                //        PLCCommunication._networkTcpDevice.Write("35975", flatnesssMax * 1000);
                //        PLCCommunication._networkTcpDevice.Write("35976", flatnesssMin * 1000);
                //        PLCCommunication._networkTcpDevice.Write("35977", heights平面度 * 1000);
                //        for (ushort i = 0; i < 20; i++)
                //        {
                //            PLCCommunication._networkTcpDevice.Write((35997 + i).ToString(), (short)(Parameters.detectParams.m平面度Max * 1000));
                //            PLCCommunication._networkTcpDevice.Write((36017 + i).ToString(), (short)(Parameters.detectParams.m平面度Min * 1000));
                //            i++;
                //        }
                //        for(ushort i = 0; i < 4; i++)
                //        {
                //            PLCCommunication._networkTcpDevice.Write((36037 + i*2).ToString(), (short)xPosizations[i] * 1000);
                //            PLCCommunication._networkTcpDevice.Write((36038 + i*2).ToString(), (short)yPosizations[i] * 1000);
                //        }
                //        PLCCommunication._networkTcpDevice.Write((36037 + 8).ToString(), (short)CircleDistance * 1000);
                //        for (ushort i = 0; i < 4; i++)
                //        {
                //            PLCCommunication._networkTcpDevice.Write((36047 + i * 2).ToString(), (short)(Parameters.detectParams.m位置度上限[i] * 1000));
                //            PLCCommunication._networkTcpDevice.Write((36048 + i * 2).ToString(), (short)(Parameters.detectParams.m位置度下限[i] * 1000));
                //            PLCCommunication._networkTcpDevice.Write((36057 + i * 2).ToString(), (short)(Parameters.detectParams.m位置度上限[i+5] * 1000));
                //            PLCCommunication._networkTcpDevice.Write((36058 + i * 2).ToString(), (short)(Parameters.detectParams.m位置度下限[i+5] * 1000));
                //        }
                //        PLCCommunication._networkTcpDevice.Write((36047 + 8).ToString(), (short)(Parameters.detectParams.m位置度上限[9] * 1000));
                //        PLCCommunication._networkTcpDevice.Write("512", (short)1);
                //    }
                //});
                #endregion
                string dbPath = Path.Combine(Parameters.communication.CSVSavePath, Parameters.communication.productName + ".db");
                using (var sqliteLogger = new SqliteDataLogger(dbPath))
                {
                    try
                    {
                        // 2. 创建并填充检测数据（与CSV版本完全一致）
                        var measurementData = new SqliteDataLogger.MeasurementData
                        {
                            TestTime = prodectDetectTime.ToString("yyyy-MM-dd HH:mm:ss"), // 严格遵循格式
                            MachineNo = Parameters.detectParams.machineNo,
                            Barcode = receivedCode,
                            ProductCode = Parameters.communication.productName,
                            GroupName = Parameters.detectParams.groupName,
                            TestResult = TestResult,
                            TestUser = Parameters.detectParams.testUser,
                            WoNo = Parameters.detectParams.woNo,
                            TestFlatnessResult = m平面度均值结果.ToString(),
                            TestHeightsResult = m高度均值结果.ToString(),
                            TestConcentricityResult = m同心度总结果.ToString(),
                            TestPosizationResult = m位置度总结果.ToString()
                        };

                        measurementData.HeightsAverage = heightsAvg;
                        measurementData.HeightsMax = heightsMax;
                        measurementData.HeightsMin = heightsMin;
                        measurementData.FlatnessAverage = flatnesssAvg;
                        measurementData.FlatnessMax = flatnesssMax;
                        measurementData.FlatnessMin = flatnesssMin;
                        measurementData.Concentricity = CircleDistance;
                        measurementData.ConcentricityLimit = Parameters.detectParams.m位置度上限[9];
                        for (ushort i = 0; i < Parameters.detectParams.m高度工具数; i++)
                        {
                            measurementData.HeightsAverages[i] = averages[i]; // 示例值                                                                                                 
                        }
                        for (ushort i = 0; i < heights平面度.Length; i++)
                        {
                            measurementData.Flatness[i] = heights平面度[i]; // 示例值
                            measurementData.FlatnessUpperLimits[i] = Parameters.detectParams.m平面度Max; // 上限
                            measurementData.FlatnessLowerLimits[i] = Parameters.detectParams.m平面度Min; // 下限
                        }
                        for (ushort i = 0; i < heights高度.Length; i++)
                        {
                            if (Parameters.detectParams.m高度数据保存)
                            {
                                measurementData.Heights[i] = heights高度[i]; // 示例值
                            }
                        }
                        for (ushort i = 0; i < 4; i++)
                        {
                            measurementData.DeltaX[i] = xPosizations[i];// ▲Xi
                            measurementData.DeltaY[i] = yPosizations[i]; // ▲Yi
                        }
                        for (ushort i = 0; i < Parameters.detectParams.m平面度测量数; i++)
                        {
                            measurementData.FlatnessUpperLimits[i] = Parameters.detectParams.m平面度Max; // 上限
                            measurementData.FlatnessLowerLimits[i] = Parameters.detectParams.m平面度Min; // 下限
                        }
                        for (ushort i = 0; i < Parameters.detectParams.m高度工具数; i++)
                        {
                            measurementData.HeightsUpperLimits[i] = Parameters.detectParams.m高度上限[i]; // 上限
                            measurementData.HeightsLowerLimits[i] = Parameters.detectParams.m高度下限[i]; // 下限
                        }
                        for (ushort i = 0; i < 4; i++)
                        {
                            measurementData.XUpperLimits[i] = Parameters.detectParams.m位置度上限[i];        // Xi上限
                            measurementData.XLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];    // Xi下限
                            measurementData.YUpperLimits[i] = Parameters.detectParams.m位置度上限[i];        // Yi上限
                            measurementData.YLowerLimits[i] = Parameters.detectParams.m位置度下限[i + 4];    // Yi下限

                        }

                        bool success = sqliteLogger.LogData(measurementData);
                        if (success)
                        {
                            LogBilingual(LogType.Success, $"{receivedCode}", "数据库插入成功:", false);
                        }
                    }

                    catch (Exception ex)
                    {
                        LogBilingual(LogType.Success, $"{receivedCode},{ex.Message}", "数据库插入失败,请检查数据库:", false);
                    }
                    if (currentUserRole != "开发员")
                    {
                        receivedSendCode = "";
                        txtReceivedData1.Text = "";
                        m触发顺序逻辑 = 0;
                    }
                    Task.Run(() => CleanFile());
                }
            }
            catch (Exception ex)
            {
                LogBilingual(LogType.Success, $"{receivedSendCode},{ex.Message}", "检测流程执行错误:", false);
                if (currentUserRole != "开发员")
                {
                    receivedSendCode = "";
                    txtReceivedData1.Text = "";
                    m触发顺序逻辑 = 0;
                }
                if (PLCCommunication._plcConnectResult)
                    PLCCommunication._networkTcpDevice.Write(Parameters.plcParams.ResultWriteAdd, (short)2);
            }
#endif
        }

        private bool SaveRawImage(LHeightImage filteredHegiht, LGrayImage filterGray)
        {
            try
            {               
                string directoryInfo = Path.Combine(Parameters.communication.CSVSavePath, prodectDetectTime.ToString("yyyy-MM-dd"));

                if (Parameters.communication.CSVSavePath != null && !string.IsNullOrEmpty(Parameters.communication.CSVSavePath) && filteredHegiht.IsEnable())
                {
                    if (!Directory.Exists(directoryInfo))
                    {
                        Directory.CreateDirectory(directoryInfo);
                    }
                    filteredHegiht.Write(Path.Combine(directoryInfo, $"{receivedDataCode}-height.png"));
                    filterGray.Write(Path.Combine(directoryInfo, $"{receivedDataCode}-gray.png"));
                }

                return true;
            }
            catch
            {
            }

            return false;
        }
        private static void CleanFile()
        {
            if (Parameters.communication.LogFileExistDay == 0)
            {
                Parameters.communication.LogFileExistDay = 1;
                return;
            }
            if (Directory.Exists(Parameters.communication.ImagePath))
            {
                DirectoryInfo di = new DirectoryInfo(Parameters.communication.ImagePath);
                FileSystemInfo[] fileinfo = di.GetFileSystemInfos();  //返回目录中所有文件和子目录
                foreach (FileSystemInfo i in fileinfo)
                {
                    if (i is DirectoryInfo)            //判断是否文件夹
                    {
                        DirectoryInfo subdir = new DirectoryInfo(i.FullName);
                        DateTime dates = Convert.ToDateTime(i.CreationTime);
                        if (dates <= DateTime.Now.AddDays(-Parameters.communication.LogFileExistDay))
                        {
                            subdir.Delete(true);          //删除子目录和文件
                        }
                    }
                    else
                    {
                        DateTime dates = Convert.ToDateTime(i.CreationTime);
                        if (dates <= DateTime.Now.AddDays(-Parameters.communication.LogFileExistDay))
                        {
                            File.Delete(i.FullName);      //删除指定文件
                        }

                    }
                }
            }
            else
            {
                Directory.CreateDirectory(Parameters.communication.ImagePath);
            }
        }
        /// <summary>
        /// 使用正则表达式提取高度值
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>高度值数组</returns>
        // 优化的提取方法
        private void ExtractPosizationWithRegex(ref double[] posizations, int index, string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            // 匹配基准平行距离后面的数值
            Match match = Regex.Match(text, @"基准平行距离\s*([\d.]+)");

            if (match.Success && float.TryParse(match.Groups[1].Value, out float distance))
            {
                // 四舍五入到最近的整数，然后转换为short
                posizations[index] = (double)(((short)(distance * 1000)) / 1000.0);
            }
            else
            {
                // 如果没有匹配到，可以设置默认值或保持原值
                posizations[index] = 0; // 或者不赋值保持原值
            }
        }

        /// <summary>
        /// 使用正则表达式提取高度值
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>高度值数组</returns>
        static void ExtractHeightsWithRegex(ref List<double> heights, ref List<double> heightsAverage, string input)
        {
            // 匹配模式：平均高度 后面跟着数字（可能包含小数点）
            Regex regex = new Regex(@"平均高度\s+(\d+\.\d+)");
            MatchCollection matches = regex.Matches(input);
            double currentAverage = 0.0;
            List<double> averages = new List<double>();

            foreach (Match match in matches)
            {
                if (match.Groups[1].Success)
                {
                    if (float.TryParse(match.Groups[1].Value, out float height))
                    {
                        double processedHeight = (double)(((short)(height * 1000)) / 1000.0);
                        // 添加到列表
                        heights.Add(processedHeight);
                        averages.Add(processedHeight); // 转换为short类型并乘以1000
                        if (heights.Count > 0)
                        {
                            currentAverage = Math.Truncate(averages.Sum() / averages.Count * 10000) / 10000;
                        }
                    }

                }

            }
            if (currentAverage != 0)
            {
                heightsAverage.Add(currentAverage);
            }
        }

        /// <summary>
        /// 使用正则表达式提取平面度值
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>平面度值数组</returns>
        static void ExtractFlatnessWithRegex(ref List<double> heights, string input)
        {
            // 匹配模式：平面度 后面跟着数字（可能包含小数点）
            Regex regex = new Regex(@"平面度\s+(\d+\.\d+)");
            MatchCollection matches = regex.Matches(input);

            foreach (Match match in matches)
            {
                if (match.Groups[1].Success)
                {
                    if (float.TryParse(match.Groups[1].Value, out float height))
                    {
                        heights.Add((double)(((short)(height * 1000)) / 1000.0)); // 转换为short类型并乘以1000
                    }
                }
            }
        }
        private void ExtractPosizationWithCircle(ref double CircleDistance, string input)
        {
            Regex regex = new Regex(@"基准平行距离\s+(\d+\.\d+)");
            MatchCollection matches = regex.Matches(input);

            foreach (Match match in matches)
            {
                if (match.Groups[1].Success)
                {
                    if (double.TryParse(match.Groups[1].Value, out double height))
                    {
                        CircleDistance = height; // 转换为short类型并乘以1000
                        break;
                    }
                }
            }
        }


        /// <summary>
        /// 提取导热膏面积数值
        /// </summary>
        /// <param name="areaValue">输出参数：提取到的面积值</param>
        /// <param name="input">输入文本</param>
        /// <returns>是否提取成功</returns>
        private bool ExtractThermalPasteArea(ref double areaValue, string input)
        {
            // 正则规则：匹配导热膏面积 + 任意字符 + 面积 + 空格 + 数值（整数.小数）
            // \s* 匹配任意空白符，\d+ 匹配整数部分，\.\d+ 匹配小数部分
            Regex regex = new Regex(@"导热膏面积[\s\S]+?面积\s*(\d+\.\d+)");
            Match match = regex.Match(input);

            // 验证匹配成功且数值组有效
            if (match.Success && match.Groups[1].Success)
            {
                // 解析为double，保证精度且避免溢出
                if (double.TryParse(match.Groups[1].Value, out double extractedArea))
                {
                    areaValue = extractedArea;
                    return true;
                }
            }
            return false;
        }
        /// <summary>
        /// 提取导热膏面积数值
        /// </summary>
        /// <param name="areaValue">输出参数：提取到的面积值</param>
        /// <param name="input">输入文本</param>
        /// <returns>是否提取成功</returns>
        private bool ExtractThermalArea(ref double areaValue, string input)
        {
            // 正则规则：匹配导热膏面积 + 任意字符 + 面积 + 空格 + 数值（整数.小数）
            // \s* 匹配任意空白符，\d+ 匹配整数部分，\.\d+ 匹配小数部分
            Regex regex = new Regex(@"导热膏凹坑[\s\S]+?面积\s*(\d+\.\d+)");
            Match match = regex.Match(input);

            // 验证匹配成功且数值组有效
            if (match.Success && match.Groups[1].Success)
            {
                // 解析为double，保证精度且避免溢出
                if (double.TryParse(match.Groups[1].Value, out double extractedArea))
                {
                    areaValue = extractedArea;
                    return true;
                }
            }
            return false;
        }
        private void ExtractPosizationWithHeight(ref double value, string input)
        {
            Regex regex = new Regex(@"导热膏长度[\s\S]+?平均\s+(\d+\.\d+)");
            MatchCollection matches = regex.Matches(input);

            foreach (Match match in matches)
            {
                if (match.Groups[1].Success)
                {
                    if (double.TryParse(match.Groups[1].Value, out double height))
                    {
                        value = height; // 转换为short类型并乘以1000
                        break;
                    }
                }
            }
        }
        // 修正后的提取方法
        private void ExtractPosizationWithWight(ref double value, string input)
        {
            // 正则规则：匹配「导热膏宽度」后任意字符（换行/空格）+「平均」+ 空格 + 数字（整数+小数）
            Regex regex = new Regex(@"导热膏宽度[\s\S]+?平均\s+(\d+\.\d+)");
            Match match = regex.Match(input); // 单次匹配即可，无需Matches

            if (match.Success && match.Groups[1].Success)
            {
                // 直接解析为double，避免float精度丢失和short溢出风险
                if (double.TryParse(match.Groups[1].Value, out double width))
                {
                    value = width; // 转换为short类型并乘以1000
                }
            }
        }
        /// <summary>
        /// 提取导热膏直径数值
        /// </summary>
        /// <param name="diameterValue">输出参数：提取到的直径值</param>
        /// <param name="input">输入文本</param>
        /// <returns>是否提取成功</returns>
        private bool ExtractThermalPasteDiameter(ref double diameterValue, string input)
        {
            // 正则规则：匹配导热膏直径 + 任意字符 + 直径 + 空格 + 数值（整数/小数）
            // (\d+(\.\d+)?) 兼容 0.000、123、456.789 等格式
            Regex regex = new Regex(@"导热膏直径[\s\S]+?直径\s*(\d+(\.\d+)?)");
            Match match = regex.Match(input);

            // 验证匹配成功且数值组有效
            if (match.Success && match.Groups[1].Success)
            {
                // 解析为double，保证精度（兼容0.000这类小数）
                if (double.TryParse(match.Groups[1].Value, out double extractedDiameter))
                {
                    diameterValue = extractedDiameter;
                    return true;
                }
            }

            // 提取失败时重置为0
            diameterValue = 0;
            return false;
        }
        /// <summary>
        /// 编辑工具菜单点击事件
        /// </summary>
        private void 编辑工具ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Stop();
#if debug
             _MeasureEx?.SetToolParameter();
#endif
        }

        /// <summary>
        /// 检测判定菜单点击事件
        /// </summary>
        private void 检测判定ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Stop();
#if debug
            _MeasureEx?.SetJudgement();
#endif
        }

        /// <summary>
        /// 设定输出对象菜单点击事件
        /// </summary>
        private void 设定输出对象ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Stop();
#if debug
            _MeasureEx?.SetDataExport();
#endif
        }

        /// <summary>
        /// 主窗体关闭事件处理
        /// </summary>
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
#if debug
            if (_MeasureEx != null)
            {
                _MeasureEx.StopImageReceiving(); // 停止图像接收
                _MeasureEx.Dispose();
            }
#endif
            serialManager1.Dispose();
            serialManager2.Dispose();
            if (PLCCommunication._plcConnectResult)
            {
                PLCCommunication._networkTcpDevice.Write("504", (short)0);
                PLCCommunication._networkTcpDevice.Dispose();
            }
        }


        /// <summary>
        /// 选择图片文件夹按钮点击事件
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // 设置文件过滤器，只显示图片文件
                openFileDialog.Filter = "图片文件 Image File|*.jpg;*.jpeg;*.png;*.bmp;*.gif|所有文件 All File|*.*";
                openFileDialog.Title = "选择图片文件 Please Choose Image File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string imagePath = openFileDialog.FileName;
                    string imageName = System.IO.Path.GetFileName(imagePath);
                    string directory = System.IO.Path.GetDirectoryName(imagePath);
                    tbx_ImgFolder.Text = imagePath;
                }
            }
        }

        /// <summary>
        /// 系统参数设置菜单点击事件
        /// </summary>
        private void 系统参数设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            Frm_系统参数 setForm = new Frm_系统参数();
            setForm.ShowDialog();
            lab_工程路径.Text = string.Format("项目路径：{0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);
            ReRun_Loading(); // 重新加载测量对象
        }

        /// <summary>
        /// 2D视图面板双击事件
        /// </summary>
        private void panel_View2D_DoubleClick(object sender, EventArgs e)
        {
            // 双击事件处理（当前为空）
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (PLCCommunication._plcConnectResult)
            {
                PLCCommunication._networkTcpDevice.Write("504", (short)0);
            }
            UpdateUIBasedOnRole();
        }

        private void txtReceivedData1_TextChanged(object sender, EventArgs e)
        {
            if (currentUserRole == "开发员")
            {
                receivedDataCode = txtReceivedData1.Text;
                lab_ReadCodeResult.Text = "开发测试中";
                lab_ReadCodeResult.BackColor = Color.Green;
                if (PLCCommunication._plcConnectResult)
                {
                    PLCCommunication._networkTcpDevice.Write("502", (short)1);
                    PLCCommunication._networkTcpDevice.Write("5822", receivedDataCode);
                }
                prodectDetectTime = DateTime.Now;
                //}
                //else
                //{
                //    UIdataCode();
            }
        }
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams._CodeLength = (int)numericUpDown1.Value;
            XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
        }

        private void txtCodeJudgeString_TextChanged(object sender, EventArgs e)
        {
            Parameters.detectParams._CodeJudgeString = txtCodeJudgeString.Text;
            XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
        }

        private void 数据查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            m条码响应 = false;
            timer1.Stop();
            Frm_数据查询 dataSearch = new Frm_数据查询();
            dataSearch.ShowDialog();
            m条码响应 = true;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        // 根据用户角色更新UI
        private void UpdateUIBasedOnRole()
        {
            lblUserInfo.Text = $"用户:{currentUsername},角色:{currentUserRole}";
            // 只有管理员可以看到修改密码按钮
            修改密码ToolStripMenuItem.Visible = currentUserRole == "管理员" || currentUserRole == "开发员";
            MesApiToolStripMenuItem.Enabled = currentUserRole == "管理员" || currentUserRole == "开发员";
            txtCodeJudgeString.Enabled = currentUserRole == "管理员" || currentUserRole == "开发员";
            numericUpDown1.Enabled = currentUserRole == "管理员" || currentUserRole == "开发员"; 
            // 根据不同角色显示不同的功能区域
            switch (currentUserRole)
            {
                case "管理员":
                    {
                        编辑工具ToolStripMenuItem.Enabled = true;
                        检测判定ToolStripMenuItem.Enabled = true;
                        设定输出ToolStripMenuItem.Enabled = true;
                        系统参数ToolStripMenuItem.Enabled = true;
                        数据查询ToolStripMenuItem.Enabled = true;
                        修正参数ToolStripMenuItem.Enabled = true;
                        cSV表头ToolStripMenuItem.Enabled = true;
                        txtReceivedData1.Enabled = false;
                        panel3.Visible = false;
                        panel4.Visible = true;
                        txtCodeJudgeString.Enabled = true;
                        numericUpDown1.Enabled = true;
                        修改密码ToolStripMenuItem.Visible = true;
                        新增用户ToolStripMenuItem.Visible = true;
                    }
                    break;
                case "开发员":
                    {
                        编辑工具ToolStripMenuItem.Enabled = true;
                        检测判定ToolStripMenuItem.Enabled = true;
                        设定输出ToolStripMenuItem.Enabled = true;
                        系统参数ToolStripMenuItem.Enabled = true;
                        数据查询ToolStripMenuItem.Enabled = true;
                        修正参数ToolStripMenuItem.Enabled = true;
                        cSV表头ToolStripMenuItem.Enabled = true;
                        txtReceivedData1.Enabled = true;
                        panel3.Visible = true;
                        panel4.Visible = true;
                        txtCodeJudgeString.Enabled = true;
                        numericUpDown1.Enabled = true;
                        修改密码ToolStripMenuItem.Visible = true;
                        新增用户ToolStripMenuItem.Visible = true;
                    }
                    break;
                case "调试员":
                    {
                        编辑工具ToolStripMenuItem.Enabled = true;
                        检测判定ToolStripMenuItem.Enabled = true;
                        设定输出ToolStripMenuItem.Enabled = true;
                        系统参数ToolStripMenuItem.Enabled = true;
                        数据查询ToolStripMenuItem.Enabled = true;
                        修正参数ToolStripMenuItem.Enabled = false;
                        cSV表头ToolStripMenuItem.Enabled = true;
                        txtReceivedData1.Enabled = false;
                        panel3.Visible = false;
                        panel4.Visible = false;
                        txtCodeJudgeString.Enabled = true;
                        numericUpDown1.Enabled = true;
                        修改密码ToolStripMenuItem.Visible = false;
                        新增用户ToolStripMenuItem.Visible = false;
                    }
                    break;
                case "操作员":
                    {
                        编辑工具ToolStripMenuItem.Enabled = false;
                        检测判定ToolStripMenuItem.Enabled = false;
                        设定输出ToolStripMenuItem.Enabled = false;
                        系统参数ToolStripMenuItem.Enabled = true;
                        数据查询ToolStripMenuItem.Enabled = true;
                        修正参数ToolStripMenuItem.Enabled = false;
                        cSV表头ToolStripMenuItem.Enabled = true;
                        txtReceivedData1.Enabled = false;
                        panel3.Visible = false;
                        panel4.Visible = false;
                        txtCodeJudgeString.Enabled = false;
                        numericUpDown1.Enabled = false;
                        修改密码ToolStripMenuItem.Visible = false;
                        新增用户ToolStripMenuItem.Visible = false;
                    }
                    break;
                case "":
                    {
                        编辑工具ToolStripMenuItem.Enabled = false;
                        检测判定ToolStripMenuItem.Enabled = false;
                        设定输出ToolStripMenuItem.Enabled = false;
                        系统参数ToolStripMenuItem.Enabled = false;
                        数据查询ToolStripMenuItem.Enabled = false;
                        修正参数ToolStripMenuItem.Enabled = false;
                        cSV表头ToolStripMenuItem.Enabled = false;
                        txtReceivedData1.Enabled = false;
                        panel3.Visible = false;
                        panel4.Visible = false;
                        txtCodeJudgeString.Enabled = false;
                        numericUpDown1.Enabled = false;
                        修改密码ToolStripMenuItem.Visible = false;
                        新增用户ToolStripMenuItem.Visible = false;
                    }
                    break;
            }
        }

        private void 登录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            using (Frm_用户登录 loginForm = new Frm_用户登录())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    currentUserRole = loginForm.UserRole;
                    currentUsername = loginForm.Username;
                    LogBilingual(LogType.Success, $"{currentUsername}，{currentUserRole}" ,$"登录系统:用户,角色", false);
                    UpdateUIBasedOnRole();
                }
            }
            if (currentUserRole == "开发员")
            {
                lab_ReadCodeResult.Text = "开发测试中";
                return;
            }
            timer1.Start();
        }

        private void 管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            using (Frm_修改密码 form = new Frm_修改密码(currentUsername))
            {
                form.ShowDialog();
            }
            timer1.Start();
        }

        private void 登出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentUserRole = "";
            currentUsername = "";
            UpdateUIBasedOnRole();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            LogBilingual(LogType.Success, $"", $"长时间未操作，已自动退出登录", false);
            Logout();
        }

        private void 修正参数ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_检测判定 configForm = new Frm_检测判定();
            configForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
#if debug
            if (_MeasureEx != null)
            {
                int returnCode = _MeasureEx.StopImageReceiving();
                lbl_ReturnCode.Text = returnCode.ToString();
                if (returnCode == 0)
                {
                    LogBilingual(LogType.Error, $"{returnCode}", $"相机断开链接:", false);
                    CamConnect = false;
                }
                else
                {
                    LogBilingual(LogType.Error, $"{returnCode}", $"相机初始化错误:", false);
                }
            }
#endif
        }

        private void button2_Click(object sender, EventArgs e)
        {
#if debug
            if (_MeasureEx != null)
            {
                int returnCode = _MeasureEx.StartImageReceiving();
                lbl_ReturnCode.Text = returnCode.ToString();
                if (returnCode == 0)
                {
                    CamConnect = true;
                    LogBilingual(LogType.Error, $"{returnCode}", $"相机初始化成功:", false);
                    logger.Success("相机初始化成功:" + returnCode, false);
                }
                else
                {
                    CamConnect = false;
                    LogBilingual(LogType.Error,$"{returnCode}", $"相机初始化错误:", false);
                }
            }
            else
            {
                CamConnect = false;
                LogBilingual(LogType.Error, $"", $"相机初始化错误:", false);
            }
#endif
        }

        private void cSV表头参数ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            m条码响应 = false;
            if (Parameters.systemParam._Mes厂商 == "鸿海")
            {
                Frm_表头参数_鸿海 frm = new Frm_表头参数_鸿海();
                frm.ShowDialog();
            }
            else if (Parameters.systemParam._Mes厂商 == "宝德")
            {
                Frm_表头参数_宝德 frm = new Frm_表头参数_宝德();
                frm.ShowDialog();
            }
            else
            {
                Frm_表头参数 flg = new Frm_表头参数();
                flg.ShowDialog();
            }
            
                m条码响应 = true;
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (PLCCommunication._plcConnectResult)
            {
                short sReadCode = PLCCommunication._networkTcpDevice.ReadInt16("550").Content;
                if (sReadCode == 1 && Parameters.systemParam.mes启用)
                {
                    PLCCommunication._networkTcpDevice.Write("550", (short)0);
                    LogBilingual(LogType.Warning, $"", "配方下载EAP->EQP:", false);
                    string projectName = PLCCommunication._networkTcpDevice.ReadString("4270", 10, Encoding.UTF8).Content.Trim('\0').Replace("\0", "");

                    // 2. 安全拼接路径（关键：用Path.Combine而非手动拼\）
                    string fullFolderPath = Path.Combine(Parameters.systemParam._ProjectPath, projectName);

                    // 3. 判断文件夹是否存在
                    bool isFolderExists = Directory.Exists(fullFolderPath);

                    // 4. 输出结果
                    if (!isFolderExists)
                    {
                        PLCCommunication._networkTcpDevice.Write("552", (short)2); // 文件夹不存在
                        LogBilingual(LogType.Error, $"", "配方不存在:", false);
                        return;
                    }
                    if (Parameters.systemParam._ProjectFolder == fullFolderPath)
                    {
                        LogBilingual(LogType.Warning, $"{Parameters.systemParam._ProjectFolder}=={fullFolderPath}", "配方已加载:", false);
                        return;
                    }
                    timer2.Stop();
                    LogBilingual(LogType.Warning, $"{Parameters.systemParam._ProjectFolder}->{fullFolderPath}", "配方切换:", false);

                    Parameters.systemParam._ProjectFolder = fullFolderPath;
                    lab_工程路径.Text = string.Format("项目路径：{0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);
                    
                    ReRun_Loading(); // 重新加载测量对象
                    timer2.ReStart();
                }
            }
        }

        private void 简体中文ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            登陆管理ToolStripMenuItem.Text = "";
            登录ToolStripMenuItem.Text = "";
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tiếngViệtToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ภาษาไทยToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 繁體中文ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void 新增用户ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_用户管理 frm = new Frm_用户管理();
            frm.ShowDialog();
        }

        private void 简体中文ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Parameters.systemParam._Language = "简体中文";
            MesApiToolStripMenuItem.Text = Parameters.systemParam._Language;
            ToolStripMenuItemToolStripMenuItem();
        }

        private void englishToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Parameters.systemParam._Language = "英语";
            MesApiToolStripMenuItem.Text = Parameters.systemParam._Language;
            ToolStripMenuItemToolStripMenuItem();
        }

        private void ToolStripMenuItemToolStripMenuItem()
        {
            if (Parameters.systemParam._Language == "简体中文")
            {
                编辑工具ToolStripMenuItem.Text = "编辑工具";
                检测判定ToolStripMenuItem.Text = "检测判定";
                设定输出ToolStripMenuItem.Text = "设定输出对象";
                系统参数ToolStripMenuItem.Text = "系统参数";
                数据查询ToolStripMenuItem.Text = "数据查询";
                修正参数ToolStripMenuItem.Text = "规格参数";
                cSV表头ToolStripMenuItem.Text = "CSV表头";
                lab_判定字符.Text = "判定字符";

            }
            else if (Parameters.systemParam._Language == "英语")
            {
                编辑工具ToolStripMenuItem.Text = "Edit Tool";
                检测判定ToolStripMenuItem.Text = "Detect Judge";
                设定输出ToolStripMenuItem.Text = "Set Output Object";
                系统参数ToolStripMenuItem.Text = "System Parameter";
                数据查询ToolStripMenuItem.Text = "Data Query";
                修正参数ToolStripMenuItem.Text = "Specification Parameter";
                cSV表头ToolStripMenuItem.Text = "CSV Header";
                lab_判定字符.Text = "Judgment Characters";
            }
        }

        private void MesApiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_MesApi frm = new Frm_MesApi();
            frm.ShowDialog();
        }

        private void 中文ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Parameters.systemParam._Language = "简体中文";

            UpdateUILanguage();
        }

        private void 英文ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Parameters.systemParam._Language = "英语";
            UpdateUILanguage();
        }

        private void 泰文ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Parameters.systemParam._Language = "泰语";
            UpdateUILanguage();
        }

        private void 越语ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Parameters.systemParam._Language = "越语";
            UpdateUILanguage();
        }
        private void UpdateUILanguage()
        {
            XMLHelper.serialize<Parameters.SystemParam>(Parameters.systemParam, "Parameters/SystemParam.xml");
            switch (Parameters.systemParam._Language)
            {
                case "简体中文":
                    {
                        语言选择ToolStripMenuItem.Text = "语言 简体中文";
                        登陆管理ToolStripMenuItem.Text = "登陆选项";
                        登录ToolStripMenuItem.Text = "用户登录";
                        登出ToolStripMenuItem.Text = "用户登出";
                        修改密码ToolStripMenuItem.Text = "修改密码";
                        新增用户ToolStripMenuItem.Text = "用户管理";
                        编辑工具ToolStripMenuItem.Text = "编辑工具";
                        检测判定ToolStripMenuItem.Text = "检测判定";
                        设定输出ToolStripMenuItem.Text = "设定输出";
                        系统参数ToolStripMenuItem.Text = "系统参数";
                        数据查询ToolStripMenuItem.Text = "数据查询";
                        修正参数ToolStripMenuItem.Text = "规格参数";
                        cSV表头ToolStripMenuItem.Text = "CSV表头";

                        lab_判定字符.Text = "判定字符";
                        lab_Sn长度.Text = "SN长度";
                        lab_用户Name.Text = "用户";
                        lab_扫码枪Name.Text = "扫码枪";
                        lab_读码器Name.Text = "读码器";

                        lab返回值.Text = "返回值";
                        lab执行时间.Text = "执行时间";
                        btn_手动连接.Text = "手动连接";
                        btn_连接相机.Text = "断开连接";
                        lab_工程路径.Text = string.Format("项目路径：{0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);

                    }
                    break;
                case "繁体中文":
                    {
                        语言选择ToolStripMenuItem.Text = "语言 繁体中文";
                        登陆管理ToolStripMenuItem.Text = "登陸選項";
                        登录ToolStripMenuItem.Text = "使用者登入";
                        登出ToolStripMenuItem.Text = "使用者登出";
                        修改密码ToolStripMenuItem.Text = "修改密碼";
                        新增用户ToolStripMenuItem.Text = "使用者管理";
                        编辑工具ToolStripMenuItem.Text = "編輯工具";
                        检测判定ToolStripMenuItem.Text = "檢測判定";
                        设定输出ToolStripMenuItem.Text = "設定輸出";
                        系统参数ToolStripMenuItem.Text = "系統參數";
                        数据查询ToolStripMenuItem.Text = "數據查詢";
                        修正参数ToolStripMenuItem.Text = "規格參數";
                        cSV表头ToolStripMenuItem.Text = "CSV表頭";

                        lab_判定字符.Text = "判定字元";
                        lab_Sn长度.Text = "SN長度";
                        lab_用户Name.Text = "使用者";
                        lab_扫码枪Name.Text = "掃碼槍";
                        lab_读码器Name.Text = "讀碼器";

                        lab返回值.Text = "返回值";
                        lab执行时间.Text = "執行時間";
                        btn_手动连接.Text = "手動連接";
                        btn_连接相机.Text = "中斷連接";
                        lab_工程路径.Text = string.Format("專案路徑：{0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);
                    }
                    break;
                case "英语":
                    {
                        // 修正：语言项移除冗余的"语言 "前缀，贴合英文UI习惯
                        语言选择ToolStripMenuItem.Text = "语言 English";
                        登陆管理ToolStripMenuItem.Text = "Login Options";
                        登录ToolStripMenuItem.Text = "User Login";
                        登出ToolStripMenuItem.Text = "User Logout";
                        修改密码ToolStripMenuItem.Text = "Change Password";
                        新增用户ToolStripMenuItem.Text = "User Management";
                        编辑工具ToolStripMenuItem.Text = "Editing Tools";
                        // 修正：检测判定对应"Detection Judgment"（判定）而非"Settings"（设置）
                        检测判定ToolStripMenuItem.Text = "Detection Judgment";
                        // 修正：设定输出对应"Output Settings"（输出设定），移除冗余的"设定"直译
                        设定输出ToolStripMenuItem.Text = "Output Settings";
                        系统参数ToolStripMenuItem.Text = "System Parameters";
                        数据查询ToolStripMenuItem.Text = "Data Query";
                        修正参数ToolStripMenuItem.Text = "Specification Parameters";
                        cSV表头ToolStripMenuItem.Text = "CSV Header";
                        MesApiToolStripMenuItem.Text = "API";

                        lab_判定字符.Text = "Judgment Character";
                        lab_Sn长度.Text = "SN Length";
                        lab_用户Name.Text = "User";
                        lab_扫码枪Name.Text = "Barcode Scanner";
                        lab_读码器Name.Text = "Code Reader";

                        lab返回值.Text = "Return Value";
                        // 修正：执行时间对应"Execution Time"，"Detection Time"是检测时间（非执行时间）
                        lab执行时间.Text = "Execution Time";
                        btn_手动连接.Text = "Manual Connection";
                        // 修正：断开连接对应"Disconnect"（动作）而非"Camera Disconnected"（状态）
                        btn_连接相机.Text = "Disconnect";
                        lab_工程路径.Text = string.Format("Project Path: {0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);

                    }
                    break;
                case "泰语":
                    {
                        // 修正：语言项移除冗余的"语言 "前缀，仅保留泰语表述
                        语言选择ToolStripMenuItem.Text = "语言 ภาษาไทย";
                        登陆管理ToolStripMenuItem.Text = "ตัวเลือกเข้าสู่ระบบ";
                        登录ToolStripMenuItem.Text = "ผู้ใช้เข้าสู่ระบบ";
                        登出ToolStripMenuItem.Text = "ผู้ใช้ออกจากระบบ";
                        修改密码ToolStripMenuItem.Text = "เปลี่ยนรหัสผ่าน";
                        新增用户ToolStripMenuItem.Text = "การจัดการผู้ใช้ระบบ";
                        编辑工具ToolStripMenuItem.Text = "เครื่องมือแก้ไข";
                        // 修正：检测判定对应"การตัดสินใจการตรวจจับ"（判定）而非仅"ตั้งค่าการตรวจจับ"（设置）
                        检测判定ToolStripMenuItem.Text = "การตัดสินใจการตรวจจับ";
                        设定输出ToolStripMenuItem.Text = "ตั้งค่าการส่งออก";
                        系统参数ToolStripMenuItem.Text = "พารามิเตอร์ระบบ";
                        数据查询ToolStripMenuItem.Text = "การสอบถามข้อมูล";
                        // 修正：规格参数用行业标准译法"พารามิเตอร์ข้อกำหนด"，移除不规范的"สเปคifikasi"
                        修正参数ToolStripMenuItem.Text = "พารามิเตอร์ข้อกำหนด";
                        cSV表头ToolStripMenuItem.Text = "หัวตาราง CSV";
                        MesApiToolStripMenuItem.Text = "API";

                        lab_判定字符.Text = "ตัวอักษรตัดสินใจ";
                        lab_Sn长度.Text = "ความยาวรหัสSN";
                        lab_用户Name.Text = "ผู้ใช้ระบบ";
                        lab_扫码枪Name.Text = "ปืนสแกนบาร์โค้ด";
                        // 修正：读码器译法错误，应为"เครื่องอ่านรหัส"而非"รหัสQR"（QR码）
                        lab_读码器Name.Text = "เครื่องอ่านรหัส";

                        lab返回值.Text = "ค่าที่คืนกลับ";
                        // 修正：执行时间对应"เวลาการดำเนินการ"，"เวลาการตรวจจับ"是检测时间
                        lab执行时间.Text = "เวลาการดำเนินการ";
                        // 修正：手动连接译法错误，"มืออาชีพ"是专业人士，应为"มือ tangan"（手动）
                        btn_手动连接.Text = "เชื่อมต่อแบบมือ";
                        // 修正：断开连接对应"ตัดการเชื่อมต่อ"（动作）而非"กล้องถูกตัดการเชื่อมต่อ"（状态）
                        btn_连接相机.Text = "ตัดการเชื่อมต่อ";
                        lab_工程路径.Text = string.Format("เส้นทางโครงการ：{0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);
                    }
                    break;
                case "越语":
                    {
                        // 修正：语言项移除冗余的"语言 "前缀，仅保留越南语表述
                        语言选择ToolStripMenuItem.Text = "语言 Tiếng Việt";
                        登陆管理ToolStripMenuItem.Text = "Tùy chọn đăng nhập";
                        登录ToolStripMenuItem.Text = "Đăng nhập người dùng";
                        登出ToolStripMenuItem.Text = "Đăng xuất người dùng";
                        修改密码ToolStripMenuItem.Text = "Thay đổi mật khẩu";
                        新增用户ToolStripMenuItem.Text = "Quản lý người dùng";
                        编辑工具ToolStripMenuItem.Text = "Công cụ chỉnh sửa";
                        // 修正：检测判定对应"Phán định phát hiện"（判定）而非"Cài đặt phát hiện"（设置）
                        检测判定ToolStripMenuItem.Text = "Phán định phát hiện";
                        设定输出ToolStripMenuItem.Text = "Cài đặt xuất dữ liệu";
                        系统参数ToolStripMenuItem.Text = "Tham số hệ thống";
                        数据查询ToolStripMenuItem.Text = "Tra cứu dữ liệu";
                        修正参数ToolStripMenuItem.Text = "Tham số kỹ thuật";
                        cSV表头ToolStripMenuItem.Text = "Tiêu đề bảng CSV";
                        MesApiToolStripMenuItem.Text = "API";

                        lab_判定字符.Text = "Ký tự phán định";
                        lab_Sn长度.Text = "Độ dài mã SN";
                        lab_用户Name.Text = "Người dùng";
                        // 修正：移除多余空格，规范译法
                        lab_扫码枪Name.Text = "Côn trỏ quét mã";
                        lab_读码器Name.Text = "Máy đọc mã";

                        // 修正：返回值用完整版"Giá trị trả về"，避免简写导致理解歧义
                        lab返回值.Text = "Giá trị trả về";
                        // 修正：执行时间对应"Thời gian thực thi"，"Thời gian ktra"是检测时间
                        lab执行时间.Text = "Thời gian thực thi";
                        // 修正：手动连接用完整版"Kết nối thủ công"，避免简写不规范
                        btn_手动连接.Text = "Kết nối thủ công";
                        // 修正：断开连接对应"Ngắt kết nối"（动作）而非"Máy ảnh ngắt kết"（状态简写）
                        btn_连接相机.Text = "Ngắt kết nối";
                        lab_工程路径.Text = string.Format("Đường dẫn dự án：{0}\\{1}", Parameters.systemParam._ProjectFolder, Parameters.systemParam._ProjectName);
                    }

                    break;
            }
        }

        private void 繁体中文ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Parameters.systemParam._Language = "繁体中文";
            UpdateUILanguage();
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel2.Text = RegisterHelper.ShowRemainingAuthTips(deviceName);
        }
    }
}