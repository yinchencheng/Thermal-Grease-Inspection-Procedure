using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

public class CsvDataHelper宝德 : IDisposable
{
    #region 常量定义（替换魔法数字、统一格式化，提升可维护性）
    /// <summary>
    /// 位置度检测点数（ΔX/ΔY各4个，替换魔法数字4）
    /// </summary>
    private const int POSITION_DETECTION_COUNT = 4;
    /// <summary>
    /// CSV数字格式化字符串（统一保留4位小数）
    /// </summary>
    private const string CSV_NUMBER_FORMAT = "F3";
    #endregion

    #region 私有字段
    private string _baseDirectory;
    private string _baseMesDirectory;
    private readonly object _lockObject = new object();
    private bool _disposed = false;
    /// <summary>
    /// 序号缓存：键=文件路径，值=最新序号
    /// </summary>
    private Dictionary<string, int> _sequenceNumbers = new Dictionary<string, int>();

    /// <summary>
    /// 多语言标识后缀（区分双语言文件）
    /// </summary>
    private readonly Dictionary<string, string> _langFileSuffix = new Dictionary<string, string>()
    {
        { "英语", "_EN" },
        { "繁体中文", "_TC" },
        { "泰语", "_TH" },
        { "越语", "_VN" }
    };
    #endregion

    #region 构造函数（修复目录判断空引用BUG）
    public CsvDataHelper宝德(string baseDirectory = null)
    {
        // 先赋值基础目录，再进行存在性判断（修复空引用核心点）
        _baseDirectory = Parameters.communication.CSVSavePath; ;
        _baseMesDirectory = Parameters.systemParam.Series_Mes;
        if (!Directory.Exists(_baseDirectory))
        {
            Directory.CreateDirectory(_baseDirectory);
            Directory.CreateDirectory(_baseMesDirectory);
            LogPathInfo(GetLangText("DirCreateSuccess"), _baseDirectory);
            LogPathInfo(GetLangText("DirCreateSuccess"), _baseMesDirectory);
        }
        else
        {
            LogPathInfo(GetLangText("DirUseExist"), _baseDirectory);
            LogPathInfo(GetLangText("DirUseExist"), _baseMesDirectory);
        }
    }
    #endregion

    #region 测量数据模型（修复拼写错误、替换魔法数字）
    public class MeasurementData
    {
        public string Serial { get; set; }
        public string Assy_PN { get; set; }
        public string Date_Time { get; set; }
        public string Station { get; set; }
        public string FailCode { get; set; }
        public string Duration { get; set; }
        public string Operator { get; set; }
        public string Remark { get; set; }
        public string Work_Order { get; set; }
        public string TestHeightsResult { get; set; }
        public string TestFlatnessResult { get; set; }
        public string TestConcentricityResult { get; set; }
        public string TestPositionResult { get; set; } // 修复拼写错误：TestPoszationResult → TestPositionResult
        public double Concentricity { get; set; }
        public double ConcentricityLimit { get; set; }
        public double HeightsAverage { get; set; }
        public double HeightsMax { get; set; }
        public double HeightsMin { get; set; }

        public List<double> HeightsAverages { get; set; }
        public List<double> Heights { get; set; }
        public List<double> HeightsUpperLimits { get; set; }
        public List<double> HeightsLowerLimits { get; set; }

        public double FlatnessAverage { get; set; }
        public double FlatnessMax { get; set; }
        public double FlatnessMin { get; set; }

        public List<double> Flatness { get; set; }
        public List<double> FlatnessUpperLimits { get; set; }
        public List<double> FlatnessLowerLimits { get; set; }

        public List<double> DeltaX { get; set; }
        public List<double> DeltaY { get; set; }
        public List<double> XUpperLimits { get; set; }
        public List<double> XLowerLimits { get; set; }
        public List<double> YUpperLimits { get; set; }
        public List<double> YLowerLimits { get; set; }

        public MeasurementData()
        {
            HeightsAverages = new List<double>(new double[Parameters.detectParams.m高度工具数]);
            Heights = new List<double>(new double[Parameters.detectParams.m高度测量数]);
            HeightsUpperLimits = new List<double>(new double[Parameters.detectParams.m高度工具数]);
            HeightsLowerLimits = new List<double>(new double[Parameters.detectParams.m高度工具数]);
            Flatness = new List<double>(new double[Parameters.detectParams.m平面度测量数]);
            FlatnessUpperLimits = new List<double>(new double[Parameters.detectParams.m平面度测量数]);
            FlatnessLowerLimits = new List<double>(new double[Parameters.detectParams.m平面度测量数]);

            // 替换魔法数字4为常量，提升可维护性
            DeltaX = new List<double>(new double[POSITION_DETECTION_COUNT]);
            DeltaY = new List<double>(new double[POSITION_DETECTION_COUNT]);
            XUpperLimits = new List<double>(new double[POSITION_DETECTION_COUNT]);
            XLowerLimits = new List<double>(new double[POSITION_DETECTION_COUNT]);
            YUpperLimits = new List<double>(new double[POSITION_DETECTION_COUNT]);
            YLowerLimits = new List<double>(new double[POSITION_DETECTION_COUNT]);
        }
    }
    #endregion

