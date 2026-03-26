using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class CsvDataLogger : IDisposable
{
    private string _baseDirectory;
    private readonly object _lockObject = new object();
    private bool _disposed = false;
    private Dictionary<string, int> _sequenceNumbers = new Dictionary<string, int>();

    public const int HeightCount = 100;
    public const int FlatnessCount = 20;
    public const int DeltaPointCount = 4;

    // 多语言标识后缀（区分双语言文件）
    private readonly Dictionary<string, string> _langFileSuffix = new Dictionary<string, string>()
    {
        { "英语", "_EN" },
        { "繁体中文", "_TC" },
        { "泰语", "_TH" },
        { "越语", "_VN" }
    };

    public CsvDataLogger(string baseDirectory = null)
    {
        _baseDirectory = baseDirectory ?? Path.Combine("D:\\检测数据", "检测数据");

        if (!Directory.Exists(baseDirectory))
        {
            Directory.CreateDirectory(baseDirectory);
            LogPathInfo(GetLangText("DirCreateSuccess"), _baseDirectory);
        }
        else
        {
            LogPathInfo(GetLangText("DirUseExist"), _baseDirectory);
        }
    }

    public class MeasurementData
    {
        public string TestTime { get; set; }
        public string machineNo { get; set; }
        public string sn { get; set; }
        public string groupName { get; set; }
        public string result { get; set; }
        public string testUser { get; set; }
        public string woNo { get; set; }
        public string TestHeightsResult { get; set; }
        public string TestFlatnessResult { get; set; }
        public string TestConcentricityResult { get; set; }
        public string TestPoszationResult { get; set; }
        // 导热膏结果相关属性
        public string TestThermalPasteLengthResult { get; set; }
        public string TestThermalPasteWidthResult { get; set; }
        public string TestThermalPasteAreaResult { get; set; }
        public string TestThermalPasteDiameterResult { get; set; }
        public string TestThermalPastePitResult { get; set; }
        // 导热膏数值相关属性
        public double ThermalPasteLength { get; set; }
        public double ThermalPasteWidth { get; set; }
        public double ThermalPasteArea { get; set; }
        public double ThermalPasteDiameter { get; set; }
        public double ThermalPastePit { get; set; }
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
            HeightsAverages = new List<double>(new double[20]);
            Heights = new List<double>(new double[HeightCount]);
            HeightsUpperLimits = new List<double>(new double[HeightCount]);
            HeightsLowerLimits = new List<double>(new double[HeightCount]);
            Flatness = new List<double>(new double[FlatnessCount]);
            FlatnessUpperLimits = new List<double>(new double[FlatnessCount]);
            FlatnessLowerLimits = new List<double>(new double[FlatnessCount]);
            DeltaX = new List<double>(new double[DeltaPointCount]);
            DeltaY = new List<double>(new double[DeltaPointCount]);
            XUpperLimits = new List<double>(new double[DeltaPointCount]);
            XLowerLimits = new List<double>(new double[DeltaPointCount]);
            YUpperLimits = new List<double>(new double[DeltaPointCount]);
            YLowerLimits = new List<double>(new double[DeltaPointCount]);
        }
    }

    #region 核心：多语言文本获取（纯传统switch兼容C#7.3）
    private string GetLangText(string textKey)
    {
        string result = textKey;
        switch (Parameters.systemParam._Language)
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
                    // CSV表头
                    case "Seq": result = "Test Sequence"; break;
                    case "TestTime": result = "Test Time"; break;
                    case "MachineNo": result = "Machine No."; break;
                    case "Sn": result = "Product SN"; break;
                    case "GroupName": result = "Test Station"; break;
                    case "Result": result = "Test Result"; break;
                    case "Operator": result = "Operator ID"; break;
                    case "WoNo": result = "Work Order No."; break;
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
                    // 导热膏相关
                    case "ThermalPasteLength": result = "Thermal Paste Length"; break;
                    case "ThermalPasteWidth": result = "Thermal Paste Width"; break;
                    case "ThermalPasteArea": result = "Thermal Paste Area"; break;
                    case "ThermalPasteDiameter": result = "Thermal Paste Diameter"; break;
                    case "ThermalPastePitDetection": result = "Thermal Paste Pit Detection"; break;
                    case "ThermalPasteLengthResult": result = "Thermal Paste Length Result"; break;
                    case "ThermalPasteWidthResult": result = "Thermal Paste Width Result"; break;
                    case "ThermalPasteAreaResult": result = "Thermal Paste Area Result"; break;
                    case "ThermalPasteDiameterResult": result = "Thermal Paste Diameter Result"; break;
                    case "ThermalPastePitResult": result = "Thermal Paste Pit Result"; break;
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
                    // CSV表头
                    case "Seq": result = "測試順序"; break;
                    case "TestTime": result = "測試時間"; break;
                    case "MachineNo": result = "測試機台編號"; break;
                    case "Sn": result = "產品條碼"; break;
                    case "GroupName": result = "測試工站名稱"; break;
                    case "Result": result = "測試結果"; break;
                    case "Operator": result = "作業員工號"; break;
                    case "WoNo": result = "工單號"; break;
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
                    case "DeltaX": result = "X偏差{0}"; break;
                    case "DeltaY": result = "Y偏差{0}"; break;
                    case "FlatnessUpper": result = "平面度上限{0}"; break;
                    case "FlatnessLower": result = "平面度下限{0}"; break;
                    case "HeightUpper": result = "高度上限{0}"; break;
                    case "HeightLower": result = "高度下限{0}"; break;
                    case "XUpper": result = "X{0}上限"; break;
                    case "XLower": result = "X{0}下限"; break;
                    case "YUpper": result = "Y{0}上限"; break;
                    case "YLower": result = "Y{0}下限"; break;
                    // 导热膏相关
                    case "ThermalPasteLength": result = "導熱膏長度"; break;
                    case "ThermalPasteWidth": result = "導熱膏寬度"; break;
                    case "ThermalPasteArea": result = "導熱膏面積"; break;
                    case "ThermalPasteDiameter": result = "導熱膏直徑"; break;
                    case "ThermalPastePitDetection": result = "導熱膏凹坑檢測"; break;
                    case "ThermalPasteLengthResult": result = "導熱膏長度結果"; break;
                    case "ThermalPasteWidthResult": result = "導熱膏寬度結果"; break;
                    case "ThermalPasteAreaResult": result = "導熱膏面積結果"; break;
                    case "ThermalPasteDiameterResult": result = "導熱膏直徑結果"; break;
                    case "ThermalPastePitResult": result = "導熱膏凹坑結果"; break;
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
                    // CSV表头
                    case "Seq": result = "ลำดับการทดสอบ"; break;
                    case "TestTime": result = "เวลาทดสอบ"; break;
                    case "MachineNo": result = "รหัสเครื่องทดสอบ"; break;
                    case "Sn": result = "บาร์โค้ดผลิตภัณฑ์"; break;
                    case "GroupName": result = "ชื่อสถานทดสอบ"; break;
                    case "Result": result = "ผลการทดสอบ"; break;
                    case "Operator": result = "รหัสพนักงาน"; break;
                    case "WoNo": result = "รหัสใบสั่งงาน"; break;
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
                    case "DeltaX": result = "X ความคลาดเคลื่อน{0}"; break;
                    case "DeltaY": result = "Y ความคลาดเคลื่อน{0}"; break;
                    case "FlatnessUpper": result = "ขีดจำกัดบนความราบ{0}"; break;
                    case "FlatnessLower": result = "ขีดจำกัดล่างความราบ{0}"; break;
                    case "HeightUpper": result = "ขีดจำกัดบนความสูง{0}"; break;
                    case "HeightLower": result = "ขีดจำกัดล่างความสูง{0}"; break;
                    case "XUpper": result = "X{0}ขีดจำกัดบน"; break;
                    case "XLower": result = "X{0}ขีดจำกัดล่าง"; break;
                    case "YUpper": result = "Y{0}ขีดจำกัดบน"; break;
                    case "YLower": result = "Y{0}ขีดจำกัดล่าง"; break;
                    // 导热膏相关
                    case "ThermalPasteLength": result = "ความยาวปัจจุบันความร้อน"; break;
                    case "ThermalPasteWidth": result = "ความกว้างปัจจุบันความร้อน"; break;
                    case "ThermalPasteArea": result = "พื้นที่ปัจจุบันความร้อน"; break;
                    case "ThermalPasteDiameter": result = "เส้นผ่านศูนย์กลางปัจจุบันความร้อน"; break;
                    case "ThermalPastePitDetection": result = "การตรวจจับรูของปัจจุบันความร้อน"; break;
                    case "ThermalPasteLengthResult": result = "ผลความยาวปัจจุบันความร้อน"; break;
                    case "ThermalPasteWidthResult": result = "ผลความกว้างปัจจุบันความร้อน"; break;
                    case "ThermalPasteAreaResult": result = "ผลพื้นที่ปัจจุบันความร้อน"; break;
                    case "ThermalPasteDiameterResult": result = "ผลเส้นผ่านศูนย์กลางปัจจุบันความร้อน"; break;
                    case "ThermalPastePitResult": result = "ผลการตรวจจับรูของปัจจุบันความร้อน"; break;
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
                    // CSV表头
                    case "Seq": result = "Thứ Tự Kiểm Tra"; break;
                    case "TestTime": result = "Thời Gian Kiểm Tra"; break;
                    case "MachineNo": result = "Mã Máy Kiểm Tra"; break;
                    case "Sn": result = "Mã Barcode Sản Phẩm"; break;
                    case "GroupName": result = "Tên Trạm Kiểm Tra"; break;
                    case "Result": result = "Kết Quả Kiểm Tra"; break;
                    case "Operator": result = "Mã Nhân Viên"; break;
                    case "WoNo": result = "Mã Đơn Hàng"; break;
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
                    case "DeltaX": result = "X Sai Số{0}"; break;
                    case "DeltaY": result = "Y Sai Số{0}"; break;
                    case "FlatnessUpper": result = "Giới Hạn Trên Độ Phẳng{0}"; break;
                    case "FlatnessLower": result = "Giới Hạn Dưới Độ Phẳng{0}"; break;
                    case "HeightUpper": result = "Giới Hạn Trên Chiều Cao{0}"; break;
                    case "HeightLower": result = "Giới Hạn Dưới Chiều Cao{0}"; break;
                    case "XUpper": result = "X{0}Giới Hạn Trên"; break;
                    case "XLower": result = "X{0}Giới Hạn Dưới"; break;
                    case "YUpper": result = "Y{0}Giới Hạn Trên"; break;
                    case "YLower": result = "Y{0}Giới Hạn Dưới"; break;
                    // 导热膏相关
                    case "ThermalPasteLength": result = "Chiều Dài Dầu Chuyển Nhiệt"; break;
                    case "ThermalPasteWidth": result = "Chiều Rộng Dầu Chuyển Nhiệt"; break;
                    case "ThermalPasteArea": result = "Diện Tích Dầu Chuyển Nhiệt"; break;
                    case "ThermalPasteDiameter": result = "Đường Kính Dầu Chuyển Nhiệt"; break;
                    case "ThermalPastePitDetection": result = "Kiểm Tra Lỗ Dầu Chuyển Nhiệt"; break;
                    case "ThermalPasteLengthResult": result = "Kết Quả Chiều Dài Dầu Chuyển Nhiệt"; break;
                    case "ThermalPasteWidthResult": result = "Kết Quả Chiều Rộng Dầu Chuyển Nhiệt"; break;
                    case "ThermalPasteAreaResult": result = "Kết Quả Diện Tích Dầu Chuyển Nhiệt"; break;
                    case "ThermalPasteDiameterResult": result = "Kết Quả Đường Kính Dầu Chuyển Nhiệt"; break;
                    case "ThermalPastePitResult": result = "Kết Quả Kiểm Tra Lỗ Dầu Chuyển Nhiệt"; break;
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
                    // CSV表头
                    case "Seq": result = "测试顺序"; break;
                    case "TestTime": result = "测试时间"; break;
                    case "MachineNo": result = "测试机台编号"; break;
                    case "Sn": result = "产品条码"; break;
                    case "GroupName": result = "测试工位名称"; break;
                    case "Result": result = "测试结果"; break;
                    case "Operator": result = "作业员工号"; break;
                    case "WoNo": result = "工单号"; break;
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
                    case "DeltaX": result = "X偏差{0}"; break;
                    case "DeltaY": result = "Y偏差{0}"; break;
                    case "FlatnessUpper": result = "平面度上限{0}"; break;
                    case "FlatnessLower": result = "平面度下限{0}"; break;
                    case "HeightUpper": result = "高度上限{0}"; break;
                    case "HeightLower": result = "高度下限{0}"; break;
                    case "XUpper": result = "X{0}上限"; break;
                    case "XLower": result = "X{0}下限"; break;
                    case "YUpper": result = "Y{0}上限"; break;
                    case "YLower": result = "Y{0}下限"; break;
                    // 导热膏相关
                    case "ThermalPasteLength": result = "导热膏长度"; break;
                    case "ThermalPasteWidth": result = "导热膏宽度"; break;
                    case "ThermalPasteArea": result = "导热膏面积"; break;
                    case "ThermalPasteDiameter": result = "导热膏直径"; break;
                    case "ThermalPastePitDetection": result = "导热膏凹坑检测"; break;
                    case "ThermalPasteLengthResult": result = "导热膏长度结果"; break;
                    case "ThermalPasteWidthResult": result = "导热膏宽度结果"; break;
                    case "ThermalPasteAreaResult": result = "导热膏面积结果"; break;
                    case "ThermalPasteDiameterResult": result = "导热膏直径结果"; break;
                    case "ThermalPastePitResult": result = "导热膏凹坑结果"; break;
                }
                break;
        }
        return result;
    }
    #endregion

    #region 辅助：路径日志提示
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

    #region 核心：双语言CSV保存（修复C#7.3合并赋值问题）
    public void LogData(MeasurementData data, string productName, ref int sequenceNumber)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        lock (_lockObject)
        {
            string dateStr = DateTime.Now.ToString("yyyyMMdd");
            string dateDirectory = Path.Combine(_baseDirectory, dateStr);
            Directory.CreateDirectory(dateDirectory);
            productName = SanitizeFileName(productName ?? "未知产品");

            // 1. 构建双文件路径（简体中文+目标语言）
            string scCsvPath = Path.Combine(dateDirectory, $"{productName}.csv"); // 简体中文文件（无后缀）
            string langCsvPath = GetLanguageCsvPath(dateDirectory, productName); // 目标语言文件（带后缀）

            // 2. 获取统一序号（确保双文件序号一致）
            sequenceNumber = GetNextSequenceNumber(scCsvPath); // 以简体文件为基准

            // 3. 保存简体中文CSV
            SaveSingleCsv(data, sequenceNumber, scCsvPath, isSimplifiedChinese: true);
            // 4. 保存目标语言CSV
            SaveSingleCsv(data, sequenceNumber, langCsvPath, isSimplifiedChinese: false);

            // 5. 更新序号缓存
            UpdateSequenceNumber(scCsvPath, sequenceNumber);
            UpdateSequenceNumber(langCsvPath, sequenceNumber);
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

        return Path.Combine(dateDir, $"{productName}{suffix}.csv");
    }

    private void SaveSingleCsv(MeasurementData data, int sequenceNumber, string csvPath, bool isSimplifiedChinese)
    {
        bool isNewFile = !File.Exists(csvPath);
        try
        {
            using (StreamWriter writer = new StreamWriter(csvPath, true, Encoding.UTF8))
            {
                if (isNewFile)
                {
                    // 新文件写入对应语言的表头
                    writer.WriteLine(GetHeader(isSimplifiedChinese));
                }
                // 构建对应语言的行数据
                string csvLine = BuildCsvLine(data, sequenceNumber);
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

    #region CSV表头/行构建
    private string GetHeader(bool isSimplifiedChinese = false)
    {
        // 强制简体中文时，临时保存全局语言，构建后恢复
        string originalLang = null;
        if (isSimplifiedChinese && Parameters.systemParam._Language != "简体中文")
        {
            originalLang = Parameters.systemParam._Language;
            Parameters.systemParam._Language = "简体中文";
        }

        StringBuilder header = new StringBuilder();
        header.Append(GetLangText("Seq")).Append(",");
        header.Append(GetLangText("TestTime")).Append(",");
        header.Append(GetLangText("MachineNo")).Append(",");
        header.Append(GetLangText("Sn")).Append(",");
        header.Append(GetLangText("GroupName")).Append(",");
        header.Append(GetLangText("Result")).Append(",");
        header.Append(GetLangText("Operator")).Append(",");
        header.Append(GetLangText("WoNo")).Append(",");
        header.Append(GetLangText("FlatnessResult")).Append(",");
        header.Append(GetLangText("HeightResult")).Append(",");
        header.Append(GetLangText("ConcentricityResult")).Append(",");
        header.Append(GetLangText("PositionResult")).Append(",");
        // 导热膏结果列（在位置度结果后面）
        header.Append(GetLangText("ThermalPasteLengthResult")).Append(",");
        header.Append(GetLangText("ThermalPasteWidthResult")).Append(",");
        header.Append(GetLangText("ThermalPasteAreaResult")).Append(",");
        header.Append(GetLangText("ThermalPasteDiameterResult")).Append(",");
        header.Append(GetLangText("ThermalPastePitResult")).Append(",");
        header.Append(GetLangText("FlatnessAvg")).Append(",");
        header.Append(GetLangText("FlatnessMax")).Append(",");
        header.Append(GetLangText("FlatnessMin")).Append(",");
        header.Append(GetLangText("HeightTotalAvg")).Append(",");
        header.Append(GetLangText("HeightMax")).Append(",");
        header.Append(GetLangText("HeightMin")).Append(",");
        header.Append(GetLangText("Concentricity")).Append(",");
        // 导热膏数值列（在同心度后面）
        header.Append(GetLangText("ThermalPasteLength")).Append(",");
        header.Append(GetLangText("ThermalPasteWidth")).Append(",");
        header.Append(GetLangText("ThermalPasteArea")).Append(",");
        header.Append(GetLangText("ThermalPasteDiameter")).Append(",");
        header.Append(GetLangText("ThermalPastePitDetection")).Append(",");
        header.Append(GetLangText("ConcentricityLimit")).Append(",");

        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            header.Append(string.Format(GetLangText("HeightAvg"), i)).Append(",");
        }
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            header.Append(string.Format(GetLangText("Flatness"), i)).Append(",");
        }
        for (int i = 1; i <= Parameters.detectParams.m高度测量数; i++)
        {
            header.Append(string.Format(GetLangText("Height"), i)).Append(",");
        }
        for (int i = 1; i <= DeltaPointCount; i++)
        {
            header.Append(string.Format(GetLangText("DeltaX"), i)).Append(",");
            header.Append(string.Format(GetLangText("DeltaY"), i)).Append(",");
        }
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            header.Append(string.Format(GetLangText("FlatnessUpper"), i)).Append(",");
            header.Append(string.Format(GetLangText("FlatnessLower"), i)).Append(",");
        }
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            header.Append(string.Format(GetLangText("HeightUpper"), i)).Append(",");
            header.Append(string.Format(GetLangText("HeightLower"), i)).Append(",");
        }
        for (int i = 1; i <= 4; i++)
        {
            header.Append(string.Format(GetLangText("XUpper"), i)).Append(",");
            header.Append(string.Format(GetLangText("XLower"), i)).Append(",");
            header.Append(string.Format(GetLangText("YUpper"), i)).Append(",");
            header.Append(string.Format(GetLangText("YLower"), i));
            if (i < 4) header.Append(",");
        }

        // 恢复全局语言
        if (originalLang != null)
        {
            Parameters.systemParam._Language = originalLang;
        }

        return header.ToString();
    }

    private string BuildCsvLine(MeasurementData data, int sequenceNumber)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(sequenceNumber).Append(",");
        sb.Append(EscapeCsvField(data.TestTime)).Append(",");
        sb.Append(EscapeCsvField(data.machineNo)).Append(",");
        sb.Append(EscapeCsvField(data.sn)).Append(",");
        sb.Append(EscapeCsvField(data.groupName)).Append(",");
        sb.Append(EscapeCsvField(data.result)).Append(",");
        sb.Append(EscapeCsvField(data.testUser)).Append(",");
        sb.Append(EscapeCsvField(data.woNo)).Append(",");
        sb.Append(EscapeCsvField(data.TestFlatnessResult)).Append(",");
        sb.Append(EscapeCsvField(data.TestHeightsResult)).Append(",");
        sb.Append(EscapeCsvField(data.TestConcentricityResult)).Append(",");
        sb.Append(EscapeCsvField(data.TestPoszationResult)).Append(",");
        // 导热膏结果数据（在位置度结果后面）
        sb.Append(EscapeCsvField(data.TestThermalPasteLengthResult)).Append(","); // 导热膏长度结果
        sb.Append(EscapeCsvField(data.TestThermalPasteWidthResult)).Append(","); // 导热膏宽度结果
        sb.Append(EscapeCsvField(data.TestThermalPasteAreaResult)).Append(","); // 导热膏面积结果
        sb.Append(EscapeCsvField(data.TestThermalPasteDiameterResult)).Append(","); // 导热膏直径结果
        sb.Append(EscapeCsvField(data.TestThermalPastePitResult)).Append(","); // 导热膏凹坑结果
        sb.Append(data.FlatnessAverage.ToString("F4")).Append(",");
        sb.Append(data.FlatnessMax.ToString("F4")).Append(",");
        sb.Append(data.FlatnessMin.ToString("F4")).Append(",");
        sb.Append(data.HeightsAverage.ToString("F4")).Append(",");
        sb.Append(data.HeightsMax.ToString("F4")).Append(",");
        sb.Append(data.HeightsMin.ToString("F4")).Append(",");
        sb.Append(data.Concentricity.ToString("F4")).Append(",");
        // 导热膏数值数据（在同心度后面）
        sb.Append(data.ThermalPasteLength.ToString("F4")).Append(",");
        sb.Append(data.ThermalPasteWidth.ToString("F4")).Append(",");
        sb.Append(data.ThermalPasteArea.ToString("F4")).Append(",");
        sb.Append(data.ThermalPasteDiameter.ToString("F4")).Append(",");
        sb.Append(data.ThermalPastePit.ToString("F4")).Append(",");
        sb.Append(data.ConcentricityLimit.ToString("F4")).Append(",");

        for (int i = 0; i < Parameters.detectParams.m高度工具数; i++)
        {
            sb.Append(data.HeightsAverages[i].ToString("F4")).Append(",");
        }
        for (int i = 0; i < Parameters.detectParams.m平面度测量数; i++)
        {
            sb.Append(data.Flatness[i].ToString("F4")).Append(",");
        }
        for (int i = 0; i < Parameters.detectParams.m高度测量数; i++)
        {
            sb.Append(data.Heights[i].ToString("F4")).Append(",");
        }
        for (int i = 0; i < 4; i++)
        {
            sb.Append(data.DeltaX[i].ToString("F4")).Append(",");
            sb.Append(data.DeltaY[i].ToString("F4")).Append(",");
        }
        for (int i = 0; i < Parameters.detectParams.m平面度测量数; i++)
        {
            sb.Append(data.FlatnessUpperLimits[i].ToString("F4")).Append(",");
            sb.Append(data.FlatnessLowerLimits[i].ToString("F4")).Append(",");
        }
        for (int i = 0; i < Parameters.detectParams.m高度工具数; i++)
        {
            sb.Append(data.HeightsUpperLimits[i].ToString("F4")).Append(",");
            sb.Append(data.HeightsLowerLimits[i].ToString("F4")).Append(",");
        }
        for (int i = 0; i < 4; i++)
        {
            sb.Append(data.XUpperLimits[i].ToString("F4")).Append(",");
            sb.Append(data.XLowerLimits[i].ToString("F4")).Append(",");
            sb.Append(data.YUpperLimits[i].ToString("F4")).Append(",");
            sb.Append(data.YLowerLimits[i].ToString("F4"));
            if (i < 3) sb.Append(",");
        }

        return sb.ToString();
    }
    #endregion

    #region 序号管理/文件操作
    private void UpdateSequenceNumber(string filePath, int currentSequenceNumber)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentNullException(nameof(filePath), "文件路径不能为空");
        _sequenceNumbers[filePath] = currentSequenceNumber;
    }

    private int GetNextSequenceNumber(string filePath)
    {
        string fileKey = filePath;
        if (_sequenceNumbers.TryGetValue(fileKey, out int current))
        {
            return current + 1;
        }
        if (!File.Exists(filePath))
        {
            _sequenceNumbers[fileKey] = 0;
            return 1;
        }
        try
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                string lastLine = null;
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line) && !char.IsLetter(line[0]))
                    {
                        lastLine = line;
                    }
                }
                if (lastLine != null)
                {
                    string[] fields = lastLine.Split(',');
                    if (fields.Length > 0 && int.TryParse(fields[0], out int lastSeq))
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
        _sequenceNumbers[fileKey] = 0;
        return 1;
    }

    private string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return "";
        if (field.Contains(",") || field.Contains("\"") || field.Contains("\r") || field.Contains("\n"))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }
        return field;
    }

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

    #region 释放资源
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
                _sequenceNumbers.Clear();
                _langFileSuffix.Clear();
            }
            _disposed = true;
        }
    }

    ~CsvDataLogger()
    {
        Dispose(false);
    }
    #endregion
}