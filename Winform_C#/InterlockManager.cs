﻿﻿﻿﻿﻿﻿﻿﻿﻿using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace 昆山曼赫电子科技
{
    /// <summary>
    /// 设备与上传软件互锁核心类（多语言版）
    /// 宝德MES系统互锁功能实现
    /// 功能说明：
    /// 1. 与上传软件通过文本文件进行通信
    /// 2. 检查上传软件运行状态
    /// 3. 处理设备与上传软件之间的信号交互
    /// 4. 支持多语言日志输出
    /// </summary>
    public class InterlockManager
    {
        #region 轮询配置常量
        /// <summary>
        /// 轮询间隔时间（毫秒）
        /// 需求要求：0.5秒轮询一次
        /// </summary>
        private const int PollIntervalMs = 500; // 轮询间隔0.5秒

        /// <summary>
        /// 时间连续不变最大次数
        /// 需求要求：连续5次时间不变则判定上传软件未运行
        /// </summary>
        private const int MaxUnchangedCount = 5; // 时间连续不变最大次数

        /// <summary>
        /// 状态轮询最大次数
        /// 需求要求：最多轮询20次
        /// </summary>
        private const int MaxPollTimes = 20; // 状态轮询最大次数
        #endregion

        #region 状态跟踪变量
        /// <summary>
        /// 上次读取的时间戳
        /// 用于判断上传软件是否在运行
        /// </summary>
        private string _lastReadTime = string.Empty;

        /// <summary>
        /// 时间未变化的连续次数
        /// 用于判断上传软件是否停止运行
        /// </summary>
        private int _unchangedTimeCount = 0;
        #endregion

        #region 多语言核心配置 - 日志文本字典（中文为Key，映射各语言）
        /// <summary>
        /// 互锁模块日志多语言字典（覆盖所有硬编码日志文本）
        /// 语言：简体中文/英语/泰语/越语/繁体中文（与系统全局保持一致）
        /// </summary>
        private readonly Dictionary<string, Dictionary<string, string>> _interlockLangMap = new Dictionary<string, Dictionary<string, string>>()
        {
            {
                "简体中文", new Dictionary<string, string>()
                {
                    ["InterlockFileNotFound"] = "错误：未找到Interlock.txt文件，请确认上传软件已部署！",
                    ["InterlockFileFormatError"] = "Interlock.txt内容格式错误，必须包含2行数据！",
                    ["UploadSoftwareNotRunning"] = "上传软件未打开或未启动运行，请确认再测试！",
                    ["UploadDataNG"] = "上传数据NG，请检查确认后再扫码运行！",
                    ["InterlockStatusFormatError"] = "Interlock.txt状态行格式错误，仅支持OK/NG/空！",
                    ["FileAccessFailed"] = "文件访问失败（被占用）{0}",
                    ["InterlockCheckError"] = "互锁检查异常：{0}",
                    ["SendQrCodeSuccess"] = "设备已发送二维码：{0}",
                    ["SendAckSignalSuccess"] = "设备已发送确认信号：1",
                    ["PollTimeoutError"] = "报警：轮询20次未获取到上传软件状态，上传程序异常！",
                    ["FileWriteFailed"] = "文件写入失败：{0}",
                    ["CsvFileNotFound"] = "CSV文件不存在，请确认,路径{0}",
                    ["CsvNoDataRow"] = "CSV文件无数据行（仅包含表头或为空）",
                    ["CsvMissingColumns"] = "CSV表头缺少目标列：{0}",
                    ["CsvNoValidData"] = "CSV无有效数据行，无法获取对应值",
                    ["GetCsvDataSuccess"] = "获取到对应值：是否校验二维码：{0}二维码总长：{1}二维码管控内容：{2}",
                    ["CsvReadError"] = "缺少CSV:{0}"
                }
            },
            {
                "英语", new Dictionary<string, string>()
                {
                    ["InterlockFileNotFound"] = "Error: Interlock.txt file not found, please confirm the upload software is deployed!",
                    ["InterlockFileFormatError"] = "Interlock.txt content format error, must contain 2 lines of data!",
                    ["UploadSoftwareNotRunning"] = "Upload software is not open or running, please confirm and test again!",
                    ["UploadDataNG"] = "Upload data NG, please check and confirm before scanning!",
                    ["InterlockStatusFormatError"] = "Interlock.txt status line format error, only supports OK/NG/empty!",
                    ["FileAccessFailed"] = "File access failed (occupied) {0}",
                    ["InterlockCheckError"] = "Interlock check exception: {0}",
                    ["SendQrCodeSuccess"] = "Device sent QR code: {0}",
                    ["SendAckSignalSuccess"] = "Device sent confirmation signal: 1",
                    ["PollTimeoutError"] = "Alarm: No upload software status obtained after 20 polls, upload program exception!",
                    ["FileWriteFailed"] = "File write failed: {0}",
                    ["CsvFileNotFound"] = "CSV file does not exist, please confirm, path {0}",
                    ["CsvNoDataRow"] = "CSV file has no data rows (only header or empty)",
                    ["CsvMissingColumns"] = "CSV header missing target columns: {0}",
                    ["CsvNoValidData"] = "CSV has no valid data rows, cannot get corresponding values",
                    ["GetCsvDataSuccess"] = "Obtained values: Verify QR Code: {0} QR Code Total Length: {1} QR Code Control Content: {2}",
                    ["CsvReadError"] = "Missing CSV:{0}"
                }
            },
            {
                "泰语", new Dictionary<string, string>()
                {
                    ["InterlockFileNotFound"] = "ข้อผิดพลาด: ไม่พบไฟล์ Interlock.txt กรุณายืนยันว่าโปรแกรมอัปโหลดได้รับการติดตั้ง!",
                    ["InterlockFileFormatError"] = "ข้อผิดพลาดรูปแบบเนื้อหา Interlock.txt ต้องมีข้อมูล 2 บรรทัด!",
                    ["UploadSoftwareNotRunning"] = "โปรแกรมอัปโหลดไม่ได้เปิดหรือรัน กรุณายืนยันและทดสอบอีกครั้ง!",
                    ["UploadDataNG"] = "อัปโหลดข้อมูล NG กรุณาตรวจสอบและยืนยันก่อนสแกน!",
                    ["InterlockStatusFormatError"] = "ข้อผิดพลาดรูปแบบบรรทัดสถานะ Interlock.txt รองรับเฉพาะ OK/NG/ว่าง!",
                    ["FileAccessFailed"] = "การเข้าถึงไฟล์ล้มเหลว (ถูกใช้งาน) {0}",
                    ["InterlockCheckError"] = "ข้อยกเว้นการตรวจสอบการล็อกร่วม: {0}",
                    ["SendQrCodeSuccess"] = "อุปกรณ์ได้ส่งโค้ด QR: {0}",
                    ["SendAckSignalSuccess"] = "อุปกรณ์ได้ส่งสัญญาณยืนยัน: 1",
                    ["PollTimeoutError"] = "แจ้งเตือน: ไม่ได้รับสถานะโปรแกรมอัปโหลดหลังจากโพล 20 ครั้ง โปรแกรมอัปโหลดผิดปกติ!",
                    ["FileWriteFailed"] = "การเขียนไฟล์ล้มเหลว: {0}",
                    ["CsvFileNotFound"] = "ไฟล์ CSV ไม่มีอยู่ กรุณายืนยัน พาธ {0}",
                    ["CsvNoDataRow"] = "ไฟล์ CSV ไม่มีแถวข้อมูล (มีเฉพาะหัวตารางหรือว่าง)",
                    ["CsvMissingColumns"] = "หัวตาราง CSV ขาดคอลัมน์เป้าหมาย: {0}",
                    ["CsvNoValidData"] = "CSV ไม่มีแถวข้อมูลที่ถูกต้องไม่สามารถรับค่าที่สอดคล้องกันได้",
                    ["GetCsvDataSuccess"] = "ได้รับค่า: ตรวจสอบโค้ด QR: {0} ความยาวรวมโค้ด QR: {1} เนื้อหาควบคุมโค้ด QR: {2}",
                    ["CsvReadError"] = "ขาด CSV:{0}"
                }
            },
            {
                "越语", new Dictionary<string, string>()
                {
                    ["InterlockFileNotFound"] = "Lỗi: Không tìm thấy tệp Interlock.txt, vui lòng xác nhận phần mềm upload đã được triển khai!",
                    ["InterlockFileFormatError"] = "Lỗi định dạng nội dung Interlock.txt, phải chứa 2 dòng dữ liệu!",
                    ["UploadSoftwareNotRunning"] = "Phần mềm upload chưa mở hoặc chưa chạy, vui lòng xác nhận và thử lại!",
                    ["UploadDataNG"] = "Upload dữ liệu NG, vui lòng kiểm tra và xác nhận trước khi quét mã!",
                    ["InterlockStatusFormatError"] = "Lỗi định dạng dòng trạng thái Interlock.txt, chỉ hỗ trợ OK/NG/không có gì!",
                    ["FileAccessFailed"] = "Truy cập tệp thất bại (đang được sử dụng) {0}",
                    ["InterlockCheckError"] = "Lỗi ngoại lệ kiểm tra khóa liên kết: {0}",
                    ["SendQrCodeSuccess"] = "Thiết bị đã gửi mã QR: {0}",
                    ["SendAckSignalSuccess"] = "Thiết bị đã gửi tín hiệu xác nhận: 1",
                    ["PollTimeoutError"] = "Cảnh báo: Không lấy được trạng thái phần mềm upload sau 20 lần poll, chương trình upload異常!",
                    ["FileWriteFailed"] = "Ghi tệp thất bại: {0}",
                    ["CsvFileNotFound"] = "Tệp CSV không tồn tại, vui lòng xác nhận, đường dẫn {0}",
                    ["CsvNoDataRow"] = "Tệp CSV không có dòng dữ liệu (chỉ có header hoặc trống)",
                    ["CsvMissingColumns"] = "Header CSV thiếu cột mục tiêu: {0}",
                    ["CsvNoValidData"] = "CSV không có dòng dữ liệu hợp lệ, không lấy được giá trị tương ứng",
                    ["GetCsvDataSuccess"] = "Đã lấy được giá trị: Kiểm tra mã QR: {0} Tổng độ dài mã QR: {1} Nội dung kiểm soát mã QR: {2}",
                    ["CsvReadError"] = "Thiếu CSV:{0}"
                }
            },
            {
                "繁体中文", new Dictionary<string, string>()
                {
                    ["InterlockFileNotFound"] = "錯誤：未找到Interlock.txt檔案，請確認上傳軟體已部署！",
                    ["InterlockFileFormatError"] = "Interlock.txt內容格式錯誤，必須包含2行數據！",
                    ["UploadSoftwareNotRunning"] = "上傳軟體未開啟或未啟動執行，請確認再測試！",
                    ["UploadDataNG"] = "上傳數據NG，請檢查確認後再掃碼執行！",
                    ["InterlockStatusFormatError"] = "Interlock.txt狀態行格式錯誤，僅支援OK/NG/空！",
                    ["FileAccessFailed"] = "檔案存取失敗（被佔用）{0}",
                    ["InterlockCheckError"] = "互鎖檢查例外：{0}",
                    ["SendQrCodeSuccess"] = "設備已發送二維碼：{0}",
                    ["SendAckSignalSuccess"] = "設備已發送確認信號：1",
                    ["PollTimeoutError"] = "報警：輪詢20次未取得上傳軟體狀態，上傳程式異常！",
                    ["FileWriteFailed"] = "檔案寫入失敗：{0}",
                    ["CsvFileNotFound"] = "CSV檔案不存在，請確認,路徑{0}",
                    ["CsvNoDataRow"] = "CSV檔案無數據行（僅包含表頭或為空）",
                    ["CsvMissingColumns"] = "CSV表頭缺少目標列：{0}",
                    ["CsvNoValidData"] = "CSV無有效數據行，無法取得對應值",
                    ["GetCsvDataSuccess"] = "取得對應值：是否校驗二維碼：{0}二維碼總長：{1}二維碼管控內容：{2}",
                    ["CsvReadError"] = "缺少CSV:{0}"
                }
            }
        };
        #endregion

        #region 多语言核心方法 - 全局语言对接+文本获取
        /// <summary>
        /// 获取全局系统语言（与项目全局参数对接，统一语言源）
        /// </summary>
        /// <returns>当前系统语言（简中/英语/泰语/越语/繁体中文）</returns>
        private string GetCurrentSystemLanguage()
        {
            try
            {
                // 对接项目全局语言参数（与登录窗体、系统参数窗体保持一致）
                return Parameters.systemParam._Language;
            }
            catch
            {
                // 兜底：任何异常都返回简体中文，避免日志报错
                return "简体中文";
            }
        }

        /// <summary>
        /// 根据Key获取对应语言的日志文本（双重兜底，保证程序稳定）
        /// </summary>
        /// <param name="textKey">日志文本Key（对应多语言字典的中文Key）</param>
        /// <returns>当前语言的日志文本</returns>
        private string GetLangText(string textKey)
        {
            // 第一步：获取当前语言，兜底为简体中文
            string currentLang = GetCurrentSystemLanguage();
            if (!_interlockLangMap.ContainsKey(currentLang))
            {
                currentLang = "简体中文";
            }

            // 第二步：获取对应语言的文本，Key不存在则返回Key本身（避免空值/乱码）
            var currentLangTexts = _interlockLangMap[currentLang];
            return currentLangTexts.ContainsKey(textKey) ? currentLangTexts[textKey] : textKey;
        }
        #endregion

        /// <summary>
        /// 核心互锁检查（设备扫码前必须执行，返回true则允许扫码）
        /// 功能说明：
        /// 1. 检查Interlock.txt文件是否存在
        /// 2. 检查文件格式是否正确（至少2行）
        /// 3. 检查上传软件运行状态（通过时间戳变化判断）
        /// 4. 检查上传软件返回的状态（OK/NG/空）
        /// </summary>
        /// <returns>是否允许设备扫码测试</returns>
        public bool CheckInterlock()
        {
            try
            {
                // 1. 检查Interlock.txt文件是否存在
                if (!File.Exists(Parameters.systemParam.InterlocPath))
                {
                    Frm_主窗体.logger.Error(GetLangText("InterlockFileNotFound"), false);
                    return false;
                }

                // 2. 读取文件内容并检查格式
                // 按行读取，自动处理换行符，Trim去除首尾空格/空字符（避免状态判断出错）
                string[] lines = File.ReadAllLines(Parameters.systemParam.InterlocPath);
                if (lines.Length < 2)
                {
                    Frm_主窗体.logger.Error(GetLangText("InterlockFileFormatError"), true);
                    return false;
                }
                string currentTime = lines[0].Trim(); // 第1行：时间戳
                string uploadStatus = lines[1].Trim(); // 第2行：状态（OK/NG/空）

                // 3. 检查时间是否变化（判断上传软件是否运行）
                if (currentTime != _lastReadTime)
                {
                    // 时间变化：上传软件正常运行，重置计数
                    _lastReadTime = currentTime;
                    _unchangedTimeCount = 0;
                }
                else
                {
                    // 时间未变化：累加计数，达到5次则提示并禁止扫码
                    _unchangedTimeCount++;
                    if (_unchangedTimeCount >= MaxUnchangedCount)
                    {
                        Frm_主窗体.logger.Warning(GetLangText("UploadSoftwareNotRunning"), false);
                        return false;
                    }
                }

                // 4. 检查上传软件状态（时间检查通过后执行）
                switch (uploadStatus)
                {
                    case "NG":
                        // 状态为NG：上传数据异常，禁止扫码
                        Frm_主窗体.logger.Warning(GetLangText("UploadDataNG"), true);
                        return false;
                    case "OK":
                    case "": // 空状态：允许继续本周期/下一周期测试
                        return true;
                    default:
                        // 状态格式错误：禁止扫码
                        Frm_主窗体.logger.Error(GetLangText("InterlockStatusFormatError"), true);
                        return false;
                }
            }
            catch (IOException ex)
            {
                // 捕获文件被占用异常（上传软件/设备软件同时读写）
                Frm_主窗体.logger.Error(string.Format(GetLangText("FileAccessFailed"), ex.Message), false);
                return false;
            }
            catch (Exception ex)
            {
                // 捕获其他异常
                Frm_主窗体.logger.Error(string.Format(GetLangText("InterlockCheckError"), ex.Message), false);
                return false;
            }
        }

        /// <summary>
        /// 设备发送二维码到上传软件（写入Series_CRC.txt）
        /// 功能说明：将二维码内容写入Series_CRC.txt文件，供上传软件读取
        /// </summary>
        /// <param name="qrCode">二维码内容（单行）</param>
        public void SendQrCode(string qrCode)
        {
            // 调用通用文件写入方法，将二维码内容写入Series_CRC.txt
            WriteToFile(Parameters.systemParam.Series_CRCPath, qrCode.Trim());
            // 记录成功日志
            Frm_主窗体.logger.Success(string.Format(GetLangText("SendQrCodeSuccess"), qrCode), false);
        }

        /// <summary>
        /// 设备发送确认信号1到上传软件（写入Series_CRC.txt）
        /// 功能说明：发送确认信号"1"到上传软件，通知上传软件设备已收到状态
        /// </summary>
        public void SendAckSignal()
        {
            // 调用通用文件写入方法，将确认信号"1"写入Series_CRC.txt
            WriteToFile(Parameters.systemParam.Series_CRCPath, "1");
            // 记录成功日志
            Frm_主窗体.logger.Success(GetLangText("SendAckSignalSuccess"), false);
        }

        /// <summary>
        /// 轮询等待上传软件返回状态（OK/NG），超时则报警
        /// 规则：最多轮询20次，每次间隔0.5秒，一直空则报警
        /// 功能说明：
        /// 1. 轮询Interlock.txt文件，等待上传软件返回状态
        /// 2. 若收到OK或NG状态，直接返回
        /// 3. 若超过20次轮询仍未收到有效状态，抛出超时异常
        /// </summary>
        /// <returns>上传软件返回的状态（OK/NG）</returns>
        /// <exception cref="TimeoutException">轮询超时异常</exception>
        public string WaitForUploadResult()
        {
            // 轮询最多20次
            for (int i = 1; i <= MaxPollTimes; i++)
            {
                // 检查文件是否存在
                if (!File.Exists(Parameters.systemParam.InterlocPath))
                {
                    // 文件不存在，等待后继续轮询
                    Thread.Sleep(PollIntervalMs);
                    continue;
                }

                // 读取文件内容
                string[] lines = File.ReadAllLines(Parameters.systemParam.InterlocPath);
                if (lines.Length >= 2)
                {
                    // 获取状态行并去除首尾空格
                    string status = lines[1].Trim();
                    // 检查是否为有效状态
                    if (status == "OK" || status == "NG")
                    {
                        return status; // 读到有效状态，直接返回
                    }
                }

                // 状态为空，继续轮询
                Thread.Sleep(PollIntervalMs);
            }

            // 超过20次仍为空，抛出超时报警
            throw new TimeoutException(GetLangText("PollTimeoutError"));
        }

        /// <summary>
        /// 通用文件写入方法（覆盖写入，确保单行内容）
        /// </summary>
        private void WriteToFile(string path, string content)
        {
            try
            {
                // 确保目录存在（避免路径不存在报错）
                string directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                // 覆盖写入，确保文件只有一行内容
                File.WriteAllText(path, content.Trim());
            }
            catch (Exception ex)
            {
                Frm_主窗体.logger.Error(string.Format(GetLangText("FileWriteFailed"), ex.Message), true);
                throw;
            }
        }

        /// <summary>
        /// 核心方法：读取CSV文件，按英文表头提取目标列，返回DataTable
        /// </summary>
        /// <param name="filePath">CSV文件路径</param>
        /// <returns>包含目标列的DataTable</returns>
        public static bool ReadCsvAndExtractColumns(string filePath)
        {
            // 注意：静态方法需实例化多语言对象（保证多语言生效）
            var interlockManager = new InterlockManager();
            if (!File.Exists(filePath))
            {
                Frm_主窗体.logger.Error(string.Format(interlockManager.GetLangText("CsvFileNotFound"), filePath), true);
                return false;
            }
            try
            {
                // 1. 初始化DataTable，设置列名（使用中文，贴合业务需求）
                DataTable dt = new DataTable();
                dt.Columns.Add("是否校验二维码", typeof(string));
                dt.Columns.Add("二维码总长", typeof(string));
                dt.Columns.Add("二维码管控内容", typeof(string));
                dt.Columns.Add("二维码管控内容长度", typeof(string));
                dt.Columns.Add("二维码偏移量", typeof(string));

                // 2. 读取CSV所有行（按UTF-8编码，若CSV是其他编码，可改为Encoding.Default/GB2312）
                string[] allLines = File.ReadAllLines(filePath, System.Text.Encoding.UTF8);
                if (allLines.Length <= 1)
                {
                    Frm_主窗体.logger.Error(interlockManager.GetLangText("CsvNoDataRow"), true);
                    return false;
                }

                // 3. 解析表头行，获取目标列的索引（按英文列名匹配，核心：避免列顺序变化导致错误）
                string headerLine = allLines[0];
                string[] headerColumns = SplitCsvLine(headerLine); // 分割表头列（兼容简单逗号分隔）
                                                                   // 存储目标列的索引：key=英文列名，value=列索引
                Dictionary<string, int> targetColumnIndexes = new Dictionary<string, int>()
                {
                    { "Verify_Serial_No", -1 },
                    { "SN_Length", -1 },
                    { "PN_Ctl_String", -1 },
                    { "Ctl_Str_Length", -1 },
                    { "Ctl_Str_Offset", -1 }
                };
                // 遍历表头，匹配目标列的索引
                for (int i = 0; i < headerColumns.Length; i++)
                {
                    string colName = headerColumns[i].Trim(); // 去除首尾空格，避免匹配失败
                    if (targetColumnIndexes.ContainsKey(colName))
                    {
                        targetColumnIndexes[colName] = i;
                    }
                }

                // 4. 检查目标列是否全部存在
                var missingColumns = targetColumnIndexes.Where(kv => kv.Value == -1).Select(kv => kv.Key).ToList();
                if (missingColumns.Count > 0)
                {
                    Frm_主窗体.logger.Error(string.Format(interlockManager.GetLangText("CsvMissingColumns"), 
                        string.Join("、", missingColumns)), true);
                    return false;
                }

                // 5. 解析数据行（从第2行开始，跳过表头）
                for (int lineIndex = 1; lineIndex < allLines.Length; lineIndex++)
                {
                    string dataLine = allLines[lineIndex].Trim();
                    if (string.IsNullOrEmpty(dataLine)) continue; // 跳过空行

                    // 分割数据列
                    string[] dataColumns = SplitCsvLine(dataLine);
                    // 创建DataRow，按顺序填充目标列数据
                    DataRow dr = dt.NewRow();
                    dr["是否校验二维码"] = GetCsvCellValue(dataColumns, targetColumnIndexes["Verify_Serial_No"]);
                    dr["二维码总长"] = GetCsvCellValue(dataColumns, targetColumnIndexes["SN_Length"]);
                    dr["二维码管控内容"] = GetCsvCellValue(dataColumns, targetColumnIndexes["PN_Ctl_String"]);
                    dr["二维码管控内容长度"] = GetCsvCellValue(dataColumns, targetColumnIndexes["Ctl_Str_Length"]);
                    dr["二维码偏移量"] = GetCsvCellValue(dataColumns, targetColumnIndexes["Ctl_Str_Offset"]);

                    dt.Rows.Add(dr);
                }

                if (dt.Rows.Count > 0)
                {
                    // 2. 获取第一行数据（行索引从0开始，单行数据直接取0）
                    DataRow firstRow = dt.Rows[0];

                    // 3. 按中文列名获取对应值，转string（核心操作）
                    string verifySerialNo = firstRow["是否校验二维码"].ToString().Trim(); // 是否校验二维码
                    string snLength = firstRow["二维码总长"].ToString().Trim();         // 二维码总长
                    string pnCtlStr = firstRow["二维码管控内容"].ToString().Trim();     // 二维码管控内容
                    string ctlStrLength = firstRow["二维码管控内容长度"].ToString().Trim(); // 管控内容长度
                    string ctlStrOffset = firstRow["二维码偏移量"].ToString().Trim();   // 偏移量

                    Parameters.detectParams._CodeJudgeEnabled = verifySerialNo == "1" ? true : false;
                    Parameters.detectParams._CodeLength = Convert.ToInt16(snLength);
                    Parameters.detectParams._CodeJudgeString = pnCtlStr;
                    Parameters.detectParams._CodeJudgeLength = Convert.ToInt16(ctlStrLength);
                    Parameters.detectParams._CodeJudgeOffset = Convert.ToInt16(ctlStrOffset);

                    // 4. 可选：将数值型列转换为int（需做异常处理，防止非数字值）
                    int snLengthInt = 0;
                    if (int.TryParse(snLength, out snLengthInt))
                    {
                        // 转换成功，可用snLengthInt进行数值操作
                    }

                    // 5. 测试：输出获取到的对应值（也可赋值给窗体控件、存入变量等）
                    Frm_主窗体.logger.Success(string.Format(interlockManager.GetLangText("GetCsvDataSuccess"),
                        verifySerialNo, snLength, pnCtlStr), false);
                }
                else
                {
                    Frm_主窗体.logger.Error(interlockManager.GetLangText("CsvNoValidData"), true);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Frm_主窗体.logger.Error(string.Format(interlockManager.GetLangText("CsvReadError"), ex.Message), true);
                return false;
            }
        }

        /// <summary>
        /// 辅助方法：分割CSV行（兼容简单逗号分隔，无嵌套引号的情况，适配你的CSV格式）
        /// </summary>
        /// <param name="line">CSV行内容</param>
        /// <returns>分割后的列数组</returns>
        private static string[] SplitCsvLine(string line)
        {
            // 基础分割：按逗号分隔，若需要兼容带引号的CSV（如"a,b",c），可替换为更复杂的解析逻辑
            return line.Split(new[] { ',' }, StringSplitOptions.None);
        }
        /// <summary>
        /// 辅助方法：获取CSV单元格值（防止索引越界）
        /// </summary>
        /// <param name="columns">行的列数组</param>
        /// <param name="index">列索引</param>
        /// <returns>单元格值（索引越界则返回空）</returns>
        private static string GetCsvCellValue(string[] columns, int index)
        {
            return index >= 0 && index < columns.Length ? columns[index].Trim() : string.Empty;
        }
    }
}