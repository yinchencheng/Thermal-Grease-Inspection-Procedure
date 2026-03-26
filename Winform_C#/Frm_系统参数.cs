using LjdSampleWrapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LjdCSSampleApp
{
    public partial class Frm_系统参数 : Form
    {
        public Frm_系统参数()
        {
            InitializeComponent();
        }

        #region 核心：多语言文本获取工具方法（统一管理多语言文本）
        /// <summary>
        /// 获取多语言文本（统一入口，便于维护）
        /// </summary>
        /// <param name="textKey">文本标识</param>
        /// <returns>对应语言的文本</returns>
        private string GetLangText(string textKey)
        {
            switch (Parameters.systemParam._Language)
            {
                case "英语":
                    // 替换递归模式为传统switch
                    switch (textKey)
                    {
                        case "SaveSuccess": return "Save successfully!";
                        case "SaveFailed": return "Save failed: {0}";
                        case "ReadSuccess": return "Read successfully!";
                        case "ReadFailed": return "Read failed: {0}";
                        case "PlcNotConnected": return "PLC not connected or MES EAP sync not enabled";
                        case "FileOperationFailed": return "File operation failed: {0}";
                        case "UnknownError": return "Unknown error: {0}";
                        case "ConfirmSaveConfig": return "Do you want to save the configuration file?";
                        case "ConfirmSaveTitle": return "Save Prompt";
                        case "ConfirmSwitchFolder": return "Are you sure to switch to this folder?";
                        case "ConfirmSwitchTitle": return "Folder Switch Confirmation";
                        case "ParamModifyStart": return "(-----------------------System Parameter Modify:{0}-----------------------)";
                        case "ParamSaveLine": return "----------------------------------System Parameter Saved----------------------------------";
                        case "FolderSwitch": return "Manual Recipe Switch:{0}->{1}";
                        case "ProjectFileModify": return "Project File";
                        case "PhotoPointXModify": return "Photo Point X{0}";
                        case "PhotoPointYModify": return "Photo Point Y{0}";
                        case "PhotoPointZModify": return "Photo Point Z{0}";
                        case "ReadCodePointXModify": return "Read Code Point X";
                        case "ReadCodePointYModify": return "Read Code Point Y";
                        case "ReadCodePointZModify": return "Read Code Point Z";
                        case "CameraStandbyPointXModify": return "Camera Standby Point X";
                        case "CameraStandbyPointYModify": return "Camera Standby Point Y";
                        case "CameraStandbyPointZModify": return "Camera Standby Point Z";
                        case "SelectFolderDesc": return "Select Folder";
                        case "SuccessTitle": return "Success";
                        case "ErrorTitle": return "Error";
                        case "WarningTitle": return "Prompt";
                        default: return textKey;
                    }
                case "泰语":
                    switch (textKey)
                    {
                        case "SaveSuccess": return "บันทึกสำเร็จ!";
                        case "SaveFailed": return "บันทึกล้มเหลว: {0}";
                        case "ReadSuccess": return "อ่านสำเร็จ!";
                        case "ReadFailed": return "อ่านล้มเหลว: {0}";
                        case "PlcNotConnected": return "PLC ไม่ได้เชื่อมต่อหรือซิงค์ MES EAP ไม่ได้เปิดใช้งาน";
                        case "FileOperationFailed": return "การดำเนินการกับไฟล์ล้มเหลว: {0}";
                        case "UnknownError": return "ข้อผิดพลาดที่ไม่รู้จัก: {0}";
                        case "ConfirmSaveConfig": return "คุณต้องการบันทึกไฟล์การกำหนดค่าไหม?";
                        case "ConfirmSaveTitle": return "ข้อความแจ้งบันทึก";
                        case "ConfirmSwitchFolder": return "คุณแน่ใจที่จะสลับไปยังโฟลเดอร์นี้หรือไม่?";
                        case "ConfirmSwitchTitle": return "การยืนยันการสลับโฟลเดอร์";
                        case "ParamModifyStart": return "(-----------------------การแก้ไขพารามิเตอร์ระบบ:{0}-----------------------)";
                        case "ParamSaveLine": return "----------------------------------พารามิเตอร์ระบบถูกบันทึก----------------------------------";
                        case "FolderSwitch": return "การสลับสูตรด้วยตนเอง:{0}->{1}";
                        case "ProjectFileModify": return "ไฟล์โครงการ";
                        case "PhotoPointXModify": return "จุดถ่ายภาพ X{0}";
                        case "PhotoPointYModify": return "จุดถ่ายภาพ Y{0}";
                        case "PhotoPointZModify": return "จุดถ่ายภาพ Z{0}";
                        case "ReadCodePointXModify": return "จุดอ่านโค้ด X";
                        case "ReadCodePointYModify": return "จุดอ่านโค้ด Y";
                        case "ReadCodePointZModify": return "จุดอ่านโค้ด Z";
                        case "CameraStandbyPointXModify": return "จุดรอคอยกล้อง X";
                        case "CameraStandbyPointYModify": return "จุดรอคอยกล้อง Y";
                        case "CameraStandbyPointZModify": return "จุดรอคอยกล้อง Z";
                        case "SelectFolderDesc": return "เลือกโฟลเดอร์";
                        case "SuccessTitle": return "สำเร็จ";
                        case "ErrorTitle": return "ข้อผิดพลาด";
                        case "WarningTitle": return "ข้อความแจ้ง";
                        default: return textKey;
                    }
                // 其他语言（越语/繁体中文/简体中文）按同样方式替换
                case "越语":
                    switch (textKey)
                    {
                        // 对应越语文本，格式同上
                        case "SaveSuccess": return "Lưu thành công!";
                        case "SaveFailed": return "Lưu thất bại: {0}";
                        // ... 所有越语文本
                        default: return textKey;
                    }
                case "繁体中文":
                    switch (textKey)
                    {
                        // 对应繁体中文文本
                        case "SaveSuccess": return "儲存成功!";
                        case "SaveFailed": return "儲存失敗: {0}";
                        // ... 所有繁体中文本
                        default: return textKey;
                    }
                default: // 简体中文
                    switch (textKey)
                    {
                        case "SaveSuccess": return "保存成功!";
                        case "SaveFailed": return "保存失败：{0}";
                        case "ReadSuccess": return "读取成功!";
                        case "ReadFailed": return "读取失败：{0}";
                        case "PlcNotConnected": return "PLC未连接或MES EAP同步未启用";
                        case "FileOperationFailed": return "文件操作失败：{0}";
                        case "UnknownError": return "未知错误：{0}";
                        case "ConfirmSaveConfig": return "是否保存配置文件？";
                        case "ConfirmSaveTitle": return "保存提示";
                        case "ConfirmSwitchFolder": return "是否确定切换至该文件夹？";
                        case "ConfirmSwitchTitle": return "文件夹切换确认";
                        case "ParamModifyStart": return "(-----------------------系统参数修改:{0}-----------------------)";
                        case "ParamSaveLine": return "----------------------------------系统参数保存----------------------------------";
                        case "FolderSwitch": return "手动配方切换:{0}->{1}";
                        case "ProjectFileModify": return "项目文件";
                        case "PhotoPointXModify": return "拍照点位X{0}";
                        case "PhotoPointYModify": return "拍照点位Y{0}";
                        case "PhotoPointZModify": return "拍照点位Z{0}";
                        case "ReadCodePointXModify": return "读码点位X";
                        case "ReadCodePointYModify": return "读码点位Y";
                        case "ReadCodePointZModify": return "读码点位Z";
                        case "CameraStandbyPointXModify": return "相机待机点位X";
                        case "CameraStandbyPointYModify": return "相机待机点位Y";
                        case "CameraStandbyPointZModify": return "相机待机点位Z";
                        case "SelectFolderDesc": return "请选择文件夹";
                        case "SuccessTitle": return "成功";
                        case "ErrorTitle": return "错误";
                        case "WarningTitle": return "提示";
                        default: return textKey;
                    }
            }
        }
        #endregion

        #region 核心：多语言切换方法（兼容C#7.3）
        /// <summary>
        /// 根据系统参数切换界面语言
        /// </summary>
        private void UpdateUILanguage()
        {
            // 替换switch表达式为传统switch语句
            switch (Parameters.systemParam._Language)
            {
                case "简体中文":
                    SetUIControls_CN();
                    break;
                case "英语":
                    SetUIControls_EN();
                    break;
                case "泰语":
                    SetUIControls_TH();
                    break;
                case "越语":
                    SetUIControls_VN();
                    break;
                case "繁体中文":
                    SetUIControls_TW();
                    break;
                default:
                    SetUIControls_CN();
                    break;
            }

            // 更新触发点位下拉框文本
            UpdateTriggerPointComboBox();
        }

        /// <summary>
        /// 更新触发点位下拉框文本（随语言变化，兼容C#7.3）
        /// </summary>
        private void UpdateTriggerPointComboBox()
        {
            int selectedIndex = comboBox1.SelectedIndex;
            comboBox1.Items.Clear();

            // 替换switch表达式为传统switch语句
            string prefix = string.Empty;
            switch (Parameters.systemParam._Language)
            {
                case "英语":
                    prefix = "Trigger Point ";
                    break;
                case "泰语":
                    prefix = "จุดกระตุ้น ";
                    break;
                case "越语":
                    prefix = "Điểm Kích hoạt ";
                    break;
                case "繁体中文":
                    prefix = "觸發點位 ";
                    break;
                default:
                    prefix = "触发点位 ";
                    break;
            }

            for (int i = 0; i < Parameters.detectParams.m拍照次数; i++)
            {
                comboBox1.Items.Add(prefix + (i + 1).ToString());
            }

            if (selectedIndex >= 0 && selectedIndex < comboBox1.Items.Count)
            {
                comboBox1.SelectedIndex = selectedIndex;
            }
            else if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// 简体中文
        /// </summary>
        private void SetUIControls_CN()
        {
            // 窗体标题
            this.Text = "系统参数设置";
            // 按钮文本
            btn保存.Text = "保存";
            btn_Run.Text = "方案切换将在本界面关闭时重载编译";
            btn切换方案.Text = "切换检测配置";
            button3.Text = "切换MES厂商";
            button4.Text = "读取";
            // 标签文本
            label1.Text = "项目名称";
            label2.Text = "检测配置";
            label6.Text = "PLC地址";
            label12.Text = "相机地址";
            label10.Text = "读码器串口号";
            label13.Text = "扫码枪串口号";
            label4.Text = "触发次数";
            label18.Text = "相机待机点";
            label14.Text = "MES厂商名";
            label19.Text = "样品SN";
            ImageSaveDays.Text = "存图时长/天";
            // 复选框文本
            cb_ReCompile.Text = "PLC配方同步";
            checkBox1.Text = "首地址从零开始";
            checkBox2.Text = "读码器启用";
            // 坐标标签
            label3.Text = "X";
            label5.Text = "Y";
            label7.Text = "Z";
            label8.Text = "Z";
            label9.Text = "Y";
            label11.Text = "X";
            label15.Text = "Z";
            label16.Text = "Y";
            label17.Text = "X";
        }

        /// <summary>
        /// 英文
        /// </summary>
        private void SetUIControls_EN()
        {
            // 窗体标题
            this.Text = "System Parameter Settings";
            // 按钮文本
            btn保存.Text = "Save";
            btn_Run.Text = "Scheme switch will reload and recompile when this interface is closed";
            btn切换方案.Text = "Switch Detection Configuration";
            button3.Text = "Switch MES Vendor";
            button4.Text = "Read";
            // 标签文本
            label1.Text = "Project Name";
            label2.Text = "Detection Configuration";
            label6.Text = "PLC IP Address";
            label12.Text = "Camera Address";
            label10.Text = "Barcode Reader COM Port";
            label13.Text = "Scanner COM Port";
            label4.Text = "Trigger Count";
            label18.Text = "Camera StandBy Point";
            label14.Text = "MES Vendor Name";
            label19.Text = "Sample SN";
            ImageSaveDays.Text = "Image Save Duration/Days";
            // 复选框文本
            cb_ReCompile.Text = "PLC Recipe Sync";
            checkBox1.Text = "Start Address from Zero";
            checkBox2.Text = "Enable Barcode Reader";

            // 坐标标签（保持不变）
            label3.Text = "X";
            label5.Text = "Y";
            label7.Text = "Z";
            label8.Text = "Z";
            label9.Text = "Y";
            label11.Text = "X";
            label15.Text = "Z";
            label16.Text = "Y";
            label17.Text = "X";
        }

        /// <summary>
        /// 泰语
        /// </summary>
        private void SetUIControls_TH()
        {
            // 窗体标题
            this.Text = "การตั้งค่าพารามิเตอร์ระบบ";
            // 按钮文本
            btn保存.Text = "บันทึก";
            btn_Run.Text = "การสลับโครงการจะโหลดและคอมไพล์ใหม่เมื่อปิดอินเทอร์เฟซนี้";
            btn切换方案.Text = "สลับการกำหนดค่าการตรวจจับ";
            button3.Text = "สลับผู้ผลิต MES";
            button4.Text = "อ่าน";
            // 标签文本
            label1.Text = "ชื่อโครงการ";
            label2.Text = "การกำหนดค่าการตรวจจับ";
            label6.Text = "ที่อยู่ PLC";
            label12.Text = "ที่อยู่กล้อง";
            label10.Text = "พอร์ต COM เครื่องอ่านบาร์โค้ด";
            label13.Text = "พอร์ต COM เครื่องสแกน";
            label4.Text = "จำนวนการกระตุ้น";
            label18.Text = "จุดรอคอยกล้อง";
            label14.Text = "ชื่อผู้ผลิต MES";
            label19.Text = "SN ตัวอย่าง";
            ImageSaveDays.Text = "ระยะเวลารักษารูป/วัน";
            // 复选框文本
            cb_ReCompile.Text = "ซิงค์สูตร PLC";
            checkBox1.Text = "เริ่มที่อยู่จากศูนย์";
            checkBox2.Text = "เปิดใช้งานเครื่องอ่านบาร์โค้ด";

            // 坐标标签（保持不变）
            label3.Text = "X";
            label5.Text = "Y";
            label7.Text = "Z";
            label8.Text = "Z";
            label9.Text = "Y";
            label11.Text = "X";
            label15.Text = "Z";
            label16.Text = "Y";
            label17.Text = "X";
        }

        /// <summary>
        /// 越语
        /// </summary>
        private void SetUIControls_VN()
        {
            // 窗体标题
            this.Text = "Cài đặt Tham số Hệ thống";
            // 按钮文本
            btn保存.Text = "Lưu";
            btn_Run.Text = "Quy trình chuyển đổi sẽ tải lại và biên dịch khi giao diện này đóng";
            btn切换方案.Text = "Chuyển Đổi Cấu hình Kiểm tra";
            button3.Text = "Chuyển Đổi Nhà cung cấp MES";
            button4.Text = "Đọc";
            // 标签文本
            label1.Text = "Tên Dự án";
            label2.Text = "Cấu hình Kiểm tra";
            label6.Text = "Địa chỉ PLC";
            label12.Text = "Địa chỉ Camera";
            label10.Text = "Cổng COM Máy đọc Mã vạch";
            label13.Text = "Cổng COM Máy quét Mã";
            label4.Text = "Số Lần Kích hoạt";
            label18.Text = "Điểm Chờ Camera";
            label14.Text = "Tên Nhà cung cấp MES";
            label19.Text = "SN Mẫu";
            ImageSaveDays.Text = "Thời gian lưu ảnh/ngày";
            // 复选框文本
            cb_ReCompile.Text = "Đồng bộ Công thức PLC";
            checkBox1.Text = "Địa chỉ Bắt đầu từ Số Không";
            checkBox2.Text = "Bật Máy đọc Mã vạch";

            // 坐标标签（保持不变）
            label3.Text = "X";
            label5.Text = "Y";
            label7.Text = "Z";
            label8.Text = "Z";
            label9.Text = "Y";
            label11.Text = "X";
            label15.Text = "Z";
            label16.Text = "Y";
            label17.Text = "X";
        }

        /// <summary>
        /// 繁体中文
        /// </summary>
        private void SetUIControls_TW()
        {
            // 窗体标题
            this.Text = "系統參數設定";
            // 按钮文本
            btn保存.Text = "儲存";
            btn_Run.Text = "方案切換將在本介面關閉時重載編譯";
            btn切换方案.Text = "切換檢測配置";
            button3.Text = "切換MES廠商";
            button4.Text = "讀取";
            // 标签文本
            label1.Text = "專案名稱";
            label2.Text = "檢測配置";
            label6.Text = "PLC位址";
            label12.Text = "相機位址";
            label10.Text = "讀碼器序列埠號";
            label13.Text = "掃描槍序列埠號";
            label4.Text = "觸發次數";
            label18.Text = "相機待機點";
            label14.Text = "MES廠商名";
            label19.Text = "樣品SN";
            ImageSaveDays.Text = "存圖時長/天";
            // 复选框文本
            cb_ReCompile.Text = "PLC配方同步";
            checkBox1.Text = "首位址從零開始";
            checkBox2.Text = "讀碼器啟用";

            // 坐标标签（保持不变）
            label3.Text = "X";
            label5.Text = "Y";
            label7.Text = "Z";
            label8.Text = "Z";
            label9.Text = "Y";
            label11.Text = "X";
            label15.Text = "Z";
            label16.Text = "Y";
            label17.Text = "X";
        }
        #endregion

        #region 原有业务逻辑（全部替换为多语言文本+增加保存提示）
        private void btn_OpenSourceLicense_Click(object sender, EventArgs e)
        {
            LjdMeasureEx.ShowOpenSourceLicense();
        }

        /// <summary>
        /// 保存按钮点击（增加多语言提示+日志）
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 保存参数逻辑
                Parameters.communication.TcpClientIpAddress = tbx_LaserIPPort.Text;
                Parameters.communication.useLJSEnable = cb_UseLJS.Checked;
                Parameters.communication.PlcIpAddress = textBox1.Text;
                Parameters.communication.PlcIpPort = (int)numericUpDown1.Value;
                Parameters.systemParam._ProjectName = tbx_ProjectName.Text;
                Parameters.systemParam._ProjectFolder = tbx_ProjectFolder.Text;
                Parameters.communication.m串口号1 = textBox2.Text;
                Parameters.communication.m串口号2 = textBox3.Text;
                Parameters.systemParam._Mes厂商 = comboBox2.Text;
                Parameters.detectParams._Code样品 = textBox4.Text;
                Parameters.detectParams.m读码器启用 = checkBox2.Checked;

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

                // 序列化保存
                XMLHelper.serialize<Parameters.Communication>(Parameters.communication, "Parameters/Communication.xml");
                XMLHelper.serialize<Parameters.SystemParam>(Parameters.systemParam, "Parameters/SystemParam.xml");
                XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
                XMLHelper.serialize<Parameters.PLCParams>(Parameters.plcParams, "Parameters/PLCParams.xml");

                // 多语言保存成功提示
                MessageBox.Show(GetLangText("SaveSuccess"), GetLangText("SuccessTitle"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 多语言日志
                Frm_主窗体.logger.InfoModify(GetLangText("ParamSaveLine"));
            }
            catch (Exception ex)
            {
                // 多语言保存失败提示
                MessageBox.Show(string.Format(GetLangText("SaveFailed"), ex.Message),
                    GetLangText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 错误日志
                Frm_主窗体.logger.Error(string.Format(GetLangText("SaveFailed"), ex.Message), false);
            }
        }

        private void cb_UseLJS_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.systemParam.UseLJS = cb_UseLJS.Checked;
        }

        private void cb_UseTCP_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cb_ReCompile_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.systemParam.mesEAP同步 = cb_ReCompile.Checked;
        }

        /// <summary>
        /// 切换文件夹按钮（增加多语言确认提示）
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                // 多语言文件夹对话框标题
                folderDialog.Description = GetLangText("SelectFolderDesc");
                folderDialog.RootFolder = Environment.SpecialFolder.MyComputer;
                folderDialog.ShowNewFolderButton = true;

                DialogResult result = folderDialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(folderDialog.SelectedPath))
                {
                    // 增加多语言确认提示
                    DialogResult confirmResult = MessageBox.Show(
                        GetLangText("ConfirmSwitchFolder"),
                        GetLangText("ConfirmSwitchTitle"),
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmResult != DialogResult.Yes)
                    {
                        return; // 用户取消切换
                    }

                    string fullPath = folderDialog.SelectedPath;
                    string folderName = Path.GetFileName(fullPath);
                    Parameters.systemParam.m制单 = folderName;
                    if (string.IsNullOrWhiteSpace(folderName))
                    {
                        folderName = fullPath;
                    }

                    // 多语言日志
                    Frm_主窗体.logger.Warning(string.Format(GetLangText("FolderSwitch"),
                        Parameters.systemParam._ProjectFolder, fullPath), false);
                    Frm_主窗体.logger.InfoModify(GetLangText("ProjectFileModify"),
                        Parameters.systemParam._ProjectFolder, fullPath);

                    tbx_ProjectFolder.Text = fullPath;
                    Parameters.systemParam._ProjectFolder = fullPath;
                    Parameters.communication.productName = folderName;
                    Frm_主窗体.mChangeMode = true;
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
                    // 更新UI显示
                    if (comboBox1.SelectedIndex >= 0)
                    {
                        int index = comboBox1.SelectedIndex + 2;
                        numericUpDown6.Value = (decimal)Parameters.detectParams.m拍照点位Z[index];
                        numericUpDown7.Value = (decimal)Parameters.detectParams.m拍照点位Y[index];
                        numericUpDown8.Value = (decimal)Parameters.detectParams.m拍照点位X[index];
                    }

                    numericUpDown9.Value = (decimal)Parameters.detectParams.m拍照点位Z[0];
                    numericUpDown10.Value = (decimal)Parameters.detectParams.m拍照点位Y[0];
                    numericUpDown11.Value = (decimal)Parameters.detectParams.m拍照点位X[0];

                    numericUpDown3.Value = (decimal)Parameters.detectParams.m拍照点位X[1];
                    numericUpDown4.Value = (decimal)Parameters.detectParams.m拍照点位Y[1];
                    numericUpDown5.Value = (decimal)Parameters.detectParams.m拍照点位Z[1];

                    // 更新触发点位下拉框
                    UpdateTriggerPointComboBox();
                }
            }
        }

        /// <summary>
        /// 窗体关闭（优化多语言保存提示）
        /// </summary>
        private void 设置_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 多语言保存确认提示
            if (MessageBox.Show(GetLangText("ConfirmSaveConfig"),
                GetLangText("ConfirmSaveTitle"),
                MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (Frm_主窗体.mChangeMode == true)
                    return;
                try
                {
                    // 保存参数
                    Parameters.communication.TcpClientIpAddress = tbx_LaserIPPort.Text;
                    Parameters.communication.useLJSEnable = cb_UseLJS.Checked;
                    Parameters.communication.PlcIpAddress = textBox1.Text;
                    Parameters.communication.PlcIpPort = (int)numericUpDown1.Value;
                    Parameters.systemParam._ProjectName = tbx_ProjectName.Text;
                    Parameters.systemParam._ProjectFolder = tbx_ProjectFolder.Text;

                    // 序列化保存
                    XMLHelper.serialize<Parameters.Communication>(Parameters.communication, "Parameters/Communication.xml");
                    XMLHelper.serialize<Parameters.SystemParam>(Parameters.systemParam, "Parameters/SystemParam.xml");
                    XMLHelper.serialize<Parameters.PLCParams>(Parameters.plcParams, "Parameters/PLCParams.xml");

                    // 多语言日志
                    Frm_主窗体.logger.InfoModify(GetLangText("ParamSaveLine"));
                }
                catch (Exception ex)
                {
                    // 多语言保存失败提示
                    MessageBox.Show(string.Format(GetLangText("SaveFailed"), ex.Message),
                        GetLangText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 窗体加载（优化多语言日志）
        /// </summary>
        private void Frm_系统参数_Load(object sender, EventArgs e)
        {
            // 多语言日志
            Frm_主窗体.logger.InfoModify(string.Format(GetLangText("ParamModifyStart"), Frm_主窗体.currentUsername));
            panel1.Enabled= Frm_主窗体.currentUserRole == "管理员" || Frm_主窗体.currentUserRole == "开发员";
            cb_ReCompile.Visible = Frm_主窗体.currentUserRole == "管理员" || Frm_主窗体.currentUserRole == "开发员";
            btn切换方案.Enabled = Frm_主窗体.currentUserRole == "管理员" || Frm_主窗体.currentUserRole == "开发员" || Frm_主窗体.currentUserRole == "操作员";
            btn保存.Enabled = Frm_主窗体.currentUserRole == "管理员" || Frm_主窗体.currentUserRole == "开发员" || Frm_主窗体.currentUserRole == "操作员";
            // 加载参数
            tbx_LaserIPPort.Text = Parameters.communication.TcpClientIpAddress;
            cb_UseLJS.Checked = Parameters.communication.useLJSEnable;
            textBox1.Text = Parameters.communication.PlcIpAddress;
            numericUpDown1.Value = Parameters.communication.PlcIpPort;
            cb_ReCompile.Checked = Parameters.systemParam.mesEAP同步;
            tbx_ProjectName.Text = Parameters.systemParam._ProjectName;
            tbx_ProjectFolder.Text = Parameters.systemParam._ProjectFolder;
            checkBox2.Checked = Parameters.detectParams.m读码器启用;
            textBox2.Text = Parameters.communication.m串口号1;
            textBox3.Text = Parameters.communication.m串口号2;
            textBox4.Text = Parameters.detectParams._Code样品;
            numericUpDown2.Value = (decimal)Parameters.detectParams.m拍照次数;

            numericUpDown9.Value = (decimal)Parameters.detectParams.m拍照点位Z[0];
            numericUpDown10.Value = (decimal)Parameters.detectParams.m拍照点位Y[0];
            numericUpDown11.Value = (decimal)Parameters.detectParams.m拍照点位X[0];

            numericUpDown3.Value = (decimal)Parameters.detectParams.m拍照点位X[1];
            numericUpDown4.Value = (decimal)Parameters.detectParams.m拍照点位Y[1];
            numericUpDown5.Value = (decimal)Parameters.detectParams.m拍照点位Z[1];

            // 加载MES厂商列表
            comboBox2.Items.Add(Parameters.systemParam._Mes厂商);
            List<string> lineList = ReadOrCreateUserTxt();
            for (int i = 0; i < lineList.Count; i++)
            {
                comboBox2.Items.Add(lineList[i]);
            }
            comboBox2.Text = Parameters.systemParam._Mes厂商;

            Parameters.detectParams.m拍照次数 = (int)numericUpDown2.Value;

            // 初始化语言
            UpdateUILanguage();
        }

        /// <summary>
        /// 读取/创建MES厂商文件（优化多语言错误提示）
        /// </summary>
        private List<string> ReadOrCreateUserTxt()
        {
            List<string> lineList = new List<string>();
            string exePath = Application.StartupPath;
            string userTxtPath = Path.Combine(exePath, "MES厂商名录.txt");

            try
            {
                if (File.Exists(userTxtPath))
                {
                    string[] allLines = File.ReadAllLines(userTxtPath, Encoding.UTF8);
                    lineList = new List<string>(allLines);

                    if (lineList.Count == 0)
                    {
                        lineList.Add(Parameters.systemParam._Mes厂商);
                        File.WriteAllLines(userTxtPath, lineList, Encoding.UTF8);
                    }
                }
                else
                {
                    lineList.Add(Parameters.systemParam._Mes厂商);
                    File.WriteAllLines(userTxtPath, lineList, Encoding.UTF8);
                }

                lineList = lineList.Where(line => !string.IsNullOrWhiteSpace(line)).ToList();
            }
            catch (IOException ex)
            {
                lineList.Clear();
                // 多语言文件操作错误提示
                MessageBox.Show(string.Format(GetLangText("FileOperationFailed"), ex.Message),
                    GetLangText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lineList.Clear();
                // 多语言未知错误提示
                MessageBox.Show(string.Format(GetLangText("UnknownError"), ex.Message),
                    GetLangText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return lineList;
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m拍照次数 = (int)numericUpDown2.Value;
            // 更新触发点位下拉框
            UpdateTriggerPointComboBox();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 0)
            {
                int index = comboBox1.SelectedIndex + 2;
                if (index < Parameters.detectParams.m拍照点位X.Length)
                {
                    numericUpDown6.Value = (decimal)Parameters.detectParams.m拍照点位Z[index];
                    numericUpDown7.Value = (decimal)Parameters.detectParams.m拍照点位Y[index];
                    numericUpDown8.Value = (decimal)Parameters.detectParams.m拍照点位X[index];
                }
            }
        }

        /// <summary>
        /// 拍照点位X修改（多语言日志）
        /// </summary>
        private void numericUpDown8_ValueChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 0)
            {
                int index = comboBox1.SelectedIndex + 2;
                if (index < Parameters.detectParams.m拍照点位X.Length)
                {
                    // 多语言日志
                    Frm_主窗体.logger.InfoModify(
                        string.Format(GetLangText("PhotoPointXModify"), index),
                        Parameters.detectParams.m拍照点位X[index].ToString(),
                        numericUpDown8.Value.ToString());

                    Parameters.detectParams.m拍照点位X[index] = (double)numericUpDown8.Value;
                }
            }
        }

        /// <summary>
        /// 拍照点位Y修改（多语言日志）
        /// </summary>
        private void numericUpDown7_ValueChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 0)
            {
                int index = comboBox1.SelectedIndex + 2;
                if (index < Parameters.detectParams.m拍照点位Y.Length)
                {
                    // 多语言日志
                    Frm_主窗体.logger.InfoModify(
                        string.Format(GetLangText("PhotoPointYModify"), index),
                        Parameters.detectParams.m拍照点位Y[index].ToString(),
                        numericUpDown7.Value.ToString());

                    Parameters.detectParams.m拍照点位Y[index] = (double)numericUpDown7.Value;
                }
            }
        }

        /// <summary>
        /// 拍照点位Z修改（多语言日志）
        /// </summary>
        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 0)
            {
                int index = comboBox1.SelectedIndex + 2;
                if (index < Parameters.detectParams.m拍照点位Z.Length)
                {
                    // 多语言日志
                    Frm_主窗体.logger.InfoModify(
                        string.Format(GetLangText("PhotoPointZModify"), index),
                        Parameters.detectParams.m拍照点位Z[index].ToString(),
                        numericUpDown6.Value.ToString());

                    Parameters.detectParams.m拍照点位Z[index] = (double)numericUpDown6.Value;
                }
            }
        }

        /// <summary>
        /// 读码点位X修改（多语言日志）
        /// </summary>
        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            // 多语言日志
            Frm_主窗体.logger.InfoModify(
                GetLangText("ReadCodePointXModify"),
                Parameters.detectParams.m拍照点位X[1].ToString(),
                numericUpDown3.Value.ToString());

            Parameters.detectParams.m拍照点位X[1] = (double)numericUpDown3.Value;
        }

        /// <summary>
        /// 读码点位Y修改（多语言日志）
        /// </summary>
        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            // 多语言日志
            Frm_主窗体.logger.InfoModify(
                GetLangText("ReadCodePointYModify"),
                Parameters.detectParams.m拍照点位Y[1].ToString(),
                numericUpDown4.Value.ToString());

            Parameters.detectParams.m拍照点位Y[1] = (double)numericUpDown4.Value;
        }

        /// <summary>
        /// 读码点位Z修改（多语言日志）
        /// </summary>
        private void numericUpDown5_ValueChanged(object sender, EventArgs e)
        {
            // 多语言日志
            Frm_主窗体.logger.InfoModify(
                GetLangText("ReadCodePointZModify"),
                Parameters.detectParams.m拍照点位Z[1].ToString(),
                numericUpDown5.Value.ToString());

            Parameters.detectParams.m拍照点位Z[1] = (double)numericUpDown5.Value;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        /// <summary>
        /// 相机待机点位X修改（多语言日志）
        /// </summary>
        private void numericUpDown11_ValueChanged(object sender, EventArgs e)
        {
            // 多语言日志
            Frm_主窗体.logger.InfoModify(
                GetLangText("CameraStandbyPointXModify"),
                Parameters.detectParams.m拍照点位X[0].ToString(),
                numericUpDown11.Value.ToString());

            Parameters.detectParams.m拍照点位X[0] = (double)numericUpDown11.Value;
        }

        /// <summary>
        /// 相机待机点位Y修改（多语言日志）
        /// </summary>
        private void numericUpDown10_ValueChanged(object sender, EventArgs e)
        {
            // 多语言日志
            Frm_主窗体.logger.InfoModify(
                GetLangText("CameraStandbyPointYModify"),
                Parameters.detectParams.m拍照点位Y[0].ToString(),
                numericUpDown10.Value.ToString());

            Parameters.detectParams.m拍照点位Y[0] = (double)numericUpDown10.Value;
        }

        /// <summary>
        /// 相机待机点位Z修改（多语言日志）
        /// </summary>
        private void numericUpDown9_ValueChanged(object sender, EventArgs e)
        {
            // 多语言日志
            Frm_主窗体.logger.InfoModify(
                GetLangText("CameraStandbyPointZModify"),
                Parameters.detectParams.m拍照点位Z[0].ToString(),
                numericUpDown9.Value.ToString());

            Parameters.detectParams.m拍照点位Z[0] = (double)numericUpDown9.Value;
        }

        /// <summary>
        /// 读取按钮（优化多语言提示）
        /// </summary>
        private void button4_Click(object sender, EventArgs e)
        {
            if (PLCCommunication._plcConnectResult && Parameters.systemParam.mesEAP同步)
            {
                try
                {
                    PLCCommunication._networkTcpDevice.Write("2002", (ushort)2);
                    Thread.Sleep(100);
                    if (Parameters.systemParam.PLC类型 == 1)
                    {
                        for (int i = 0; i < Parameters.detectParams.m拍照次数 + 2; i++)
                        {
                            Parameters.detectParams.m拍照点位X[i] = PLCCommunication._networkTcpDevice.ReadInt32((10100 + i * 2).ToString()).Content / 1000.0;
                            Parameters.detectParams.m拍照点位Y[i] = PLCCommunication._networkTcpDevice.ReadInt32((10300 + i * 2).ToString()).Content / 1000.0;
                            Parameters.detectParams.m拍照点位Z[i] = PLCCommunication._networkTcpDevice.ReadInt32((10500 + i * 2).ToString()).Content / 1000.0;
                        }
                        Parameters.detectParams.m拍照次数 = PLCCommunication._networkTcpDevice.ReadInt32("32000").Content - 2;
                    }
                    else
                    {
                        for (int i = 0; i < Parameters.detectParams.m拍照次数 + 2; i++)
                        {
                            Parameters.detectParams.m拍照点位X[i] = PLCCommunication._networkTcpDevice.ReadFloat((2100 + i * 2).ToString()).Content;
                            Parameters.detectParams.m拍照点位Y[i] = PLCCommunication._networkTcpDevice.ReadFloat((2200 + i * 2).ToString()).Content;
                            Parameters.detectParams.m拍照点位Z[i] = PLCCommunication._networkTcpDevice.ReadFloat((2300 + i * 2).ToString()).Content;
                        }
                        //Parameters.detectParams.m拍照次数 = PLCCommunication._networkTcpDevice.ReadInt32("2000").Content;
                        //numericUpDown2.Value = (decimal)Parameters.detectParams.m拍照次数;
                                          
                    }
                    // 更新UI显示
                    if (comboBox1.SelectedIndex >= 0)
                    {
                        int index = comboBox1.SelectedIndex + 2;
                        numericUpDown6.Value = (decimal)Parameters.detectParams.m拍照点位Z[index];
                        numericUpDown7.Value = (decimal)Parameters.detectParams.m拍照点位Y[index];
                        numericUpDown8.Value = (decimal)Parameters.detectParams.m拍照点位X[index];
                    }

                    numericUpDown9.Value = (decimal)Parameters.detectParams.m拍照点位Z[0];
                    numericUpDown10.Value = (decimal)Parameters.detectParams.m拍照点位Y[0];
                    numericUpDown11.Value = (decimal)Parameters.detectParams.m拍照点位X[0];

                    numericUpDown3.Value = (decimal)Parameters.detectParams.m拍照点位X[1];
                    numericUpDown4.Value = (decimal)Parameters.detectParams.m拍照点位Y[1];
                    numericUpDown5.Value = (decimal)Parameters.detectParams.m拍照点位Z[1];

                    // 更新触发点位下拉框
                    UpdateTriggerPointComboBox();

                    // 多语言读取成功提示
                    MessageBox.Show(GetLangText("ReadSuccess"), GetLangText("SuccessTitle"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    // 多语言读取失败提示
                    MessageBox.Show(string.Format(GetLangText("ReadFailed"), ex.Message),
                        GetLangText("ErrorTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // 多语言未连接提示
                MessageBox.Show(GetLangText("PlcNotConnected"), GetLangText("WarningTitle"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m读码器启用 = checkBox2.Checked;
        }
        #endregion

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Parameters.systemParam._Mes厂商 = comboBox2.Text;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}