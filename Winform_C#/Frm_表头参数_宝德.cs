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
    public partial class Frm_表头参数_宝德 : Form
    {
        public Frm_表头参数_宝德()
        {
            InitializeComponent();
            Frm_主窗体.SerialDataReceived += OnParentDataReceived;
            mAssy_PN.Text = Parameters.systemParam.m制单;
            mStation.Text = Parameters.systemParam.m主机名称;

            mOperator.Text = Parameters.detectParams.m测试人员;
            mWork_Order.Text = Parameters.detectParams.m工单;
            switch (Frm_主窗体.currentUserRole)
            {
                case "管理员":
                    {
                        mAssy_PN.Enabled = true;
                        mStation.Enabled = true;
                        mOperator.Enabled = true;
                        mWork_Order.Enabled = true;
                    }
                    break;
                case "开发员":
                    {
                        mAssy_PN.Enabled = true;
                        mStation.Enabled = true;
                        mOperator.Enabled = true;
                        mWork_Order.Enabled = true;
                    }
                    break;
                case "调试员":
                    {
                        mAssy_PN.Enabled = true;
                        mStation.Enabled = true;
                        mOperator.Enabled = true;
                        mWork_Order.Enabled = true;
                    }
                    break;
                case "操作员":
                    {
                        mAssy_PN.Enabled = false;
                        mStation.Enabled = true;
                        mOperator.Enabled = false;
                        mWork_Order.Enabled = true;
                    }
                    break;
            }

        }

        private void 检测参数设置_Load(object sender, EventArgs e)
        {
            panel1.Enabled = Frm_主窗体.currentUserRole == "管理员" || Frm_主窗体.currentUserRole == "开发员";
            mOnline.Checked = Parameters.systemParam.mes启用;
            textBox5.Text= Parameters.systemParam.CCD管控参数Path;
            textBox1.Text = Parameters.systemParam.InterlocPath;
            textBox2.Text = Parameters.systemParam.Series_CRCPath;
            textBox3.Text = Parameters.systemParam.Series_Mes;
            textBox4.Text = Parameters.detectParams._Code样品;
            Verify_Serial_No.Checked = Parameters.detectParams._CodeJudgeEnabled;
            mSN_Length.Text = Parameters.detectParams._CodeLength.ToString();
            mPN_Ctl_String.Text = Parameters.detectParams._CodeJudgeString.ToString();
            mCtl_Str_Length.Text = Parameters.detectParams._CodeJudgeLength.ToString();
            mCtl_Str_Offset.Text = Parameters.detectParams._CodeJudgeOffset.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Parameters.systemParam.m制单 = mAssy_PN.Text;
            Parameters.systemParam.m主机名称 = mStation.Text;
            Parameters.detectParams.m测试人员 = mOperator.Text;
            Parameters.detectParams.m工单 = mWork_Order.Text;
            Parameters.detectParams._Code样品 = textBox4.Text;
            XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");

            Parameters.systemParam.CCD管控参数Path = textBox5.Text;
            Parameters.systemParam.InterlocPath = textBox1.Text;
            Parameters.systemParam.Series_CRCPath = textBox2.Text;
            Parameters.systemParam.Series_Mes= textBox3.Text;
            XMLHelper.serialize<Parameters.SystemParam>(Parameters.systemParam, Parameters.systemParam._ProjectFolder + "/SystemParam.xml");
            this.Close();
        }

        private void 检测参数设置_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (MessageBox.Show("是否保存配置文件？", "保存提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                
                Parameters.detectParams.m制单 = mAssy_PN.Text;
                Parameters.detectParams.m主机名称 = mStation.Text;
                Parameters.detectParams.m测试人员 = mOperator.Text;
                Parameters.detectParams.m工单 = mWork_Order.Text;
                XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");

                Parameters.systemParam.CCD管控参数Path = textBox5.Text;
                Parameters.systemParam.InterlocPath = textBox1.Text;
                Parameters.systemParam.Series_CRCPath = textBox2.Text;
                Parameters.systemParam.Series_Mes = textBox3.Text;
                XMLHelper.serialize<Parameters.SystemParam>(Parameters.systemParam, Parameters.systemParam._ProjectFolder + "/SystemParam.xml");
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


        /// <summary>
        /// 核心方法：读取CSV文件，按英文表头提取目标列，返回DataTable
        /// </summary>
        /// <param name="filePath">CSV文件路径</param>
        /// <returns>包含目标列的DataTable</returns>
        private DataTable ReadCsvAndExtractColumns(string filePath)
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
                throw new Exception("CSV文件无数据行（仅包含表头或为空）");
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
                throw new Exception($"CSV表头缺少目标列：{string.Join("、", missingColumns)}");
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
                Parameters.detectParams._CodeJudgeLength = Convert.ToInt16( ctlStrLength);
                Parameters.detectParams._CodeJudgeOffset = Convert.ToInt16(ctlStrOffset);

                // 4. 可选：将数值型列转换为int（需做异常处理，防止非数字值）
                int snLengthInt = 0;
                if (int.TryParse(snLength, out snLengthInt))
                {
                    // 转换成功，可用snLengthInt进行数值操作
                }

                // 5. 测试：输出获取到的对应值（也可赋值给窗体控件、存入变量等）
                string msg = $"获取到对应值：\n是否校验二维码：{verifySerialNo}\n二维码总长：{snLength}\n二维码管控内容：{pnCtlStr}";
                MessageBox.Show(msg, "单行对应值", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("CSV无有效数据行，无法获取对应值", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return dt;
        }

        /// <summary>
        /// 辅助方法：分割CSV行（兼容简单逗号分隔，无嵌套引号的情况，适配你的CSV格式）
        /// </summary>
        /// <param name="line">CSV行内容</param>
        /// <returns>分割后的列数组</returns>
        private string[] SplitCsvLine(string line)
        {
            // 基础分割：按逗号分隔，若需要兼容带引号的CSV（如"a,b",c），可替换为更复杂的解析逻辑
            return line.Split(new[] { ',' }, StringSplitOptions.None);
        }
        public void ReadCSVParam()
        {
            string csvFilePath = Path.Combine(Parameters.systemParam.CCD管控参数Path, Parameters.communication.productName + ".csv");
            ReadCsvAndExtractColumns(csvFilePath);
            Verify_Serial_No.Checked = Parameters.detectParams._CodeJudgeEnabled;
            mSN_Length.Text = Parameters.detectParams._CodeLength.ToString();
            mPN_Ctl_String.Text = Parameters.detectParams._CodeJudgeString.ToString();
            mCtl_Str_Length.Text =Parameters.detectParams._CodeJudgeLength.ToString();
            mCtl_Str_Offset.Text = Parameters.detectParams._CodeJudgeOffset.ToString();

            string msg = $"获取到对应值：\n是否校验二维码：{Parameters.detectParams._CodeJudgeEnabled}\n" +
                $"二维码总长：{Parameters.detectParams._CodeLength}\n" +
                $"二维码管控内容：{Parameters.detectParams._CodeJudgeString}\n" +
                $"二维码管控长度：{Parameters.detectParams._CodeJudgeLength}\n" +
                $"二维码管控偏移：{Parameters.detectParams._CodeJudgeOffset}";
            MessageBox.Show(msg, "对应值", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        /// <summary>
        /// 辅助方法：获取CSV单元格值（防止索引越界）
        /// </summary>
        /// <param name="columns">行的列数组</param>
        /// <param name="index">列索引</param>
        /// <returns>单元格值（索引越界则返回空）</returns>
        private string GetCsvCellValue(string[] columns, int index)
        {
            return index >= 0 && index < columns.Length ? columns[index].Trim() : string.Empty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReadCSVParam();
        }

       

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            Parameters.systemParam.CCD管控参数Path = textBox5.Text;
        }

        private void mOnline_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.systemParam.mes启用 = mOnline.Checked;
        }

        private void mAssy_PN_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
