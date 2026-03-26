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
    public partial class Frm_表头参数_广兴 : Form
    {
        public Frm_表头参数_广兴()
        {
            InitializeComponent();
            Frm_主窗体.SerialDataReceived += OnParentDataReceived;
            m开工ID.Text = Parameters.detectParams.m开工ID;
            m主机名称.Text = Parameters.detectParams.m主机名称;
            m测试人员.Text = Parameters.detectParams.m测试人员;
            m线别.Text = Parameters.detectParams.m线别;
            m成代.Text = Parameters.detectParams.m成代;
            m制单.Text = Parameters.detectParams.m制单;
            m工单.Text = Parameters.detectParams.m工单;
            m软件版本.Text = Parameters.detectParams.mSfcSoftVer;
            chkMES启用.Checked = Parameters.systemParam.mes启用;
            switch (Frm_主窗体.currentUserRole)
            {
                case "管理员":
                    {
                        m开工ID.Enabled = true;
                        m主机名称.Enabled = true;
                        m测试人员.Enabled = true;
                        m线别.Enabled = true;
                        m成代.Enabled = true;
                        m制单.Enabled = true;
                        m工单.Enabled = true;
                        m软件版本.Enabled = true;
                    }
                    break;
                case "开发员":
                    {
                        m开工ID.Enabled = true;
                        m主机名称.Enabled = true;
                        m测试人员.Enabled = true;
                        m线别.Enabled = true;
                        m成代.Enabled = true;
                        m制单.Enabled = true;
                        m工单.Enabled = true;
                        m软件版本.Enabled = true;
                    }
                    break;
                case "调试员":
                    {
                        m开工ID.Enabled = true;
                        m主机名称.Enabled = true;
                        m测试人员.Enabled = true;
                        m线别.Enabled = true;
                        m成代.Enabled = true;
                        m制单.Enabled = true;
                        m工单.Enabled = true;
                        m软件版本.Enabled = false;
                    }
                    break;
                case "操作员":
                    {
                        m开工ID.Enabled = true;
                        m主机名称.Enabled = false;
                        m测试人员.Enabled = true;
                        m线别.Enabled = false;
                        m成代.Enabled = true;
                        m制单.Enabled = true;
                        m工单.Enabled = true;
                        m软件版本.Enabled = false;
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
            Parameters.detectParams.m开工ID = m开工ID.Text;
            Parameters.detectParams.m主机名称 = m主机名称.Text;
            Parameters.detectParams.m测试人员 = m测试人员.Text;
            Parameters.detectParams.m线别 = m线别.Text;
            Parameters.detectParams.m成代 = m成代.Text;
            Parameters.detectParams.m制单 = m制单.Text;
            Parameters.detectParams.m工单 = m工单.Text;
            Parameters.detectParams.mSfcSoftVer = m软件版本.Text;
            Parameters.systemParam.mes启用= chkMES启用.Checked;
            XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            this.Close();
        }

        private void 检测参数设置_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (MessageBox.Show("是否保存配置文件？", "保存提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                
                Parameters.detectParams.m开工ID = m开工ID.Text;
                Parameters.detectParams.m主机名称 = m主机名称.Text;
                Parameters.detectParams.m测试人员 = m测试人员.Text;
                Parameters.detectParams.m线别 = m线别.Text;
                Parameters.detectParams.m成代 = m成代.Text;
                Parameters.detectParams.m制单 = m制单.Text;
                Parameters.detectParams.m工单 = m工单.Text;
                Parameters.detectParams.mSfcSoftVer = m软件版本.Text;
                XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
                //if (PLCCommunication._plcConnectResult && Parameters.systemParam.mesEAP同步)
                //{
                //    PLCCommunication._networkTcpDevice.Write("35760", Parameters.detectParams.m开工ID);
                //    PLCCommunication._networkTcpDevice.Write("35771", Parameters.detectParams.m主机名称);
                //    PLCCommunication._networkTcpDevice.Write("35781", Parameters.detectParams.m测试人员);
                //    PLCCommunication._networkTcpDevice.Write("35791", Parameters.detectParams.m线别);
                //    PLCCommunication._networkTcpDevice.Write("35801", Parameters.detectParams.m成代);
                //    PLCCommunication._networkTcpDevice.Write("35809", Parameters.detectParams.m制单);
                //    PLCCommunication._networkTcpDevice.Write("35809", Parameters.detectParams.m工单);
                //}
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
    }
}
