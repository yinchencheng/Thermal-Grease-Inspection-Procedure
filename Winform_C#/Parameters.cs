using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Parameters
{
    /// <summary>
    /// 日志等级
    /// </summary>
    public enum LogLevelEnum
    {
        Debug = 0,
        Info = 1,
        Warn = 2,
        Error = 3,
        Fatal = 4
    }

    public enum MeanImageEnum
    {
        无滤波处理 = 0,
        直方图均值化 = 1,
        增强对比度 = 2,
        均值滤波 = 3,
        中值滤波 = 4,
        高斯滤波 = 5,
        图片增强 = 6
    }
    public enum ModelEnum
    {
        基于形状模板匹配 = 0,
        基于灰度的模板匹配 = 1,
        基于轮廓模板匹配 = 2,
        基于变化模型匹配 = 3,
        基于线性变形匹配 = 4,
        基于比例缩放变形匹配 = 5,
        基于局部变形匹配 = 6,
        基于描述匹配 = 7,
        基于形状各向异性匹配 = 8,
        基于组件的模板匹配 = 9,
        基于互相关性模板匹配 = 10
    }

    public struct ColorList
    {
        public string HalconColor;
        public string ChinaColour;
        public Color DrawsColour;
    }
    public class ColorParam
    {
        public static ColorList[] ColorValue = new ColorList[10];
        public ColorParam()
        {
            //绿红蓝黄粉橙青灰黑白
            ColorValue[0].ChinaColour = "绿色";
            ColorValue[0].HalconColor = "green";
            ColorValue[0].DrawsColour = Color.Green;

            ColorValue[1].ChinaColour = "红色";
            ColorValue[1].HalconColor = "red";
            ColorValue[1].DrawsColour = Color.Red;

            ColorValue[2].ChinaColour = "蓝色";
            ColorValue[2].HalconColor = "blue";
            ColorValue[2].DrawsColour = Color.Blue;

            ColorValue[3].ChinaColour = "黄色";
            ColorValue[3].HalconColor = "yellow";
            ColorValue[3].DrawsColour = Color.Yellow;

            ColorValue[4].ChinaColour = "粉色";
            ColorValue[4].HalconColor = "pink";
            ColorValue[4].DrawsColour = Color.Pink;

            ColorValue[5].ChinaColour = "橙色";
            ColorValue[5].HalconColor = "orange";
            ColorValue[5].DrawsColour = Color.Orange;

            ColorValue[6].ChinaColour = "青色";
            ColorValue[6].HalconColor = "cyan";
            ColorValue[6].DrawsColour = Color.Cyan;

            ColorValue[7].ChinaColour = "灰色";
            ColorValue[7].HalconColor = "gray";
            ColorValue[7].DrawsColour = Color.Gray;

            ColorValue[8].ChinaColour = "黑色";
            ColorValue[8].HalconColor = "black";
            ColorValue[8].DrawsColour = Color.Black;

            ColorValue[9].ChinaColour = "白色";
            ColorValue[9].HalconColor = "white";
            ColorValue[9].DrawsColour = Color.White;

        }
    }
    public static ColorParam colorParam = new ColorParam();

    public class Communication
    {
        /// <summary>
        /// 当前保存日志等级
        /// </summary>
        public LogLevelEnum LogLevel;

        /// <summary>
        /// 日志存放路径
        /// </summary>
        public string LogFilePath;

        /// <summary>
        /// 日志存放天数
        /// </summary>
        public int LogFileExistDay;

        /// <summary>
        /// plc启用标志
        /// </summary>
        public bool PlcEnable;

        /// <summary>
        /// plc型号
        /// </summary>
        public string PlcType;

        /// <summary>
        /// plc ip地址
        /// </summary>
        public string PlcIpAddress;

        /// <summary>
        /// plc ip端口号
        /// </summary>
        public int PlcIpPort;

        /// <summary>
        /// plc 站号/型号
        /// </summary>
        public string PlcDevice;

        /// <summary>
        /// Tcp客户端启用标志
        /// </summary>
        public bool TcpClientEnable;

        /// <summary>
        /// tcp ip地址
        /// </summary>
        public string TcpClientIpAddress;

        /// <summary>
        /// tcp ip端口号
        /// </summary>
        public int TcpClientIpPort;

        /// <summary>
        /// Tcp服务端启用标志
        /// </summary>
        public bool useLJSEnable;

        /// <summary>
        /// tcp服务器 ip地址
        /// </summary>
        public string TcpServerIpAddress;

        /// <summary>
        /// tcp服务器 ip端口号
        /// </summary>
        public int TcpServerIpPort;
        /// <summary>
        /// path
        /// </summary>
        public string ImagePath;

        /// <summary>
        /// path
        /// </summary>
        public string CSVSavePath;
        /// <summary>
        /// path
        /// </summary>
        public string productName;

        public int DeviceCamNum;

        public string m串口号1;
        public int m波特率1;

        public string m串口号2;
        public int m波特率2;

        public string mesurl;
        public string snCheckApi;
        public string updatesfcApi;
        public string dataLoadApi;
        public string setDownApi;

        public Communication()
        {
            LogFileExistDay = 1;
            //PLC启用标志
            PlcEnable = false;
            //--PLC参数设置--
            //--欧姆龙Omron.OmronFinsNet--
            //--西门子Siemens.SiemensS7Net--
            //--三菱Melsec.MelsecMcNet--
            //--汇川Inovance.InovanceSerialOverTcp--
            //--ModbusTcp

            //PLC 类型
            PlcType = "MOdbusTcpNet";
            //PLC 地址
            PlcIpAddress = "127.0.0.1";
            //PLC站号/型号
            PlcDevice = "0x01";
            //PLC 端口号
            PlcIpPort = 502;

            //--TCP客户端参数设置--
            //Tcp客户端启用标志
            TcpClientEnable = false;
            //TCP 客户端 地址
            TcpClientIpAddress = "192.168.0.1:24691:24692";
            //TCP 客户端 端口号
            TcpClientIpPort = 9600;

            //--TCP服务器参数设置--
            useLJSEnable = false;
            //TCP服务器 地址
            TcpServerIpAddress = "127.0.0.1";
            //TCP服务器 端口号
            TcpServerIpPort = 9600;
            m串口号1 = "COM3";
            m波特率1 = 115200;

            m串口号2 = "COM4";
            m波特率2 = 115200;
            ImagePath = @"D:\检测数据";
            CSVSavePath = @"D:\检测图片";
            productName = "初始化";
            DeviceCamNum = 1;

            mesurl = "http://127.0.0.1:4523/m1/7288019-7015954-default";
            snCheckApi = "/apis/sfc/equipment/checkroute";
            updatesfcApi = "/apis/sfc/equipment/updatesfc";
            dataLoadApi = "/apis/sfc/equipment/upload";
            setDownApi = "/apis/sfc/equipment/getsetting";
        }
    }

    public static Communication communication = new Communication();
    /// <summary>
    /// 类示例
    /// </summary>
    [Serializable]//加上这个属性后此类创建的对象才能被序列化
    public class DeviceName
    {
        // 原有字段
        public string DeviceNum { get; set; } // 机器码
        public string DeviceID { get; set; } // 注册码
        public string PasswordAdmin { get; set; } // 管理员验证码
        public string PasswordUser { get; set; } // 普通用户验证码
        public string PasswordCode { get; set; } // MD5加密密钥
        public DateTime Authorization { get; set; } // 原授权时间（保留，兼容旧逻辑）

        // 新增：精准时长+防篡改核心字段
        public DateTime AuthStartTime { get; set; } // 授权开始时间（必选）
        public DateTime AuthEndTime { get; set; } // 授权结束时间（核心，精准指定到期时间）
        public string FileCheckSum { get; set; } // 文件校验和（防篡改关键，带密钥的哈希值）
        public int AuthType { get; set; } // 授权类型（对应下拉框索引，便于反解时长）
    }

    // 静态实例，全局使用
    public static DeviceName deviceName = new DeviceName();

    public struct positionAdd
    {
        public string TriggerAdd;
        public string ResultAdd;
        public string PositionXAdd;
        public string PositionYAdd;
        public string PositionRAdd;
        public string PositionZAdd;
    }

    public class PLCParams
    {
        public string StartStopAdd;
        public string HeartBeatAdd;
        public string ResultWriteAdd;
        public string HeightsWriteAdd;
        public string FlatnessWriteAdd;
        public string Ng代码WriteAdd;
        public string Ng细节WriteAdd;

        public PLCParams()
        {
            StartStopAdd = "100";
            HeartBeatAdd = "102";
            ResultWriteAdd = "104";
            HeightsWriteAdd = "1000";
            FlatnessWriteAdd = "2000";
            Ng代码WriteAdd = "3400";
            Ng细节WriteAdd = "3410";

        }
    }
    public static PLCParams plcParams = new PLCParams();
    public class ProductCounts
    {
        public int[] productCounts = new int[12];
        public ProductCounts()
        {

            for (int i = 0; i < 12; i++)
            {
                productCounts[i] = 0;
            }
        }
    }
    public static ProductCounts productCounts = new ProductCounts();




    public class SystemParam
    {
        public double PixelResolution;
        public bool SaveGrayImage;
        public bool SaveHeightImage;
        public bool SaveCSVImage;
        public bool UseLJS;
        public bool ReCompile;
        public string _ProjectName;
        public string _m配方名;
        public string _ProjectPath;
        public string _ProjectFolder;
        public int _CodeLength;
        public string _CodeJudgeString;
        public bool mes启用;
        public bool mesOnline;
        public bool mesEAP同步;
        public string _Language;
        public string _Mes厂商;
        public int PLC类型;

        public string CCD管控参数Path;
        public string InterlocPath;
        public string Series_CRCPath;
        public string Series_Mes;
        public string m主机名称 = "Line1-01";
        public string m线别 = "Line1";
        public string m测试人员 = "C02007050F-01";
        public string m成代 = "PO20251110";
        public string m制单 = "WO123456";
        public string m工单 = "BC202511100001";
        public SystemParam()
        {
            SaveGrayImage = false;
            SaveHeightImage = false;
            ReCompile = false;
            UseLJS = true;
            PixelResolution = 1;
            _CodeLength = 10;
            mes启用 = true;
            mesOnline = true;
            mesEAP同步 = false;
            PLC类型 = 2;
            _CodeJudgeString = "123456";
            _ProjectName = "_曼赫导热膏厚度检测";
            _ProjectFolder = "D:\\曼赫导热膏检测工程文件\\检测配置一次拍照";
            _ProjectPath = "D:\\曼赫导热膏检测工程文件";
            _Language = "简体中文";
            _Mes厂商 = "";

            CCD管控参数Path = @"C:\\Aavid_Test\\Parameters\\CCD";
            InterlocPath = @"C:\Aavid_Test\Test_Programs\Interlock.txt";
            Series_CRCPath = @"C:\Aavid_Test\Test_Programs\Series_CRC.txt";
            Series_Mes = "D:\\Result";

            m主机名称 = "检测设备-01";
            m线别 = "生产线-A";
            m测试人员 = "C02007050F-01";
            m成代 = "PO20251110";
            m制单 = "WO123456";
            m工单 = "BC202511100001";
        }
    }
    public static SystemParam systemParam = new SystemParam();

    public class DetectParams
    {
        public double[] m位置补偿 = new double[100];
        public double[] m高度补偿 = new double[200];
        public double[] m平面度补偿 = new double[100];
        public double[] m位置度上限 = new double[10];
        public double[] m位置度下限 = new double[10];
        public double[] m高度上限 = new double[20];
        public double[] m高度下限 = new double[20];

        public double[] m检测规格上限 = new double[20];
        public double[] m检测规格下限 = new double[20];

        public bool m读码器启用;
        public int m拍照次数;
        public double[] m拍照点位X = new double[100];
        public double[] m拍照点位Y = new double[100];
        public double[] m拍照点位Z = new double[100];
        public double m平面度Max;
        public double m平面度Min;
        public double m高度Max;
        public double[] m平面度上限 = new double[20];
        public double[] m平面度下限 = new double[20];
        public double m高度Min;
        public double m高度一致性补偿 = 0;
        public double m平面度一致性补偿 = 0;
        public int ms生产计数;
        public int mOK计数;
        public int mNG计数;
        public int m高度测量数;
        public int m高度工具数;
        public int m平面度测量数;
        public int m配方索引;

        public string m开工ID = "W20251110001";
        public string m主机名称 = "Line1-01";
        public string m线别 = "Line1";
        public string m测试人员 = "C02007050F-01";
        public string m成代 = "PO20251110";
        public string m制单 = "WO123456";
        public string m工单 = "BC202511100001";
        public string mNG代码 = "HO9";
        public string mNG细节 = "平面度不良";
        public string mSfcSoftVer = "V2.1.0";

        public string testUser = "W20251110001";
        public string woNo = "Line1-01";
        public string productNumber = "Line1";
        public string machineNo = "C02007050F-01";
        public string groupName = "PO20251110";
        public string sn = "HO9";
        public string JigNo = "001";

        public bool _CodeJudgeEnabled;
        public int _CodeLength;
        public string _CodeJudgeString;
        public int _CodeJudgeLength;
        public int _CodeJudgeOffset;

        public string _Code样品;

        public bool m位置度数据保存;
        public bool m高度数据保存;
        public bool m平面度数据保存;
        public bool m方形导热膏;

        public DetectParams()
        {
            ms生产计数 = 0;
            mOK计数 = 0;
            mNG计数 = 0;
            m高度测量数 = 9;
            m平面度测量数 = 4;
            m高度一致性补偿 = 0;
            m平面度一致性补偿 = 0;
            m平面度Max = 0.02;
            m平面度Min = 0;
            m高度Max = 2;
            m高度Min = 0.05;
            m方形导热膏 = true;
            m拍照次数 = 1;
            m读码器启用 = true;

            m开工ID = "W20251110001";
            m主机名称 = "检测设备-01";
            m线别 = "生产线-A";
            m测试人员 = "C02007050F-01";
            m成代 = "PO20251110";
            m制单 = "WO123456";
            m工单 = "BC202511100001";
            mNG代码 = "HO9";
            mNG细节 = "平面度不良";
            mSfcSoftVer = "V2.1.0";
            _CodeLength = 10;
            _CodeJudgeString = "123456";
            m位置度数据保存 = true;
            m高度数据保存 = true;
            m平面度数据保存 = true;

            for (int i = 0; i < 8; i++)
            {
                m位置补偿[i] = 0;
            }
            for (int i = 0; i < 25; i++)
            {
                m高度补偿[i] = 0;
                m平面度补偿[i] = 0;
            }
        }
    }
    public static DetectParams detectParams = new DetectParams();
}