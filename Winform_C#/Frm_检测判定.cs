using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 昆山曼赫电子科技
{
    public partial class Frm_检测判定 : Form
    {
        public Frm_检测判定()
        {
            InitializeComponent();           
        }

        

        private void cmb高度补偿_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cmb平面度补偿_SelectedIndexChanged(object sender, EventArgs e)
        {
            num平面度补偿.Value = (decimal)Parameters.detectParams.m平面度补偿[cmb平面度补偿.SelectedIndex];
        }

        private void 配置文件设置_Load(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("-----------------------检测参数修改-----------------------");
            UpdateUILanguage();
            if (Frm_主窗体.currentUserRole == "开发员" || Frm_主窗体.currentUsername == "高级管理员")
            {
                chkMES启用.Visible = true;
                lab高度补偿.Visible = true;
                lab平面度补偿.Visible = true;
                labX位置补偿.Visible = true;
                labY位置补偿.Visible = true;
                m位置补偿1.Visible = true;
                m位置补偿2.Visible = true;
                num高度补偿.Visible = true;
                num平面度补偿.Visible = true;
                lab高度一致性补偿.Visible = true;
                num高度一致性补偿.Visible = true;
                lab平面度一致性补偿.Visible = true;
                num平面度一致性补偿.Visible = true;
            }
            else
            {
                chkMES启用.Visible = false;
                lab高度补偿.Visible = false;
                lab平面度补偿.Visible = false;
                labY位置补偿.Visible = false;
                labX位置补偿.Visible = false;
                m位置补偿1.Visible = false;
                m位置补偿2.Visible = false;
                num高度补偿.Visible = false;
                num平面度补偿.Visible = false;
                lab高度一致性补偿.Visible = false;
                num高度一致性补偿.Visible = false;
                lab平面度一致性补偿.Visible = false;
                num平面度一致性补偿.Visible = false;
            }
            tbx_CSVPath.Text = Parameters.communication.CSVSavePath;
            tbx_RawImgPath.Text = Parameters.communication.ImagePath;
            num高度测量点数.Value = Parameters.detectParams.m高度工具数;
            chk圆形导热膏.Checked = !Parameters.detectParams.m方形导热膏;
            chk方形导热膏.Checked = Parameters.detectParams.m方形导热膏;
            num平面度测量点数.Value = Parameters.detectParams.m平面度测量数;           
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            cmb平面度补偿.SelectedIndex = 0;
            num高度补偿.Value = (decimal)Parameters.detectParams.m高度补偿[0];
            num高度一致性补偿.Value = (decimal)Parameters.detectParams.m高度一致性补偿;

            num高度MIN.Value = (decimal)Parameters.detectParams.m高度下限[0];
            num高度MAX.Value = (decimal)Parameters.detectParams.m高度上限[0];

            num平面度MIN.Value = (decimal)Parameters.detectParams.m平面度Min;
            num平面度MAX.Value = (decimal)Parameters.detectParams.m平面度Max;

            numX下限min.Value = (decimal)Parameters.detectParams.m位置度下限[0];
            numX上限max.Value = (decimal)Parameters.detectParams.m位置度上限[0];

            numY下限min.Value = (decimal)Parameters.detectParams.m位置度下限[5];
            numY上限max.Value = (decimal)Parameters.detectParams.m位置度上限[5];

            chk位置度数据保存.Checked = Parameters.detectParams.m位置度数据保存;
            chk高度数据保存.Checked = Parameters.detectParams.m高度数据保存;
            chk平面度数据保存.Checked = Parameters.detectParams.m平面度数据保存;
            chkMES启用.Checked = Parameters.systemParam.mes启用;
            numericUpDown3.Value = (decimal)Parameters.detectParams.m配方索引;

            numericUpDown4.Value = (decimal)Parameters.detectParams.m位置度上限[9];


            // 导热膏相关
            num导热膏直径下限.Value = (decimal)Parameters.detectParams.m检测规格下限[0];
            num导热膏直径上限.Value = (decimal)Parameters.detectParams.m检测规格上限[0];
            num导热膏长度下限.Value = (decimal)Parameters.detectParams.m检测规格下限[1];
            num导热膏长度上限.Value = (decimal)Parameters.detectParams.m检测规格上限[1];
            num导热膏宽度下限.Value = (decimal)Parameters.detectParams.m检测规格下限[2];
            num导热膏宽度上限.Value = (decimal)Parameters.detectParams.m检测规格上限[2];
            num导热膏面积下限.Value = (decimal)Parameters.detectParams.m检测规格下限[3];
            num导热膏面积上限.Value = (decimal)Parameters.detectParams.m检测规格上限[3];
            num导热膏凹凸下限.Value = (decimal)Parameters.detectParams.m检测规格下限[4];
            num导热膏凹凸上限.Value = (decimal)Parameters.detectParams.m检测规格上限[4];
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Parameters.communication.CSVSavePath = tbx_CSVPath.Text;
            Parameters.communication.ImagePath = tbx_RawImgPath.Text;

           
#if debug
             Frm_主界面._MeasureEx.CsvFile = Parameters.communication.ImagePath;
#endif
            //Frm_主界面._MeasureEx.RawImageFolder = Parameters.communication.CSVSavePath;
            //Frm_主界面._MeasureEx.FilteredImageFolder = Parameters.communication.CSVSavePath;
            XMLHelper.serialize<Parameters.Communication>(Parameters.communication, "Parameters/Communication.xml");
            XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            //if (!PLCCommunication._plcConnectResult || !Parameters.systemParam.mes启用) return;
            //for (int i = 0; i < 4; i++)
            //{
            //    PLCCommunication._networkTcpDevice.Write((35864 + i * 2).ToString(), (ushort)(Parameters.detectParams.m高度上限[i] * 1000));
            //    PLCCommunication._networkTcpDevice.Write((35865 + i * 2).ToString(), (ushort)(Parameters.detectParams.m高度下限[i] * 1000));
            //}
            //PLCCommunication._networkTcpDevice.Write("35975", (ushort)(Parameters.detectParams.m平面度Max * 1000));
            //PLCCommunication._networkTcpDevice.Write("35976", (ushort)(Parameters.detectParams.m平面度Min * 1000));
            //for (int i = 0; i < 10; i++)
            //{
            //    PLCCommunication._networkTcpDevice.Write((36046 + i * 2).ToString(), (ushort)(Parameters.detectParams.m位置度上限[i] * 1000));
            //    PLCCommunication._networkTcpDevice.Write((36047 + i * 2).ToString(), (ushort)(Parameters.detectParams.m位置度下限[i] * 1000));
            //}
            this.Close();
        }
        private void num高度测量点数_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("高度测量点数", Parameters.detectParams.m高度测量数.ToString("f4"), ((int)num高度测量点数.Value).ToString("f4"));
            Parameters.detectParams.m高度工具数 = (int)num高度测量点数.Value;
            comboBox1.Items.Clear();
            for (int i = 0; i < Parameters.detectParams.m高度工具数; i++)
            {
                comboBox1.Items.Add((i+1).ToString());
            }
        }

        private void num平面度测量点数_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("平面度测量点数", Parameters.detectParams.m平面度测量数.ToString("f4"), ((int)num平面度测量点数.Value).ToString("f4"));
            Parameters.detectParams.m平面度测量数 = (int)num平面度测量点数.Value;
            cmb平面度补偿.Items.Clear();
            for(int i = 0;i< Parameters.detectParams.m平面度测量数;i++)
            {
                cmb平面度补偿.Items.Add((i+1).ToString());
            }
        }
       
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("高度补偿值", Parameters.detectParams.m高度补偿[comboBox1.SelectedIndex].ToString("f4"), ((double)num高度补偿.Value).ToString("f4"));
            Parameters.detectParams.m高度补偿[comboBox1.SelectedIndex] = (double)num高度补偿.Value;
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("平面度一致性补偿值", Parameters.detectParams.m平面度一致性补偿.ToString("f4"), ((double)num平面度补偿.Value).ToString("f4"));
            Parameters.detectParams.m平面度一致性补偿 = (double)num平面度补偿.Value;
        }

        private void num高度MIN_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify(comboBox1.SelectedText+"下限", Parameters.detectParams.m高度下限[comboBox1.SelectedIndex].ToString("f4"), ((double)num高度MIN.Value).ToString("f4"));
            Parameters.detectParams.m高度下限[comboBox1.SelectedIndex] = (double)num高度MIN.Value;
        }

        private void num高度MAX_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify(comboBox1.SelectedText + "上限", Parameters.detectParams.m高度上限[comboBox1.SelectedIndex].ToString("f4"), ((double)num高度MAX.Value).ToString("f4"));
            Parameters.detectParams.m高度上限[comboBox1.SelectedIndex] = (double)num高度MAX.Value;
        }

        private void num平面度MIN_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify(cmb平面度补偿.SelectedText + "下限", Parameters.detectParams.m平面度Min.ToString("f4"), ((double)num平面度MIN.Value).ToString("f4"));
            Parameters.detectParams.m平面度Min = (double)num平面度MIN.Value;
        }

        private void num平面度MAX_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify(cmb平面度补偿.SelectedText + "上限", Parameters.detectParams.m平面度Max.ToString("f4"), ((double)num平面度MAX.Value).ToString("f4"));
            Parameters.detectParams.m平面度Max = (double)num平面度MAX.Value;
        }

        private void 配置文件设置_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (MessageBox.Show("是否保存配置文件？", "保存提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Parameters.communication.ImagePath = tbx_RawImgPath  .Text;
                Parameters.communication.CSVSavePath = tbx_CSVPath.Text;
#if debug
                Frm_主界面._MeasureEx.CsvFile = Parameters.communication.ImagePath;
#endif
                XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            }
            Frm_主窗体.logger.InfoModify($"-----------------------系统参数修改:{Frm_主窗体.currentUsername}-----------------------");
        }

        private void numX下限min_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m位置度下限[comboBox2.SelectedIndex] = (double)numX下限min.Value;
        }

        private void numY下限min_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m位置度下限[comboBox2.SelectedIndex+5] = (double)numY下限min.Value;
        }

        private void numX上限max_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m位置度上限[comboBox2.SelectedIndex] = (double)numX上限max.Value;
        }

        private void numY上限max_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m位置度上限[comboBox2.SelectedIndex + 5] = (double)numY上限max.Value;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.detectParams .m位置度数据保存= chk位置度数据保存.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m高度数据保存 = chk高度数据保存.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m平面度数据保存 = chk平面度数据保存.Checked;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            num高度MIN.Value = (decimal)Parameters.detectParams.m高度下限[comboBox1.SelectedIndex];
            num高度MAX.Value = (decimal)Parameters.detectParams.m高度上限[comboBox1.SelectedIndex];
            num高度补偿.Value= (decimal)Parameters.detectParams.m高度补偿[comboBox1.SelectedIndex];
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            numX上限max.Value = (decimal)Parameters.detectParams.m位置度上限[comboBox2.SelectedIndex];
            numX下限min.Value = (decimal)Parameters.detectParams.m位置度下限[comboBox2.SelectedIndex];

            numY上限max.Value = (decimal)Parameters.detectParams.m位置度上限[comboBox2.SelectedIndex+5];
            numY下限min.Value = (decimal)Parameters.detectParams.m位置度下限[comboBox2.SelectedIndex+5];     
            
            m位置补偿1.Value = (decimal)Parameters.detectParams.m位置补偿[comboBox2.SelectedIndex];
            m位置补偿2.Value = (decimal)Parameters.detectParams.m位置补偿[comboBox2.SelectedIndex+5];
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.systemParam.mes启用 = chkMES启用.Checked;
        }

        
        private void m位置补偿1_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m位置补偿[comboBox2.SelectedIndex]= (double)m位置补偿1.Value;
        }

        private void m位置补偿2_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m位置补偿[comboBox2.SelectedIndex+5] = (double)m位置补偿2.Value;
        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m配方索引 = (ushort)numericUpDown3.Value;
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (!PLCCommunication._plcConnectResult)
                return;
            //for (int i = 0; i < 5; i++)
            //{
            //    Parameters.detectParams.m高度上限[i] = PLCCommunication._networkTcpDevice.ReadInt16((35966 + i * 2).ToString()).Content / 1000.0;
            //    Parameters.detectParams.m高度下限[i] = PLCCommunication._networkTcpDevice.ReadInt16((35970 + i * 2).ToString()).Content / 1000.0;
            //}
            //Parameters.detectParams.m平面度Max = PLCCommunication._networkTcpDevice.ReadInt16("35975").Content / 1000.0;
            //Parameters.detectParams.m平面度Min = PLCCommunication._networkTcpDevice.ReadInt16("35976").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[0] = PLCCommunication._networkTcpDevice.ReadInt16("36047").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[0] = PLCCommunication._networkTcpDevice.ReadInt16("36048").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[1] = PLCCommunication._networkTcpDevice.ReadInt16("36049").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[1] = PLCCommunication._networkTcpDevice.ReadInt16("36050").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[2] = PLCCommunication._networkTcpDevice.ReadInt16("36051").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[2] = PLCCommunication._networkTcpDevice.ReadInt16("36052").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[3] = PLCCommunication._networkTcpDevice.ReadInt16("36053").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[3] = PLCCommunication._networkTcpDevice.ReadInt16("36054").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[4] = PLCCommunication._networkTcpDevice.ReadInt16("36055").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[4] = PLCCommunication._networkTcpDevice.ReadInt16("36056").Content / 1000.0;

            //Parameters.detectParams.m位置度上限[5] = PLCCommunication._networkTcpDevice.ReadInt16("36057").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[5] = PLCCommunication._networkTcpDevice.ReadInt16("36058").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[6] = PLCCommunication._networkTcpDevice.ReadInt16("36059").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[6] = PLCCommunication._networkTcpDevice.ReadInt16("36060").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[7] = PLCCommunication._networkTcpDevice.ReadInt16("36061").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[7] = PLCCommunication._networkTcpDevice.ReadInt16("36062").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[8] = PLCCommunication._networkTcpDevice.ReadInt16("36063").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[8] = PLCCommunication._networkTcpDevice.ReadInt16("36064").Content / 1000.0;
            //Parameters.detectParams.m位置度上限[9] = PLCCommunication._networkTcpDevice.ReadInt16("36065").Content / 1000.0;
            //Parameters.detectParams.m位置度下限[9] = PLCCommunication._networkTcpDevice.ReadInt16("36066").Content / 1000.0;

            //Parameters.detectParams.m开工ID = PLCCommunication._networkTcpDevice.ReadString("35760", 6).Content.Trim('\0');
            //Parameters.detectParams.m线别 = PLCCommunication._networkTcpDevice.ReadString("35791", 10).Content.Trim('\0');
            //Parameters.detectParams.m成代 = PLCCommunication._networkTcpDevice.ReadString("35801", 8).Content.Trim('\0');
            //Parameters.detectParams.m制单 = PLCCommunication._networkTcpDevice.ReadString("35809", 5).Content.Trim('\0');
            //Parameters.detectParams.m工单 = PLCCommunication._networkTcpDevice.ReadString("35814", 8).Content.Trim('\0');
            XMLHelper.serialize<Parameters.DetectParams>(Parameters.detectParams, Parameters.systemParam._ProjectFolder + "/DetectParams.xml");
            num高度测量点数.Value = Parameters.detectParams.m高度测量数;
            
            num平面度测量点数.Value = Parameters.detectParams.m平面度测量数;
            for (int i = 0; i < Parameters.detectParams.m平面度测量数; i++)
            {
                cmb平面度补偿.Items.Add("平面度补偿点位 " + (i + 1).ToString());
            }
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;

            cmb平面度补偿.SelectedIndex = 0;
            num高度补偿.Value = (decimal)Parameters.detectParams.m高度一致性补偿;
            num平面度补偿.Value = (decimal)Parameters.detectParams.m平面度一致性补偿;

            num高度MIN.Value = (decimal)Parameters.detectParams.m高度下限[0];
            num高度MAX.Value = (decimal)Parameters.detectParams.m高度上限[0];

            num平面度MIN.Value = (decimal)Parameters.detectParams.m平面度Min;
            num平面度MAX.Value = (decimal)Parameters.detectParams.m平面度Max;

            numX下限min.Value = (decimal)Parameters.detectParams.m位置度下限[0];
            numX上限max.Value = (decimal)Parameters.detectParams.m位置度上限[0];

            numY下限min.Value = (decimal)Parameters.detectParams.m位置度下限[1];
            numY上限max.Value = (decimal)Parameters.detectParams.m位置度上限[1];

            chk位置度数据保存.Checked = Parameters.detectParams.m位置度数据保存;
            chk高度数据保存.Checked = Parameters.detectParams.m高度数据保存;
            chk平面度数据保存.Checked = Parameters.detectParams.m平面度数据保存;
            chkMES启用.Checked = Parameters.systemParam.mes启用;
            numericUpDown3.Value = (decimal)Parameters.detectParams.m配方索引;
        }

        private void numericUpDown4_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("同心度上限", Parameters.detectParams.m位置度上限[9].ToString("f4"), ((double)numericUpDown4.Value).ToString("f4"));
            Parameters.detectParams.m位置度上限[9] = (double)numericUpDown4.Value;           
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if(chk圆形导热膏.Checked)
            {
                Parameters.detectParams.m方形导热膏 = true;              
            }          
        }

        private void UpdateUILanguage()
        {
            switch (Parameters.systemParam._Language)
            {
                case "简体中文":
                    {
                        labCSV保存路径.Text = "CSV保存路径";
                        lab深度图保存路径.Text = "深度图保存路径";
                        group圆形导热膏.Text = "圆型散热圆形导热膏";
                        group方形导热膏.Text = "方形导热膏";
                        group高度测量.Text = "高度测量";
                        group平面度测量.Text = "平面度测量";
                        chkMES启用.Text = "MES启用";
                        chk位置度数据保存.Text = "位置度数据保存";
                        chk圆形导热膏.Text = "圆形导热膏";
                        chk方形导热膏.Text = "方形导热膏";
                        chk平面度数据保存.Text = "平面度数据保存";
                        chk高度数据保存.Text = "高度数据保存";

                        lab位置度上下限索引.Text = "位置度索引";
                        labX位置补偿.Text = "X位置补偿";
                        labX下限.Text = "X下限";
                        labX上限.Text = "X上限";
                        labY位置补偿.Text = "Y位置补偿";
                        labY下限.Text = "Y下限";
                        labY上限.Text = "Y上限";

                        lab高度测量工具数.Text = "高度测量工具数";
                        lab高度工具索引.Text = "高度工具索引";
                        lab高度一致性补偿.Text = "高度一致性补偿";
                        lab高度补偿.Text = "高度补偿";
                        lab高度下限.Text = "高度下限";
                        lab高度上限.Text = "高度上限";

                        lab平面度测量工具数.Text = "平面度测量工具数";
                        lab平面度工具索引.Text = "平面度工具索引";
                        lab平面度一致性补偿.Text = "平面度一致性补偿";
                        lab平面度补偿.Text = "平面度补偿";
                        lab平面度下限.Text = "平面度下限";
                        lab平面度上限.Text = "平面度上限";

                        lab配方索引号.Text = "配方索引号";

                        // 导热膏相关
                        lab导热膏直径下限.Text = "导热膏直径下限";
                        lab导热膏直径上限.Text = "导热膏直径上限";

                        lab导热膏长度下限.Text = "导热膏长度下限";
                        lab导热膏长度上限.Text = "导热膏长度上限";

                        lab导热膏宽度下限.Text = "导热膏宽度下限";
                        lab导热膏宽度上限.Text = "导热膏宽度上限";

                        lab导热膏面积下限.Text = "导热膏面积下限";
                        lab导热膏面积上限.Text = "导热膏面积上限";

                        lab导热膏凹凸下限.Text = "导热膏凹凸下限";
                        lab导热膏凹凸上限.Text = "导热膏凹凸上限";
                    }
                    break;
                case "英语":
                    {
                        labCSV保存路径.Text = "CSV Save Path";
                        lab深度图保存路径.Text = "Depth Image Save Path";
                        group圆形导热膏.Text = "Round Thermal Grease (Heat Dissipation)";
                        group方形导热膏.Text = "Square Thermal Grease";
                        group高度测量.Text = "Height Measurement";
                        group平面度测量.Text = "Flatness Measurement";
                        chkMES启用.Text = "MES Enable";
                        chk位置度数据保存.Text = "Position Accuracy Data Save";
                        chk圆形导热膏.Text = "Round Thermal Grease";
                        chk方形导热膏.Text = "Square Thermal Grease";
                        chk平面度数据保存.Text = "Flatness Data Save";
                        chk高度数据保存.Text = "Height Data Save";

                        lab位置度上下限索引.Text = "Position Accuracy Index";
                        labX位置补偿.Text = "X Position Compensation";
                        labX下限.Text = "X Lower Limit";
                        labX上限.Text = "X Upper Limit";
                        labY位置补偿.Text = "Y Position Compensation";
                        labY下限.Text = "Y Lower Limit";
                        labY上限.Text = "Y Upper Limit";

                        lab高度测量工具数.Text = "Height Measurement Tool Count";
                        lab高度工具索引.Text = "Height Tool Index";
                        lab高度一致性补偿.Text = "Height Consistency Compensation";
                        lab高度补偿.Text = "Height Compensation";
                        lab高度下限.Text = "Height Lower Limit";
                        lab高度上限.Text = "Height Upper Limit";

                        lab平面度测量工具数.Text = "Flatness Measurement Tool Count";
                        lab平面度工具索引.Text = "Flatness Tool Index";
                        lab平面度一致性补偿.Text = "Flatness Consistency Compensation";
                        lab平面度补偿.Text = "Flatness Compensation";
                        lab平面度下限.Text = "Flatness Lower Limit";
                        lab平面度上限.Text = "Flatness Upper Limit";

                        lab配方索引号.Text = "Recipe Index Number";

                        // 导热膏相关
                        lab导热膏直径下限.Text = "Diameter Lower Limit";
                        lab导热膏直径上限.Text = "Diameter Upper Limit";

                        lab导热膏长度下限.Text = "Length Lower Limit";
                        lab导热膏长度上限.Text = "Length Upper Limit";

                        lab导热膏宽度下限.Text = "Width Lower Limit";
                        lab导热膏宽度上限.Text = "Width Upper Limit";

                        lab导热膏面积下限.Text = "Area Lower Limit";
                        lab导热膏面积上限.Text = "Area Upper Limit";

                        lab导热膏凹凸下限.Text = "Concavity/Convexity Lower Limit";
                        lab导热膏凹凸上限.Text = "Concavity/Convexity Upper Limit";

                    }
                    break;
                case "泰语":
                    {
                        labCSV保存路径.Text = "เส้นทางบันทึก CSV";
                        lab深度图保存路径.Text = "เส้นทางบันทึกภาพความลึก";
                        group圆形导热膏.Text = "ครีมความร้อนรูปวงกลม (ระบายความร้อน)";
                        group方形导热膏.Text = "ครีมความร้อนรูปสี่เหลี่ยม";
                        group高度测量.Text = "การวัดความสูง";
                        group平面度测量.Text = "การวัดความราบ";
                        chkMES启用.Text = "เปิดใช้งาน MES";
                        chk位置度数据保存.Text = "บันทึกข้อมูลความแม่นยำตำแหน่ง";
                        chk圆形导热膏.Text = "ครีมความร้อนรูปวงกลม";
                        chk方形导热膏.Text = "ครีมความร้อนรูปสี่เหลี่ยม";
                        chk平面度数据保存.Text = "บันทึกข้อมูลความราบ";
                        chk高度数据保存.Text = "บันทึกข้อมูลความสูง";

                        lab位置度上下限索引.Text = "ดัชนีความแม่นยำตำแหน่ง";
                        labX位置补偿.Text = "ค่าปรับตำแหน่ง X";
                        labX下限.Text = "ขีดจำกัดขั้นต่ำ X";
                        labX上限.Text = "ขีดจำกัดขั้นสูง X";
                        labY位置补偿.Text = "ค่าปรับตำแหน่ง Y";
                        labY下限.Text = "ขีดจำกัดขั้นต่ำ Y";
                        labY上限.Text = "ขีดจำกัดขั้นสูง Y";

                        lab高度测量工具数.Text = "จำนวนเครื่องมือวัดความสูง";
                        lab高度工具索引.Text = "ดัชนีเครื่องมือวัดความสูง";
                        lab高度一致性补偿.Text = "ค่าปรับความสอดคล้องของความสูง";
                        lab高度补偿.Text = "ค่าปรับความสูง";
                        lab高度下限.Text = "ขีดจำกัดขั้นต่ำของความสูง";
                        lab高度上限.Text = "ขีดจำกัดขั้นสูงของความสูง";

                        lab平面度测量工具数.Text = "จำนวนเครื่องมือวัดความราบ";
                        lab平面度工具索引.Text = "ดัชนีเครื่องมือวัดความราบ";
                        lab平面度一致性补偿.Text = "ค่าปรับความสอดคล้องของความราบ";
                        lab平面度补偿.Text = "ค่าปรับความราบ";
                        lab平面度下限.Text = "ขีดจำกัดขั้นต่ำของความราบ";
                        lab平面度上限.Text = "ขีดจำกัดขั้นสูงของความราบ";

                        lab配方索引号.Text = "หมายเลขดัชนีสูตร";

                        // 导热膏相关
                        lab导热膏直径下限.Text = "ขีดจำกัดขั้นต่ำของเส้นผ่านศูนย์กลางครีมความร้อน";
                        lab导热膏直径上限.Text = "ขีดจำกัดขั้นสูงของเส้นผ่านศูนย์กลางครีมความร้อน";

                        lab导热膏长度下限.Text = "ขีดจำกัดขั้นต่ำของความยาวครีมความร้อน";
                        lab导热膏长度上限.Text = "ขีดจำกัดขั้นสูงของความยาวครีมความร้อน";

                        lab导热膏宽度下限.Text = "ขีดจำกัดขั้นต่ำของความกว้างครีมความร้อน";
                        lab导热膏宽度上限.Text = "ขีดจำกัดขั้นสูงของความกว้างครีมความร้อน";

                        lab导热膏面积下限.Text = "ขีดจำกัดขั้นต่ำของพื้นที่ครีมความร้อน";
                        lab导热膏面积上限.Text = "ขีดจำกัดขั้นสูงของพื้นที่ครีมความร้อน";

                        lab导热膏凹凸下限.Text = "ขีดจำกัดขั้นต่ำของความแฝง/โค้งของครีมความร้อน";
                        lab导热膏凹凸上限.Text = "ขีดจำกัดขั้นสูงของความแฝง/โค้งของครีมความร้อน";

                    }
                    break;
                case "越语":
                    {
                        labCSV保存路径.Text = "Đường dẫn Lưu CSV";
                        lab深度图保存路径.Text = "Đường dẫn Lưu Hình ảnh Độ sâu";
                        group圆形导热膏.Text = "Mỡ nhiệt Tròn (Tản nhiệt)";
                        group方形导热膏.Text = "Mỡ nhiệt Vuông";
                        group高度测量.Text = "Đo Chiều cao";
                        group平面度测量.Text = "Đo Độ phẳng";
                        chkMES启用.Text = "Bật MES";
                        chk位置度数据保存.Text = "Lưu Dữ liệu Độ chính xác Vị trí";
                        chk圆形导热膏.Text = "Mỡ nhiệt Tròn";
                        chk方形导热膏.Text = "Mỡ nhiệt Vuông";
                        chk平面度数据保存.Text = "Lưu Dữ liệu Độ phẳng";
                        chk高度数据保存.Text = "Lưu Dữ liệu Chiều cao";

                        lab位置度上下限索引.Text = "Chỉ số Độ chính xác Vị trí";
                        labX位置补偿.Text = "Bù trừ Vị trí X";
                        labX下限.Text = "Giới hạn Dưới X";
                        labX上限.Text = "Giới hạn Trên X";
                        labY位置补偿.Text = "Bù trừ Vị trí Y";
                        labY下限.Text = "Giới hạn Dưới Y";
                        labY上限.Text = "Giới hạn Trên Y";

                        lab高度测量工具数.Text = "Số Công cụ Đo Chiều cao";
                        lab高度工具索引.Text = "Chỉ số Công cụ Chiều cao";
                        lab高度一致性补偿.Text = "Bù trừ Độ nhất quán Chiều cao";
                        lab高度补偿.Text = "Bù trừ Chiều cao";
                        lab高度下限.Text = "Giới hạn Dưới Chiều cao";
                        lab高度上限.Text = "Giới hạn Trên Chiều cao";

                        lab平面度测量工具数.Text = "Số Công cụ Đo Độ phẳng";
                        lab平面度工具索引.Text = "Chỉ số Công cụ Độ phẳng";
                        lab平面度一致性补偿.Text = "Bù trừ Độ nhất quán Độ phẳng";
                        lab平面度补偿.Text = "Bù trừ Độ phẳng";
                        lab平面度下限.Text = "Giới hạn Dưới Độ phẳng";
                        lab平面度上限.Text = "Giới hạn Trên Độ phẳng";

                        lab配方索引号.Text = "Số Chỉ số Công thức";

                        // 导热膏相关
                        lab导热膏直径下限.Text = "Giới hạn Dưới Đường kính Mỡ nhiệt";
                        lab导热膏直径上限.Text = "Giới hạn Trên Đường kính Mỡ nhiệt";

                        lab导热膏长度下限.Text = "Giới hạn Dưới Chiều dài Mỡ nhiệt";
                        lab导热膏长度上限.Text = "Giới hạn Trên Chiều dài Mỡ nhiệt";

                        lab导热膏宽度下限.Text = "Giới hạn Dưới Chiều rộng Mỡ nhiệt";
                        lab导热膏宽度上限.Text = "Giới hạn Trên Chiều rộng Mỡ nhiệt";

                        lab导热膏面积下限.Text = "Giới hạn Dưới Diện tích Mỡ nhiệt";
                        lab导热膏面积上限.Text = "Giới hạn Trên Diện tích Mỡ nhiệt";

                        lab导热膏凹凸下限.Text = "Giới hạn Dưới Lỗ/Trụi Mỡ nhiệt";
                        lab导热膏凹凸上限.Text = "Giới hạn Trên Lỗ/Trụi Mỡ nhiệt";

                    }
                    break;
                case "繁体中文":
                    {
                        labCSV保存路径.Text = "CSV儲存路徑";
                        lab深度图保存路径.Text = "深度圖儲存路徑";
                        group圆形导热膏.Text = "圓型散熱圓形導熱膏";
                        group方形导热膏.Text = "方形導熱膏";
                        group高度测量.Text = "高度測量";
                        group平面度测量.Text = "平面度測量";
                        chkMES启用.Text = "MES啟用";
                        chk位置度数据保存.Text = "位置度數據儲存";
                        chk圆形导热膏.Text = "圓形導熱膏";
                        chk方形导热膏.Text = "方形導熱膏";
                        chk平面度数据保存.Text = "平面度數據儲存";
                        chk高度数据保存.Text = "高度數據儲存";

                        lab位置度上下限索引.Text = "位置度索引";
                        labX位置补偿.Text = "X位置補償";
                        labX下限.Text = "X下限";
                        labX上限.Text = "X上限";
                        labY位置补偿.Text = "Y位置補償";
                        labY下限.Text = "Y下限";
                        labY上限.Text = "Y上限";

                        lab高度测量工具数.Text = "高度測量工具數";
                        lab高度工具索引.Text = "高度工具索引";
                        lab高度一致性补偿.Text = "高度一致性補償";
                        lab高度补偿.Text = "高度補償";
                        lab高度下限.Text = "高度下限";
                        lab高度上限.Text = "高度上限";

                        lab平面度测量工具数.Text = "平面度測量工具數";
                        lab平面度工具索引.Text = "平面度工具索引";
                        lab平面度一致性补偿.Text = "平面度一致性補償";
                        lab平面度补偿.Text = "平面度補償";
                        lab平面度下限.Text = "平面度下限";
                        lab平面度上限.Text = "平面度上限";

                        lab配方索引号.Text = "配方索引號";

                        // 导热膏相关
                        lab导热膏直径下限.Text = "導熱膏直徑下限";
                        lab导热膏直径上限.Text = "導熱膏直徑上限";

                        lab导热膏长度下限.Text = "導熱膏長度下限";
                        lab导热膏长度上限.Text = "導熱膏長度上限";

                        lab导热膏宽度下限.Text = "導熱膏寬度下限";
                        lab导热膏宽度上限.Text = "導熱膏寬度上限";

                        lab导热膏面积下限.Text = "導熱膏面積下限";
                        lab导热膏面积上限.Text = "導熱膏面積上限";

                        lab导热膏凹凸下限.Text = "導熱膏凹凸下限";
                        lab导热膏凹凸上限.Text = "導熱膏凹凸上限";

                    }
                    break;
            }
        }

        private void num高度一致性补偿_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("高度一致性补偿值", Parameters.detectParams.m高度一致性补偿.ToString("f4"), ((double)num高度一致性补偿.Value).ToString("f4"));
            Parameters.detectParams.m高度一致性补偿 = (double)num高度一致性补偿.Value;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m方形导热膏 = !chk圆形导热膏.Checked;
            chk方形导热膏.Checked = !chk圆形导热膏.Checked;         
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Parameters.detectParams.m方形导热膏 = chk方形导热膏.Checked;
            chk圆形导热膏.Checked = !chk方形导热膏.Checked;
        }

        private void tbx_CSVPath_TextChanged(object sender, EventArgs e)
        {

        }

        private void num平面度一致性补偿_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("平面度一致性补偿值", Parameters.detectParams.m平面度一致性补偿.ToString("f4"), ((double)num平面度一致性补偿.Value).ToString("f4"));
            Parameters.detectParams.m平面度一致性补偿 = (double)num平面度一致性补偿.Value;
        }


        private void num导热膏直径下限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏直径下限", Parameters.detectParams.m检测规格下限[0].ToString("f4"), ((double)num导热膏直径下限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格下限[0] = (double)num导热膏直径下限.Value;
        }

        private void num导热膏直径上限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏直径上限", Parameters.detectParams.m检测规格上限[0].ToString("f4"), ((double)num导热膏直径上限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格上限[0] = (double)num导热膏直径上限.Value;
        }

        private void num导热膏长度下限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏长度下限", Parameters.detectParams.m检测规格下限[1].ToString("f4"), ((double)num导热膏长度下限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格下限[1] = (double)num导热膏长度下限.Value;
        }

        private void num导热膏长度上限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏长度上限", Parameters.detectParams.m检测规格上限[1].ToString("f4"), ((double)num导热膏长度上限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格上限[1] = (double)num导热膏长度上限.Value;
        }

        private void num导热膏宽度下限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏宽度下限", Parameters.detectParams.m检测规格下限[2].ToString("f4"), ((double)num导热膏宽度下限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格下限[2] = (double)num导热膏宽度下限.Value;
        }

        private void num导热膏宽度上限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏宽度上限", Parameters.detectParams.m检测规格上限[2].ToString("f4"), ((double)num导热膏宽度上限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格上限[2] = (double)num导热膏宽度上限.Value;
        }

        private void num导热膏面积下限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏面积下限", Parameters.detectParams.m检测规格下限[3].ToString("f4"), ((double)num导热膏面积下限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格下限[3] = (double)num导热膏面积下限.Value;
        }

        private void num导热膏面积上限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏面积上限", Parameters.detectParams.m检测规格上限[3].ToString("f4"), ((double)num导热膏面积上限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格上限[3] = (double)num导热膏面积上限.Value;
        }

        private void num导热膏凹凸下限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏凹凸下限", Parameters.detectParams.m检测规格下限[4].ToString("f4"), ((double)num导热膏凹凸下限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格下限[4] = (double)num导热膏凹凸下限.Value;
        }

        private void num导热膏凹凸上限_ValueChanged(object sender, EventArgs e)
        {
            Frm_主窗体.logger.InfoModify("导热膏凹凸上限", Parameters.detectParams.m检测规格上限[4].ToString("f4"), ((double)num导热膏凹凸上限.Value).ToString("f4"));
            Parameters.detectParams.m检测规格上限[4] = (double)num导热膏凹凸上限.Value;
        }
    }
}
