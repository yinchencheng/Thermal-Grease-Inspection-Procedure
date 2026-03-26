using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 昆山曼赫电子科技
{
    public partial class Frm_表头参数_鸿海 : Form
    {
        public Frm_表头参数_鸿海()
        {
            InitializeComponent();
            UpdateUILanguage();
            Frm_主窗体.SerialDataReceived += OnParentDataReceived;
            testUser.Text = Parameters.detectParams.testUser;
            woNo.Text = Parameters.detectParams.woNo;
            productNumber.Text = Parameters.detectParams.productNumber;
            sn.Text = Parameters.detectParams.sn;
            machineNo.Text = Parameters.detectParams.machineNo;
            groupName.Text = Parameters.detectParams.groupName;
            JigNo.Text = Parameters.detectParams.JigNo;
            switch (Frm_主窗体.currentUserRole)
            {
                case "管理员":
                    {
                        testUser.Enabled = true;
                        woNo.Enabled = true;
                        productNumber.Enabled = true;
                        sn.Enabled = true;
                        machineNo.Enabled = true;
                        groupName.Enabled = true;
                    }
                    break;
                case "开发员":
                    {
                        testUser.Enabled = true;
                        woNo.Enabled = true;
                        productNumber.Enabled = true;
                        sn.Enabled = true;
                        machineNo.Enabled = true;
                        groupName.Enabled = true;
                    }
                    break;
                case "调试员":
                    {
                        testUser.Enabled = true;
                        woNo.Enabled = true;
                        productNumber.Enabled = true;
                        sn.Enabled = true;
                        machineNo.Enabled = false;
                        groupName.Enabled = false; ;
                    }
                    break;
                case "操作员":
                    {
                        testUser.Enabled = true;
                        woNo.Enabled = false;
                        productNumber.Enabled = true;
                        sn.Enabled = false;
                        machineNo.Enabled = false;
                        groupName.Enabled = false;
                    }
                    break;
            }

        }

        private void 检测参数设置_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Parameters.detectParams.testUser = testUser.Text;
            Parameters.detectParams.woNo = woNo.Text;
            Parameters.detectParams.productNumber = productNumber.Text;
            Parameters.detectParams.sn = sn.Text;
            Parameters.detectParams.machineNo = machineNo.Text;
            Parameters.detectParams.groupName = groupName.Text;
            Parameters.detectParams.JigNo = JigNo.Text;
            XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            this.Close();
        }

        private void 检测参数设置_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (MessageBox.Show("是否保存配置文件？", "保存提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {               
                Parameters.detectParams.testUser = testUser.Text;
                Parameters.detectParams.woNo = woNo.Text;
                Parameters.detectParams.productNumber = productNumber.Text;
                Parameters.detectParams.sn = sn.Text;
                Parameters.detectParams.machineNo = machineNo.Text;
                Parameters.detectParams.groupName = groupName.Text;
                Parameters.detectParams.JigNo = JigNo.Text;
                XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            }
            Frm_主窗体.SerialDataReceived -= OnParentDataReceived;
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
            Control focusedTextControl = GetFocusedTextControl(this);
            focusedTextControl.Text = data;
            // 其他处理...
        }

        /// <summary>
        /// 通用方法：遍历控件树，获取聚焦的文本输入控件
        /// </summary>
        /// <param name="container">要遍历的容器（窗体/Panel/GroupBox 等）</param>
        /// <returns>聚焦的文本控件（TextBox/RichTextBox 等），无则返回 null</returns>
        private Control GetFocusedTextControl(Control container)
        {
            // 遍历容器内的所有控件
            foreach (Control ctrl in container.Controls)
            {
                // 1. 检查当前控件是否聚焦，且是文本输入类控件
                if (ctrl.Focused && (ctrl is TextBox || ctrl is RichTextBox || ctrl is MaskedTextBox))
                {
                    return ctrl;
                }

                // 2. 如果控件是容器（如 Panel、GroupBox），递归遍历子控件
                if (ctrl.HasChildren)
                {
                    Control childFocused = GetFocusedTextControl(ctrl);
                    if (childFocused != null)
                    {
                        return childFocused;
                    }
                }
            }

            // 无聚焦文本控件
            return null;
        }



        private void UpdateUILanguage()
        {
            checkBox3.Checked = Parameters.systemParam.mes启用;
            checkBox4.Checked = Parameters.systemParam.mesOnline;
            switch (Parameters.systemParam._Language)
            {
                case "简体中文":
                    {
                        this.Text = "";
                        lab_员工号.Text = "测试员工号";
                        lab_工单号.Text = "工单号";
                        lab产品料号.Text = "产品料号";
                        lab样品条码.Text = "样品条码";
                        lab治具号.Text = "治具号";
                        lab测试工站名称.Text = "测试工站名称";
                        lab测试机台编号.Text = "测试机台编号"; // 修正原代码赋值错误
                        btn保存.Text = "保存参数";
                    }
                    break;
                case "繁体中文":
                    {
                        this.Text = "";
                        lab_员工号.Text = "測試員工號";
                        lab_工单号.Text = "工單號";
                        lab产品料号.Text = "產品料號";
                        lab样品条码.Text = "樣品條碼";
                        lab治具号.Text = "治具號";
                        lab测试工站名称.Text = "測試工站";
                        lab测试机台编号.Text = "測試機台編號";
                        btn保存.Text = "儲存參數"; // 台系工控UI中「保存参数」标准繁体表述
                        checkBox3.Text = "SFC啟用";
                        checkBox4.Text = "SFC 線上模式";
                    }
                    break;
                case "英语":
                    {
                        this.Text = "";
                        lab_员工号.Text = "Tester ID";
                        lab_工单号.Text = "Work Order No.";
                        lab产品料号.Text = "Product Part No.";
                        lab样品条码.Text = "Sample Barcode";
                        lab治具号.Text = "Fixture No.";
                        lab测试工站名称.Text = "Test Station";
                        lab测试机台编号.Text = "Test Machine No.";
                        btn保存.Text = "Save Parameters";
                        checkBox3.Text = "SFC Enable";
                        checkBox4.Text = "SFC Online Mode";
                    }
                    break;
                case "泰语":
                    {
                        this.Text = "";
                        lab_员工号.Text = "รหัสพนักงานทดสอบ"; // 完整版，适配工控界面
                        lab_工单号.Text = "รหัสใบสั่งงาน";
                        lab产品料号.Text = "รหัสส่วนประกอบสินค้า";
                        lab样品条码.Text = "บาร์โค้ดตัวอย่างสินค้า";
                        lab治具号.Text = "รหัสอุปกรณ์จับค้าง";
                        lab测试工站名称.Text = "สถานที่ทดสอบ";
                        lab测试机台编号.Text = "รหัสเครื่องทดสอบ";
                        btn保存.Text = "บันทึกพารามิเตอร์";
                        checkBox3.Text = "เปิดใช้งาน SFC";
                        checkBox4.Text = "โหมดออนไลน์ SFC";
                    }
                    break;
                case "越语":
                    {
                        this.Text = "";
                        lab_员工号.Text = "Mã nhân viên kiểm tra"; // 完整版，适配工控界面
                        lab_工单号.Text = "Mã đơn hàng sản xuất";
                        lab产品料号.Text = "Mã vật tư sản phẩm";
                        lab样品条码.Text = "Mã vạch mẫu sản phẩm";
                        lab治具号.Text = "Mã dụng cụ cố định";
                        lab测试工站名称.Text = "Trạm Kiểm thử";
                        lab测试机台编号.Text = "Mã máy kiểm tra"; // 简化版，更贴合越南工控界面习惯
                        btn保存.Text = "Lưu tham số";
                        checkBox3.Text = "Bật SFC";
                        checkBox4.Text = "Chế độ Trực tuyến SFC";
                    }
                    break;
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.systemParam.mes启用 = checkBox3.Checked;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.systemParam.mesOnline = checkBox4.Checked;
        }
    }
}