    #region 核心：多语言文本获取（重构增加语言参数，解决线程安全问题，兼容C#7.3）
    /// <summary>
    /// 获取多语言文本
    /// </summary>
    /// <param name="textKey">文本键</param>
    /// <param name="language">指定语言（为空则使用全局语言）</param>
    /// <returns>对应语言文本</returns>
    private string GetLangText(string textKey, string language = null)
    {
        string targetLang = language ?? Parameters.systemParam._Language;
        string result = textKey;
        switch (targetLang)
        {
            case "英语":
                switch (textKey)
                {
                    // 路径/操作提示
                    case "DirCreateSuccess": result = "Directory created successfully: {0}"; break;
                    case "DirUseExist": result = "Using existing directory: {0}"; break;
                    case "SaveCsvSuccess": result = "CSV data saved successfully: {0}"; break;
                    case "ReadFileFail": result = "Failed to read file: {0}, Error: {1}"; break;
                    case "GetSeqFail": result = "Failed to get sequence number: {0}"; break;
                    // 基础CSV表头（补充完整）
                    case "Seq": result = "Test Sequence"; break;
                    case "Serial": result = "Serial"; break;
                    case "Assy_PN": result = "Assy_PN"; break;
                    case "Date_Time": result = "Date_Time"; break;
                    case "Station": result = "Station"; break;
                    case "FailCode": result = "FailCode"; break;
                    case "Duration": result = "Duration"; break;
                    case "Operator": result = "Operator"; break;
                    case "Work_Order": result = "Work_Order"; break;
                    case "Remark": result = "Remark"; break;
                    // 检测相关CSV表头
                    case "FlatnessResult": result = "Flatness Result"; break;
                    case "HeightResult": result = "Height Result"; break;
                    case "ConcentricityResult": result = "Concentricity Result"; break;
                    case "PositionResult": result = "Position Result"; break;
                    case "FlatnessAvg": result = "Flatness Avg"; break;
                    case "FlatnessMax": result = "Flatness Max"; break;
                    case "FlatnessMin": result = "Flatness Min"; break;
                    case "HeightTotalAvg": result = "Height Total Avg"; break;
                    case "HeightMax": result = "Height Max"; break;
                    case "HeightMin": result = "Height Min"; break;
                    case "Concentricity": result = "Concentricity"; break;
                    case "ConcentricityLimit": result = "Concentricity Limit"; break;
                    case "HeightAvg": result = "Height Avg {0}"; break;
                    case "Flatness": result = "Flatness {0}"; break;
                    case "Height": result = "Height {0}"; break;
                    case "DeltaX": result = "DeltaX {0}"; break;
                    case "DeltaY": result = "DeltaY {0}"; break;
                    case "FlatnessUpper": result = "Flatness Upper {0}"; break;
                    case "FlatnessLower": result = "Flatness Lower {0}"; break;
                    case "HeightUpper": result = "Height Upper {0}"; break;
                    case "HeightLower": result = "Height Lower {0}"; break;
                    case "XUpper": result = "X {0} Upper"; break;
                    case "XLower": result = "X {0} Lower"; break;
                    case "YUpper": result = "Y {0} Upper"; break;
                    case "YLower": result = "Y {0} Lower"; break;
                }
                break;
            case "繁体中文":
                switch (textKey)
                {
                    // 路径/操作提示
                    case "DirCreateSuccess": result = "目錄創建成功：{0}"; break;
                    case "DirUseExist": result = "使用已存在目錄：{0}"; break;
                    case "SaveCsvSuccess": result = "CSV數據保存成功：{0}"; break;
                    case "ReadFileFail": result = "讀取文件失敗：{0}，錯誤：{1}"; break;
                    case "GetSeqFail": result = "獲取序號失敗：{0}"; break;
                    // 基础CSV表头（补充完整）
                    case "Seq": result = "測試順序"; break;
                    case "Serial": result = "產品序號"; break;
                    case "Assy_PN": result = "組件料號"; break;
                    case "Date_Time": result = "測試結果時間戳"; break;
                    case "Station": result = "測試站電腦名稱"; break;
                    case "FailCode": result = "故障代碼"; break;
                    case "Duration": result = "檢測時長/s"; break;
                    case "Operator": result = "操作員"; break;
                    case "Work_Order": result = "工單號"; break;
                    case "Remark": result = "備註"; break;
                    // 检测相关CSV表头
                    case "FlatnessResult": result = "平面度結果"; break;
                    case "HeightResult": result = "高度結果"; break;
                    case "ConcentricityResult": result = "同心度結果"; break;
                    case "PositionResult": result = "位置度結果"; break;
                    case "FlatnessAvg": result = "平面度均值"; break;
                    case "FlatnessMax": result = "平面度最大值"; break;
                    case "FlatnessMin": result = "平面度最小值"; break;
                    case "HeightTotalAvg": result = "高度總均值"; break;
                    case "HeightMax": result = "高度最大值"; break;
                    case "HeightMin": result = "高度最小值"; break;
                    case "Concentricity": result = "同心度"; break;
                    case "ConcentricityLimit": result = "同心度上限"; break;
                    case "HeightAvg": result = "高度均值{0}"; break;
                    case "Flatness": result = "平面度{0}"; break;
                    case "Height": result = "高度{0}"; break;
                    case "DeltaX": result = "DeltaX{0}"; break;
                    case "DeltaY": result = "DeltaY{0}"; break;
                    case "FlatnessUpper": result = "平面度上限{0}"; break;
                    case "FlatnessLower": result = "平面度下限{0}"; break;
                    case "HeightUpper": result = "高度上限{0}"; break;
                    case "HeightLower": result = "高度下限{0}"; break;
                    case "XUpper": result = "X{0}上限"; break;
                    case "XLower": result = "X{0}下限"; break;
                    case "YUpper": result = "Y{0}上限"; break;
                    case "YLower": result = "Y{0}下限"; break;
                }
                break;
            case "泰语":
                switch (textKey)
                {
                    // 路径/操作提示
                    case "DirCreateSuccess": result = "สร้างไดเรกทอรีสำเร็จ：{0}"; break;
                    case "DirUseExist": result = "ใช้ไดเรกทอรีที่มีอยู่แล้ว：{0}"; break;
                    case "SaveCsvSuccess": result = "บันทึกข้อมูล CSV สำเร็จ：{0}"; break;
                    case "ReadFileFail": result = "อ่านไฟล์ล้มเหลว：{0}，ข้อผิดพลาด：{1}"; break;
                    case "GetSeqFail": result = "รับหมายเลขลำดับล้มเหลว：{0}"; break;
                    // 基础CSV表头（补充完整）
                    case "Seq": result = "ลำดับการทดสอบ"; break;
                    case "Serial": result = "หมายเลขซีเรียลผลิตภัณฑ์"; break;
                    case "Assy_PN": result = "หมายเลขชิ้นส่วนประกอบ"; break;
                    case "Date_Time": result = "เวลาหลักการทดสอบ"; break;
                    case "Station": result = "ชื่อคอมพิวเตอร์สถานทดสอบ"; break;
                    case "FailCode": result = "รหัสข้อผิดพลาด"; break;
                    case "Duration": result = "ระยะเวลาทดสอบ/s"; break;
                    case "Operator": result = "ผู้ปฏิบัติงาน"; break;
                    case "Work_Order": result = "เลขที่ใบสั่งงาน"; break;
                    case "Remark": result = "หมายเหตุ"; break;
                    // 检测相关CSV表头
                    case "FlatnessResult": result = "ผลการวัดความราบ"; break;
                    case "HeightResult": result = "ผลการวัดความสูง"; break;
                    case "ConcentricityResult": result = "ผลการวัดความกลางตรง"; break;
                    case "PositionResult": result = "ผลการวัดตำแหน่ง"; break;
                    case "FlatnessAvg": result = "ค่าเฉลี่ยความราบ"; break;
                    case "FlatnessMax": result = "ค่าสูงสุดความราบ"; break;
                    case "FlatnessMin": result = "ค่าต่ำสุดความราบ"; break;
                    case "HeightTotalAvg": result = "ค่าเฉลี่ยรวมความสูง"; break;
                    case "HeightMax": result = "ค่าสูงสุดความสูง"; break;
                    case "HeightMin": result = "ค่าต่ำสุดความสูง"; break;
                    case "Concentricity": result = "ความกลางตรง"; break;
                    case "ConcentricityLimit": result = "ขีดจำกัดความกลางตรง"; break;
                    case "HeightAvg": result = "ค่าเฉลี่ยความสูง{0}"; break;
                    case "Flatness": result = "ความราบ{0}"; break;
                    case "Height": result = "ความสูง{0}"; break;
                    case "DeltaX": result = "DeltaX{0}"; break;
                    case "DeltaY": result = "DeltaY{0}"; break;
                    case "FlatnessUpper": result = "ขีดจำกัดบนความราบ{0}"; break;
                    case "FlatnessLower": result = "ขีดจำกัดล่างความราบ{0}"; break;
                    case "HeightUpper": result = "ขีดจำกัดบนความสูง{0}"; break;
                    case "HeightLower": result = "ขีดจำกัดล่างความสูง{0}"; break;
                    case "XUpper": result = "X{0}ขีดจำกัดบน"; break;
                    case "XLower": result = "X{0}ขีดจำกัดล่าง"; break;
                    case "YUpper": result = "Y{0}ขีดจำกัดบน"; break;
                    case "YLower": result = "Y{0}ขีดจำกัดล่าง"; break;
                }
                break;
            case "越语":
                switch (textKey)
                {
                    // 路径/操作提示
                    case "DirCreateSuccess": result = "Tạo thư mục thành công：{0}"; break;
                    case "DirUseExist": result = "Sử dụng thư mục đã tồn tại：{0}"; break;
                    case "SaveCsvSuccess": result = "Lưu dữ liệu CSV thành công：{0}"; break;
                    case "ReadFileFail": result = "Đọc tệp thất bại：{0}，Lỗi：{1}"; break;
                    case "GetSeqFail": result = "Lấy số thứ tự thất bại：{0}"; break;
                    // 基础CSV表头（补充完整）
                    case "Seq": result = "Thứ Tự Kiểm Tra"; break;
                    case "Serial": result = "Số Serial Sản Phẩm"; break;
                    case "Assy_PN": result = "Mã Phần組件"; break;
                    case "Date_Time": result = "Timestamp Kết Quả Kiểm Tra"; break;
                    case "Station": result = "Tên PC Trạm Kiểm Tra"; break;
                    case "FailCode": result = "Mã Lỗi"; break;
                    case "Duration": result = "Thời Gian Kiểm Tra/s"; break;
                    case "Operator": result = "Nhân Viên Thực Hiện"; break;
                    case "Work_Order": result = "Số Đơn Hàng Công"; break;
                    case "Remark": result = "Ghi Chú"; break;
                    // 检测相关CSV表头
                    case "FlatnessResult": result = "Kết Quả Độ Phẳng"; break;
                    case "HeightResult": result = "Kết Quả Chiều Cao"; break;
                    case "ConcentricityResult": result = "Kết Quả Độ Trung Tâm"; break;
                    case "PositionResult": result = "Kết Quả Độ Vị Trí"; break;
                    case "FlatnessAvg": result = "Trung Bình Độ Phẳng"; break;
                    case "FlatnessMax": result = "Tối Đa Độ Phẳng"; break;
                    case "FlatnessMin": result = "Tối Thiểu Độ Phẳng"; break;
                    case "HeightTotalAvg": result = "Trung Bình Tổng Chiều Cao"; break;
                    case "HeightMax": result = "Tối Đa Chiều Cao"; break;
                    case "HeightMin": result = "Tối Thiểu Chiều Cao"; break;
                    case "Concentricity": result = "Độ Trung Tâm"; break;
                    case "ConcentricityLimit": result = "Giới Hạn Độ Trung Tâm"; break;
                    case "HeightAvg": result = "Trung Bình Chiều Cao{0}"; break;
                    case "Flatness": result = "Độ Phẳng{0}"; break;
                    case "Height": result = "Chiều Cao{0}"; break;
                    case "DeltaX": result = "DeltaX{0}"; break;
                    case "DeltaY": result = "DeltaY{0}"; break;
                    case "FlatnessUpper": result = "Giới Hạn Trên Độ Phẳng{0}"; break;
                    case "FlatnessLower": result = "Giới Hạn Dưới Độ Phẳng{0}"; break;
                    case "HeightUpper": result = "Giới Hạn Trên Chiều Cao{0}"; break;
                    case "HeightLower": result = "Giới Hạn Dưới Chiều Cao{0}"; break;
                    case "XUpper": result = "X{0}Giới Hạn Trên"; break;
                    case "XLower": result = "X{0}Giới Hạn Dưới"; break;
                    case "YUpper": result = "Y{0}Giới Hạn Trên"; break;
                    case "YLower": result = "Y{0}Giới Hạn Dưới"; break;
                }
                break;
            default: // 简体中文（默认）
                switch (textKey)
                {
                    // 路径/操作提示
                    case "DirCreateSuccess": result = "目录创建成功：{0}"; break;
                    case "DirUseExist": result = "使用已存在目录：{0}"; break;
                    case "SaveCsvSuccess": result = "CSV数据保存成功：{0}"; break;
                    case "ReadFileFail": result = "读取文件失败：{0}，错误：{1}"; break;
                    case "GetSeqFail": result = "获取序号失败：{0}"; break;
                    // 基础CSV表头
                    case "Seq": result = "测试顺序"; break;
                    case "Serial": result = "产品序列号"; break;
                    case "Assy_PN": result = "组件料号"; break;
                    case "Date_Time": result = "测试结果日期时间戳"; break;
                    case "Station": result = "测试站电脑名称"; break;
                    case "FailCode": result = "故障代码"; break;
                    case "Duration": result = "检测时长/s"; break;
                    case "Operator": result = "操作员"; break;
                    case "Remark": result = "备注"; break;
                    case "Work_Order": result = "工单号"; break;
                    // 检测相关CSV表头
                    case "FlatnessResult": result = "平面度结果"; break;
                    case "HeightResult": result = "高度结果"; break;
                    case "ConcentricityResult": result = "同心度结果"; break;
                    case "PositionResult": result = "位置度结果"; break;
                    case "FlatnessAvg": result = "平面度均值"; break;
                    case "FlatnessMax": result = "平面度最大值"; break;
                    case "FlatnessMin": result = "平面度最小值"; break;
                    case "HeightTotalAvg": result = "高度总均值"; break;
                    case "HeightMax": result = "高度最大值"; break;
                    case "HeightMin": result = "高度最小值"; break;
                    case "Concentricity": result = "同心度"; break;
                    case "ConcentricityLimit": result = "同心度上限"; break;
                    case "HeightAvg": result = "高度均值{0}"; break;
                    case "Flatness": result = "平面度{0}"; break;
                    case "Height": result = "高度{0}"; break;
                    case "DeltaX": result = "DeltaX{0}"; break;
                    case "DeltaY": result = "DeltaY{0}"; break;
                    case "FlatnessUpper": result = "平面度上限{0}"; break;
                    case "FlatnessLower": result = "平面度下限{0}"; break;
                    case "HeightUpper": result = "高度上限{0}"; break;
                    case "HeightLower": result = "高度下限{0}"; break;
                    case "XUpper": result = "X{0}上限"; break;
                    case "XLower": result = "X{0}下限"; break;
                    case "YUpper": result = "Y{0}上限"; break;
                    case "YLower": result = "Y{0}下限"; break;
                }
                break;
        }
        return result;
    }
    #endregion

