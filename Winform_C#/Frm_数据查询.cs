using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 昆山曼赫电子科技
{
    public partial class Frm_数据查询 : Form
    {
        string targetFolder = Parameters.communication.CSVSavePath;

        // 定义语言切换方法（核心新增）
        private void UpdateUILanguage()
        {
            switch (Parameters.systemParam._Language)
            {
                case "简体中文":
                    SetUIControlsText_CN();
                    break;
                case "英语":
                    SetUIControlsText_EN();
                    break;
                case "泰语":
                    SetUIControlsText_TH();
                    break;
                case "越语":
                    SetUIControlsText_VN();
                    break;
                case "繁体中文":
                    SetUIControlsText_TW();
                    break;
            }
        }

        // 简体中文
        private void SetUIControlsText_CN()
        {
            // 窗体标题
            this.Text = "数据查询";
            // 按钮/标签
            数据查询.Text = "查询";
            label1.Text = "SN";
            label2.Text = "查询型号";
            开始时间.Text = "开始时间";
            结束时间.Text = "结束时间";
            checkBox1.Text = checkBox1.Checked ? "SN精准匹配" : "SN模糊匹配";
            // DataGridView列头
            Column1.HeaderText = "序号";
            Column2.HeaderText = "时间";
            Column3.HeaderText = "配置名";
            Column4.HeaderText = "SN";
            Column5.HeaderText = "检测结果";
            Column6.HeaderText = "平面度结果";
            Column7.HeaderText = "高度均值结果";
            Column8.HeaderText = "同心度结果";
            Column9.HeaderText = "位置度结果";
            Column10.HeaderText = "平面度均值";
            Column11.HeaderText = "高度均值";
            Column12.HeaderText = "同心度值";
        }

        // 英文
        private void SetUIControlsText_EN()
        {
            // 窗体标题
            this.Text = "Data Query";
            // 按钮/标签
            数据查询.Text = "Search";
            label1.Text = "SN";
            label2.Text = "Query Model";
            开始时间.Text = "Start Time";
            结束时间.Text = "End Time";
            checkBox1.Text = checkBox1.Checked ? "SN Exact Match" : "SN Fuzzy Match";
            // DataGridView列头
            Column1.HeaderText = "Sequence No.";
            Column2.HeaderText = "Time";
            Column3.HeaderText = "Config Name";
            Column4.HeaderText = "SN";
            Column5.HeaderText = "Test Result";
            Column6.HeaderText = "Flatness Result";
            Column7.HeaderText = "Height Avg Result";
            Column8.HeaderText = "Concentricity Result";
            Column9.HeaderText = "Position Accuracy Result";
            Column10.HeaderText = "Flatness Average";
            Column11.HeaderText = "Height Average";
            Column12.HeaderText = "Concentricity Value";
        }

        // 泰语
        private void SetUIControlsText_TH()
        {
            // 窗体标题
            this.Text = "การค้นหาข้อมูล";
            // 按钮/标签
            数据查询.Text = "ค้นหา";
            label1.Text = "SN";
            label2.Text = "ค้นหาโมเดล";
            开始时间.Text = "เวลาเริ่มต้น";
            结束时间.Text = "เวลาสิ้นสุด";
            checkBox1.Text = checkBox1.Checked ? "SN ตรงกันแน่นอน" : "SN ค้นหาซับซ้อน";
            // DataGridView列头
            Column1.HeaderText = "ลำดับที่";
            Column2.HeaderText = "เวลา";
            Column3.HeaderText = "ชื่อการกำหนดค่า";
            Column4.HeaderText = "SN";
            Column5.HeaderText = "ผลการทดสอบ";
            Column6.HeaderText = "ผลการวัดความราบ";
            Column7.HeaderText = "ผลค่าเฉลี่ยความสูง";
            Column8.HeaderText = "ผลการวัดความกลมกลืน";
            Column9.HeaderText = "ผลความแม่นยำตำแหน่ง";
            Column10.HeaderText = "ค่าเฉลี่ยความราบ";
            Column11.HeaderText = "ค่าเฉลี่ยความสูง";
            Column12.HeaderText = "ค่าความกลมกลืน";
        }

        // 越语
        private void SetUIControlsText_VN()
        {
            // 窗体标题
            this.Text = "Truy vấn Dữ liệu";
            // 按钮/标签
            数据查询.Text = "Tìm kiếm";
            label1.Text = "SN";
            label2.Text = "Truy vấn Mô hình";
            开始时间.Text = "Thời gian Bắt đầu";
            结束时间.Text = "Thời gian Kết thúc";
            checkBox1.Text = checkBox1.Checked ? "SN Khớp Chính xác" : "SN Khớp Mờ";
            // DataGridView列头
            Column1.HeaderText = "STT";
            Column2.HeaderText = "Thời gian";
            Column3.HeaderText = "Tên Cấu hình";
            Column4.HeaderText = "SN";
            Column5.HeaderText = "Kết quả Kiểm tra";
            Column6.HeaderText = "Kết quả Độ phẳng";
            Column7.HeaderText = "Kết quả Trung bình Chiều cao";
            Column8.HeaderText = "Kết quả Độ đồng tâm";
            Column9.HeaderText = "Kết quả Độ chính xác Vị trí";
            Column10.HeaderText = "Trung bình Độ phẳng";
            Column11.HeaderText = "Trung bình Chiều cao";
            Column12.HeaderText = "Giá trị Độ đồng tâm";
        }

        // 繁体中文
        private void SetUIControlsText_TW()
        {
            // 窗体标题
            this.Text = "數據查詢";
            // 按钮/标签
            数据查询.Text = "查詢";
            label1.Text = "SN";
            label2.Text = "查詢型號";
            开始时间.Text = "開始時間";
            结束时间.Text = "結束時間";
            checkBox1.Text = checkBox1.Checked ? "SN精準匹配" : "SN模糊匹配";
            // DataGridView列头
            Column1.HeaderText = "序號";
            Column2.HeaderText = "時間";
            Column3.HeaderText = "配置名";
            Column4.HeaderText = "SN";
            Column5.HeaderText = "檢測結果";
            Column6.HeaderText = "平面度結果";
            Column7.HeaderText = "高度均值結果";
            Column8.HeaderText = "同心度結果";
            Column9.HeaderText = "位置度結果";
            Column10.HeaderText = "平面度均值";
            Column11.HeaderText = "高度均值";
            Column12.HeaderText = "同心度值";
        }

        public Frm_数据查询()
        {
            InitializeComponent();
            Frm_主窗体.SerialDataReceived += OnParentDataReceived;
            dateTimePicker1.Value = DateTime.Now;

            // 获取文件夹下所有.db文件名称（不包含子文件夹）
            List<string> dbFiles = GetAllDbFileNames(targetFolder);
            foreach (var dbFile in dbFiles)
            {
                comboBox1.Items.Add(dbFile);
            }
            if (dbFiles.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }

            // 初始化时加载对应语言（核心新增）
            UpdateUILanguage();
        }

        /// <summary>
        /// 获取指定文件夹下所有.db文件的名称（包含扩展名）
        /// </summary>
        /// <param name="folderPath">目标文件夹路径</param>
        /// <param name="includeSubdirectories">是否包含子文件夹中的.db文件（默认不包含）</param>
        /// <returns>.db文件名称列表（如：["data1.db", "test.db"]）</returns>
        public static List<string> GetAllDbFileNames(string folderPath, bool includeSubdirectories = false)
        {
            var dbFileNames = new List<string>();

            try
            {
                // 检查文件夹是否存在
                if (!Directory.Exists(folderPath))
                {
                    Frm_主窗体.logger.Warning($"错误：文件夹不存在 - {folderPath}", false);
                    return dbFileNames;
                }

                // 搜索选项：是否包含子文件夹
                SearchOption searchOption = includeSubdirectories
                    ? SearchOption.AllDirectories
                    : SearchOption.TopDirectoryOnly;

                // 获取所有.db文件的完整路径（搜索模式：*.db，不区分大小写）
                string[] dbFilePaths = Directory.GetFiles(folderPath, "*.db", searchOption);

                // 提取文件名（仅保留文件名+扩展名，去掉路径）
                foreach (string filePath in dbFilePaths)
                {
                    string fileName = Path.GetFileName(filePath); // 例如：从"D:\test\data.db"中提取"data.db"
                    dbFileNames.Add(fileName);
                }
            }
            catch (Exception ex)
            {
                Frm_主窗体.logger.Error($"获取.db文件失败：{ex.Message}", false);
            }

            return dbFileNames;
        }

        private void OnParentDataReceived(object sender, string data)
        {
            // 在UI线程上更新数据
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(UpdateChildUI), data);
            }
            else
            {
                UpdateChildUI(data);
            }
        }

        private void UpdateChildUI(string data)
        {
            // 更新子窗体的UI
            txtReceivedData1.Text = data;
            // 其他处理...
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value <= dateTimePicker2.Value.AddDays(-7))
            {
                // 提示信息
                string msg = string.Empty;
                switch (Parameters.systemParam._Language)
                {
                    case "英语":
                        msg = "Query span only supports 7 days, please check the query start time";
                        break;
                    case "泰语":
                        msg = "ช่วงเวลาการค้นหาเฉพาะ 7 วัน กรุณาตรวจสอบเวลาเริ่มต้นการค้นหา";
                        break;
                    case "越语":
                        msg = "Khoảng truy vấn chỉ hỗ trợ 7 ngày, vui lòng kiểm tra thời gian bắt đầu truy vấn";
                        break;
                    case "繁体中文":
                        msg = "查詢跨度只支援7天，請檢查查詢起始時間";
                        break;
                    default:
                        msg = "查询跨度只支持7天，请检查查询起始时间";
                        break;
                }

                // 标题
                string title = string.Empty;
                switch (Parameters.systemParam._Language)
                {
                    case "英语":
                        title = "Prompt";
                        break;
                    case "泰语":
                        title = "ข้อความแจ้ง";
                        break;
                    case "越语":
                        title = "Thông báo";
                        break;
                    case "繁体中文":
                        title = "提示";
                        break;
                    default:
                        title = "提示";
                        break;
                }

                MessageBox.Show(msg, title);
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value <= dateTimePicker2.Value.AddDays(-7))
            {
                // 提示信息
                string msg = string.Empty;
                switch (Parameters.systemParam._Language)
                {
                    case "英语":
                        msg = "Query span only supports 7 days, please check the query start time";
                        break;
                    case "泰语":
                        msg = "ช่วงเวลาการค้นหาเฉพาะ 7 วัน กรุณาตรวจสอบเวลาเริ่มต้นการค้นหา";
                        break;
                    case "越语":
                        msg = "Khoảng truy vấn chỉ hỗ trợ 7 ngày, vui lòng kiểm tra thời gian bắt đầu truy vấn";
                        break;
                    case "繁体中文":
                        msg = "查詢跨度只支援7天，請檢查查詢起始時間";
                        break;
                    default:
                        msg = "查询跨度只支持7天，请检查查询起始时间";
                        break;
                }

                // 标题
                string title = string.Empty;
                switch (Parameters.systemParam._Language)
                {
                    case "英语":
                        title = "Prompt";
                        break;
                    case "泰语":
                        title = "ข้อความแจ้ง";
                        break;
                    case "越语":
                        title = "Thông báo";
                        break;
                    case "繁体中文":
                        title = "提示";
                        break;
                    default:
                        title = "提示";
                        break;
                }

                MessageBox.Show(msg, title);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReceivedData1.Text))
            {
                // 多语言提示框（兼容C# 7.3）
                string msg = string.Empty;
                // 传统switch语句替代switch表达式
                switch (Parameters.systemParam._Language)
                {
                    case "英语":
                        msg = "Please enter SN to query";
                        break;
                    case "泰语":
                        msg = "กรุณากรอก SN เพื่อค้นหา";
                        break;
                    case "越语":
                        msg = "Vui lòng nhập SN để truy vấn";
                        break;
                    case "繁体中文":
                        msg = "請輸入SN進行查詢";
                        break;
                    default: // 对应原代码的 _ => 兜底逻辑
                        msg = "请输入SN进行查询";
                        break;
                }

                string title = string.Empty;
                switch (Parameters.systemParam._Language)
                {
                    case "英语":
                        title = "Prompt";
                        break;
                    case "泰语":
                        title = "ข้อความแจ้ง";
                        break;
                    case "越语":
                        title = "Thông báo";
                        break;
                    case "繁体中文":
                        title = "提示";
                        break;
                    default:
                        title = "提示";
                        break;
                }

                MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            dataGridView1.Rows.Clear();
            string dbPath = Path.Combine(Parameters.communication.CSVSavePath, comboBox1.Text);
            // 查询指定SN在时间范围内的数据
            using (var dbLogger = new SqliteDataLogger(dbPath))
            {
                string startTime = DateTime.Today.AddDays(-7).ToString("yyyy-MM-dd HH:mm:ss");
                string endTime = DateTime.Today.ToString("yyyy-MM-dd HH:mm:ss");
                var results = dbLogger.QueryByProductAndSn(checkBox1.Checked, dbPath, txtReceivedData1.Text);
                if (results.Count > 0)
                {
                    foreach (var result in results)
                    {
                        dataGridView1.Rows.Add(result.sequenceNumber, result.TestTime, result.ProductCode, result.Barcode, result.TestResult, result.TestFlatnessResult, result.TestHeightsResult, result.TestConcentricityResult, result.TestPosizationResult, result.FlatnessAverage, result.HeightsAverage, result.Concentricity);
                    }
                }
            }
        }

        private void dataSearch_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 窗体关闭时取消订阅事件，避免内存泄漏
            Frm_主窗体.SerialDataReceived -= OnParentDataReceived;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // 复选框文本随语言和勾选状态动态更新（核心新增）
            UpdateUILanguage();
        }

        // 新增：监听语言变更事件（如果主窗体有语言切换事件，可添加此方法）
        public void OnLanguageChanged()
        {
            UpdateUILanguage();
        }
    }
}