    #region 辅助：路径日志提示（保留原有逻辑）
    private void LogPathInfo(string msgTemplate, params object[] args)
    {
        try
        {
            string logMsg = string.Format(msgTemplate, args);
            Frm_主窗体.logger.Info(logMsg, false);
        }
        catch { /* 日志记录失败不影响主流程 */ }
    }

    private void LogErrorInfo(string msgTemplate, params object[] args)
    {
        try
        {
            string logMsg = string.Format(msgTemplate, args);
            Frm_主窗体.logger.Error(logMsg, false);
        }
        catch { /* 日志记录失败不影响主流程 */ }
    }
    #endregion

    #region 核心：固定双语言CSV保存（不跟随系统语言切换）
    public void LogData(MeasurementData data, string productName, ref int sequenceNumber)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        lock (_lockObject)
        {
            string dateStr = DateTime.Now.ToString("yyyyMMdd");
            productName = SanitizeFileName(productName ?? "未知产品");
            
            // 构建路径：英文和中文路径分开
            string englishProductDirectory = Path.Combine(_baseMesDirectory, productName);
            string chineseProductDirectory = Path.Combine(_baseDirectory, "Chinese", productName);
            Directory.CreateDirectory(englishProductDirectory);
            Directory.CreateDirectory(chineseProductDirectory);
            
            // 1. 构建双文件路径
            string chineseCsvPath = Path.Combine(chineseProductDirectory, $"{productName}_{dateStr}.csv"); // 中文文件（无后缀）
            string englishCsvPath = Path.Combine(englishProductDirectory, $"{productName}_{dateStr}.csv"); // 英文文件（无后缀）

            // 2. 获取统一序号（确保双文件序号一致）
            sequenceNumber = GetNextSequenceNumber(chineseCsvPath); // 以中文文件为基准

            // 3. 保存简体中文CSV（使用英文格式）
            SaveSingleCsv(data, sequenceNumber, chineseCsvPath, isSimplifiedChinese: true, forceEnglish: true);
            // 4. 保存英文CSV
            SaveSingleCsv(data, sequenceNumber, englishCsvPath, isSimplifiedChinese: false, forceEnglish: true);

            // 5. 更新序号缓存
            UpdateSequenceNumber(chineseCsvPath, sequenceNumber);
            UpdateSequenceNumber(englishCsvPath, sequenceNumber);
        }
    }

    /// <summary>
    /// 修复C#7.3合并赋值问题：替换??=为传统if判断
    /// 获取目标语言CSV文件路径（带语言后缀）
    /// </summary>
    private string GetLanguageCsvPath(string dateDir, string productName)
    {
        string lang = Parameters.systemParam._Language;
        string suffix;

        // C#7.3兼容：替换 suffix ??= "_" + lang; 为传统if判断
        if (_langFileSuffix.TryGetValue(lang, out suffix))
        {
            // 找到对应后缀，直接使用
        }
        else
        {
            // 未找到则使用兜底后缀
            suffix = "_" + lang;
        }

        return Path.Combine(dateDir, $"{productName}.csv");
    }

    private void SaveSingleCsv(MeasurementData data, int sequenceNumber, string csvPath, bool isSimplifiedChinese, bool forceEnglish = false)
    {
        bool isNewFile = !File.Exists(csvPath);
        try
        {
            using (StreamWriter writer = new StreamWriter(csvPath, true, Encoding.UTF8))
            {
                if (isNewFile)
                {
                    // 新文件写入对应语言的表头
                    writer.WriteLine(GetHeader(isSimplifiedChinese, forceEnglish));
                }
                // 构建对应语言的行数据
                string csvLine = BuildCsvLine(data, sequenceNumber, forceEnglish);
                writer.WriteLine(csvLine);
            }
            LogPathInfo(GetLangText("SaveCsvSuccess"), csvPath);
        }
        catch (Exception ex)
        {
            LogErrorInfo("保存CSV失败：{0}，错误：{1}", csvPath, ex.Message);
        }
    }
    #endregion

    #region CSV表头/行构建（修复表头缺失、拼写错误，与数据列严格匹配）
    /// <summary>
    /// 获取CSV表头（重构后无全局语言修改，解决线程安全问题）
    /// </summary>
    /// <param name="isSimplifiedChinese">是否强制简体中文</param>
    /// <param name="forceEnglish">是否强制英文</param>
    /// <returns>对应语言的CSV表头</returns>
    private string GetHeader(bool isSimplifiedChinese = false, bool forceEnglish = false)
    {
        // 根据参数指定目标语言，不修改全局变量
        string targetLang;
        if (forceEnglish)
        {
            targetLang = "英语";
        }
        else if (isSimplifiedChinese)
        {
            targetLang = "简体中文";
        }
        else
        {
            targetLang = null;
        }
        StringBuilder header = new StringBuilder();

        // 基础表头：与BuildCsvLine严格一一对应，顺序一致
        //header.Append(GetLangText("Seq", targetLang)).Append(",");
        header.Append(GetLangText("Serial", targetLang)).Append(",");
        header.Append(GetLangText("Assy_PN", targetLang)).Append(",");
        header.Append(GetLangText("Date_Time", targetLang)).Append(",");
        header.Append(GetLangText("Station", targetLang)).Append(",");
        header.Append(GetLangText("FailCode", targetLang)).Append(",");
        header.Append(GetLangText("Duration", targetLang)).Append(",");
        header.Append(GetLangText("Operator", targetLang)).Append(",");
        header.Append(GetLangText("Remark", targetLang)).Append(",");        
        header.Append(GetLangText("Work_Order", targetLang)).Append(",");

        // 检测结果表头
        header.Append(GetLangText("FlatnessResult", targetLang)).Append(",");
        header.Append(GetLangText("HeightResult", targetLang)).Append(",");
        header.Append(GetLangText("ConcentricityResult", targetLang)).Append(",");
        header.Append(GetLangText("PositionResult", targetLang)).Append(",");

        // 检测统计表头
        header.Append(GetLangText("FlatnessAvg", targetLang)).Append(",");
        header.Append(GetLangText("FlatnessMax", targetLang)).Append(",");
        header.Append(GetLangText("FlatnessMin", targetLang)).Append(",");
        header.Append(GetLangText("HeightTotalAvg", targetLang)).Append(",");
        header.Append(GetLangText("HeightMax", targetLang)).Append(",");
        header.Append(GetLangText("HeightMin", targetLang)).Append(",");
        header.Append(GetLangText("Concentricity", targetLang)).Append(",");
        header.Append(GetLangText("ConcentricityLimit", targetLang)).Append(",");

        // 高度均值（按工具数循环）
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            header.Append(string.Format(GetLangText("HeightAvg", targetLang), i)).Append(",");
        }
        // 平面度测量值（按测量数循环）
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            header.Append(string.Format(GetLangText("Flatness", targetLang), i)).Append(",");
        }
        // 高度测量值（按测量数循环）
        if (forceEnglish)
        {
            // 英文文件：每五个高度数据为一列
            int heightCount = Parameters.detectParams.m高度测量数;
            for (int i = 0; i < heightCount; i += 5)
            {
                int start = i + 1;
                int end = Math.Min(i + 5, heightCount);
                header.Append($"Height{start}-{end}").Append(",");
            }
        }
        else
        {
            // 其他语言：每个高度数据为一列
            for (int i = 1; i <= Parameters.detectParams.m高度测量数; i++)
            {
                header.Append(string.Format(GetLangText("Height", targetLang), i)).Append(",");
            }
        }
        // ΔX/ΔY（按位置检测数循环）
        //for (int i = 1; i <= POSITION_DETECTION_COUNT; i++)
        //{
        //    header.Append(string.Format(GetLangText("DeltaX", targetLang), i)).Append(",");
        //    header.Append(string.Format(GetLangText("DeltaY", targetLang), i)).Append(",");
        //}
        // 平面度上下限（按测量数循环）
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            header.Append(string.Format(GetLangText("FlatnessUpper", targetLang), i)).Append(",");
            header.Append(string.Format(GetLangText("FlatnessLower", targetLang), i)).Append(",");
        }
        //// 高度上下限（按工具数循环）
        //for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        //{
        //    header.Append(string.Format(GetLangText("HeightUpper", targetLang), i)).Append(",");
        //    header.Append(string.Format(GetLangText("HeightLower", targetLang), i)).Append(",");
        //}
        //// X/Y上下限（按位置检测数循环，最后一列无逗号）
        //for (int i = 1; i <= POSITION_DETECTION_COUNT; i++)
        //{
        //    header.Append(string.Format(GetLangText("XUpper", targetLang), i)).Append(",");
        //    header.Append(string.Format(GetLangText("XLower", targetLang), i)).Append(",");
        //    header.Append(string.Format(GetLangText("YUpper", targetLang), i)).Append(",");
        //    header.Append(string.Format(GetLangText("YLower", targetLang), i));
        //    if (i < POSITION_DETECTION_COUNT) header.Append(",");
        //}

        return header.ToString();
    }

    /// <summary>
    /// 构建CSV数据行（修复拼写错误、统一数字格式化）
    /// </summary>
    private string BuildCsvLine(MeasurementData data, int sequenceNumber, bool forceEnglish = false)
    {
        StringBuilder sb = new StringBuilder();
        // 基础数据：与GetHeader严格一一对应
        //sb.Append(sequenceNumber).Append(",");
        sb.Append(EscapeCsvField(data.Serial)).Append(",");
        sb.Append(EscapeCsvField(data.Assy_PN)).Append(",");
        sb.Append(EscapeCsvField(data.Date_Time)).Append(",");
        sb.Append(EscapeCsvField(data.Station)).Append(",");
        sb.Append(EscapeCsvField(data.FailCode)).Append(",");
        sb.Append(EscapeCsvField(data.Duration)).Append(",");
        sb.Append(EscapeCsvField(data.Operator)).Append(",");
        sb.Append(EscapeCsvField(data.Remark)).Append(",");       
        sb.Append(EscapeCsvField(data.Work_Order)).Append(",");

        // 检测结果：字段(结果)格式
        sb.Append(EscapeCsvField($"FlatnessResult({data.TestFlatnessResult})")).Append(",");
        sb.Append(EscapeCsvField($"HeightResult({data.TestHeightsResult})")).Append(",");
        sb.Append(EscapeCsvField($"ConcentricityResult({data.TestConcentricityResult})")).Append(",");
        sb.Append(EscapeCsvField($"PositionResult({data.TestPositionResult})")).Append(","); // 同步修复拼写错误

        // 检测统计值：字段(结果)格式
        sb.Append(EscapeCsvField($"FlatnessAvg({data.FlatnessAverage.ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        sb.Append(EscapeCsvField($"FlatnessMax({data.FlatnessMax.ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        sb.Append(EscapeCsvField($"FlatnessMin({data.FlatnessMin.ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        sb.Append(EscapeCsvField($"HeightTotalAvg({data.HeightsAverage.ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        sb.Append(EscapeCsvField($"HeightMax({data.HeightsMax.ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        sb.Append(EscapeCsvField($"HeightMin({data.HeightsMin.ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        sb.Append(EscapeCsvField($"Concentricity({data.Concentricity.ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        sb.Append(EscapeCsvField($"ConcentricityLimit({data.ConcentricityLimit.ToString(CSV_NUMBER_FORMAT)})")).Append(",");

        // 高度均值：字段(结果)格式
        for (int i = 0; i < Parameters.detectParams.m高度工具数; i++)
        {
            sb.Append(EscapeCsvField($"HeightAvg{i + 1}({data.HeightsAverages[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        }
        // 平面度测量值：字段(结果)格式
        for (int i = 0; i < Parameters.detectParams.m平面度测量数; i++)
        {
            if (forceEnglish)
            {
                // 英文文件：添加字段名和NG标记
                string flatnessValue = data.Flatness[i].ToString(CSV_NUMBER_FORMAT);
                bool isNG = data.Flatness[i] > data.FlatnessUpperLimits[i] || data.Flatness[i] < data.FlatnessLowerLimits[i];
                string formattedValue = isNG ? $"Flatness{i + 1}({flatnessValue}NG)" : $"Flatness{i + 1}({flatnessValue})";
                sb.Append(EscapeCsvField(formattedValue)).Append(",");
            }
            else
            {
                // 其他语言：字段(结果)格式
                sb.Append(EscapeCsvField($"Flatness{i + 1}({data.Flatness[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
            }
        }
        // 高度测量值：保持每五个一组的结构不变
        if (forceEnglish)
        {
            // 英文文件：每五个高度数据为一列，格式为"Height1-5（高度数据1/高度数据2NG/高度数据3/高度数据4/高度数据5）"
            int heightCount = Parameters.detectParams.m高度测量数;
            for (int i = 0; i < heightCount; i += 5)
            {
                int start = i + 1;
                int end = Math.Min(i + 5, heightCount);
                List<string> heightValues = new List<string>();
                for (int j = i; j < end; j++)
                {
                    string heightValue = data.Heights[j].ToString(CSV_NUMBER_FORMAT);
                    // 检查高度是否在上下限范围内（使用第一个工具的上下限作为参考，实际应用中可能需要根据具体配置调整）
                    bool isNG = false;
                    if (data.HeightsUpperLimits.Count > 0 && data.HeightsLowerLimits.Count > 0)
                    {
                        // 使用第一个工具的上下限作为所有高度测量的参考
                        isNG = data.Heights[j] > data.HeightsUpperLimits[0] || data.Heights[j] < data.HeightsLowerLimits[0];
                    }
                    string formattedValue = isNG ? $"{heightValue}NG" : heightValue;
                    heightValues.Add(formattedValue);
                }
                string combinedValue = string.Join("/", heightValues);
                sb.Append(EscapeCsvField($"Height{start}-{end}({combinedValue})")).Append(",");
            }
        }
        else
        {
            // 其他语言：每个高度数据为一列，字段(结果)格式
            for (int i = 0; i < Parameters.detectParams.m高度测量数; i++)
            {
                sb.Append(EscapeCsvField($"Height{i + 1}({data.Heights[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
            }
        }
        // ΔX/ΔY：字段(结果)格式
        //for (int i = 0; i < POSITION_DETECTION_COUNT; i++)
        //{
        //    sb.Append(EscapeCsvField($"DeltaX{i + 1}({data.DeltaX[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        //    sb.Append(EscapeCsvField($"DeltaY{i + 1}({data.DeltaY[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        //}
        // 平面度上下限：字段(结果)格式
        for (int i = 0; i < Parameters.detectParams.m平面度测量数; i++)
        {
            sb.Append(EscapeCsvField($"FlatnessUpper{i + 1}({data.FlatnessUpperLimits[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
            sb.Append(EscapeCsvField($"FlatnessLower{i + 1}({data.FlatnessLowerLimits[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        }
        //// 高度上下限：字段(结果)格式
        //for (int i = 0; i < Parameters.detectParams.m高度工具数; i++)
        //{
        //    sb.Append(EscapeCsvField($"HeightUpper{i + 1}({data.HeightsUpperLimits[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        //    sb.Append(EscapeCsvField($"HeightLower{i + 1}({data.HeightsLowerLimits[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        //}
        //// X/Y上下限：字段(结果)格式，最后一列无逗号
        //for (int i = 0; i < POSITION_DETECTION_COUNT; i++)
        //{
        //    sb.Append(EscapeCsvField($"XUpper{i + 1}({data.XUpperLimits[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        //    sb.Append(EscapeCsvField($"XLower{i + 1}({data.XLowerLimits[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        //    sb.Append(EscapeCsvField($"YUpper{i + 1}({data.YUpperLimits[i].ToString(CSV_NUMBER_FORMAT)})")).Append(",");
        //    sb.Append(EscapeCsvField($"YLower{i + 1}({data.YLowerLimits[i].ToString(CSV_NUMBER_FORMAT)})"));
        //    if (i < POSITION_DETECTION_COUNT - 1) sb.Append(",");
        //}

        return sb.ToString();
    }
    #endregion

    #region 序号管理/文件操作（优化大文件序号读取、提升鲁棒性）
    private void UpdateSequenceNumber(string filePath, int currentSequenceNumber)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath), "文件路径不能为空");
        _sequenceNumbers[filePath] = currentSequenceNumber;
    }

    /// <summary>
    /// 获取下一个自增序号（优化：倒序读最后10行，支持CSV转义字段解析，提升大文件性能）
    /// </summary>
    private int GetNextSequenceNumber(string filePath)
    {
        string fileKey = filePath;
        // 优先从内存缓存获取，提升性能
        if (_sequenceNumbers.TryGetValue(fileKey, out int current))
        {
            return current + 1;
        }
        // 文件不存在，初始化为1
        if (!File.Exists(filePath))
        {
            _sequenceNumbers[fileKey] = 0;
            return 1;
        }
        try
        {
            // 优化：仅读取最后10行，避免大文件逐行读取
            var lastLines = ReadLastNLines(filePath, 10);
            // 修正后代码：创建副本并反转，避免修改原列表，兼容C#7.3
            List<string> tempLines = new List<string>(lastLines); // 创建临时副本
            tempLines.Reverse(); // 对副本执行反转（void方法，修改副本顺序）
            foreach (var line in tempLines) // 遍历反转后的副本，从最后一行往前查找
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    string firstField = ExtractCsvFirstField(line);
                    if (int.TryParse(firstField, out int lastSeq))
                    {
                        _sequenceNumbers[fileKey] = lastSeq;
                        return lastSeq + 1;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            LogErrorInfo(GetLangText("GetSeqFail"), ex.Message);
        }
        // 解析失败，默认从1开始
        _sequenceNumbers[fileKey] = 0;
        return 1;
    }

    /// <summary>
    /// 倒序读取文件最后N行，提升大文件处理性能
    /// </summary>
    private List<string> ReadLastNLines(string filePath, int n)
    {
        List<string> lines = new List<string>();
        using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (var reader = new StreamReader(fs, Encoding.UTF8))
        {
            long position = fs.Length;
            byte[] buffer = new byte[1024];
            StringBuilder sb = new StringBuilder();

            while (position > 0 && lines.Count < n)
            {
                int readSize = (int)Math.Min(buffer.Length, position);
                position -= readSize;
                fs.Seek(position, SeekOrigin.Begin);
                fs.Read(buffer, 0, readSize);

                // 从后往前解析字符，按换行符分割
                for (int i = readSize - 1; i >= 0; i--)
                {
                    if (buffer[i] == '\n')
                    {
                        if (sb.Length > 0)
                        {
                            // 反转字符并添加到列表
                            lines.Add(new string(sb.ToString().Reverse().ToArray()));
                            sb.Clear();
                            if (lines.Count >= n) break;
                        }
                    }
                    else if (buffer[i] != '\r') // 忽略回车符，避免多余空行
                    {
                        sb.Append((char)buffer[i]);
                    }
                }
            }

            // 处理文件开头的最后一行数据
            if (sb.Length > 0)
            {
                lines.Add(new string(sb.ToString().Reverse().ToArray()));
            }
        }
        return lines;
    }

    /// <summary>
    /// 提取CSV行的第一列（支持转义双引号处理，避免Split错误解析）
    /// </summary>
    private string ExtractCsvFirstField(string line)
    {
        if (string.IsNullOrEmpty(line)) return string.Empty;

        // 情况1：第一列带双引号（CSV转义格式）
        if (line.StartsWith("\""))
        {
            int endQuoteIndex = line.IndexOf("\"", 1);
            // 处理内部双引号转义（"" → "）
            while (endQuoteIndex > 0 && endQuoteIndex + 1 < line.Length && line[endQuoteIndex + 1] == '"')
            {
                endQuoteIndex = line.IndexOf("\"", endQuoteIndex + 2);
            }
            if (endQuoteIndex > 0)
            {
                return line.Substring(1, endQuoteIndex - 1).Replace("\"\"", "\"");
            }
        }

        // 情况2：第一列无引号，按逗号分割
        int commaIndex = line.IndexOf(",");
        return commaIndex > 0 ? line.Substring(0, commaIndex) : line;
    }

    /// <summary>
    /// CSV字段转义，遵循标准CSV格式规范
    /// </summary>
    private string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return "";
        // 包含逗号、双引号、换行/回车时，包裹双引号并转义内部双引号
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\r") || field.Contains("\n"))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }
        return field;
    }

    /// <summary>
    /// 清洗文件名，替换非法字符为下划线
    /// </summary>
    private string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return "未知产品";
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            fileName = fileName.Replace(c, '_');
        }
        return fileName;
    }

    public List<string> ReadTodayData(string productCode)
    {
        string dateStr = DateTime.Now.ToString("yyyyMMdd");
        string productName = SanitizeFileName(productCode ?? "未知产品");
        string filePath = Path.Combine(_baseDirectory, dateStr, $"{productName}.csv");
        return ReadDataFromFile(filePath);
    }

    public string GetFilePathByDateAndProduct(DateTime date, string productCode)
    {
        string dateStr = date.ToString("yyyyMMdd");
        string productName = SanitizeFileName(productCode ?? "未知产品");
        return Path.Combine(_baseDirectory, dateStr, $"{productName}.csv");
    }

    public string GetFilePathByDateProductAndLang(DateTime date, string productCode, bool isSimplifiedChinese)
    {
        string dateStr = date.ToString("yyyyMMdd");
        string productName = SanitizeFileName(productCode ?? "未知产品");
        string dateDir = Path.Combine(_baseDirectory, dateStr);
        if (isSimplifiedChinese)
        {
            return Path.Combine(dateDir, $"{productName}.csv");
        }
        else
        {
            return GetLanguageCsvPath(dateDir, productName);
        }
    }

    private List<string> ReadDataFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            return new List<string>();
        try
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                List<string> lines = new List<string>();
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
                return lines;
            }
        }
        catch (Exception ex)
        {
            LogErrorInfo(GetLangText("ReadFileFail"), filePath, ex.Message);
            return new List<string>();
        }
    }

    public void ClearSequenceCache()
    {
        lock (_lockObject)
        {
            _sequenceNumbers.Clear();
        }
    }
    #endregion

    #region 释放资源（修复readonly字典Clear错误，仅释放实例资源）
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // 仅释放实例级缓存资源，移除readonly字典_langFileSuffix的Clear操作
                _sequenceNumbers.Clear();
            }
            _disposed = true;
        }
    }

    ~CsvDataHelper宝德()
    {
        Dispose(false);
    }
    #endregion
}