using System;
using System.Windows;
using System.Windows.Controls;

namespace 昆山曼赫电子科技
{
    /// <summary>
    /// Wpf_检测判定.xaml 的交互逻辑
    /// </summary>
    public partial class Wpf_检测判定 : Window
    {
        public Wpf_检测判定()
        {
            InitializeComponent();
            InitControls();
        }

        private void InitControls()
        {
            // 初始化路径设置
            tbx_CSVPath.Text = Parameters.communication.CSVSavePath;
            tbx_RawImgPath.Text = Parameters.communication.ImagePath;

            // 初始化位置度索引下拉框
            comboBox2.Items.AddRange(new object[] { "位置度1", "位置度2", "位置度3", "位置度4" });
            comboBox2.SelectedIndex = 0;

            // 初始化高度工具索引和平面度补偿下拉框
            for (int i = 0; i < 10; i++)
            {
                comboBox1.Items.Add(i.ToString());
                cmb平面度补偿.Items.Add(i.ToString());
            }
            comboBox1.SelectedIndex = 0;
            cmb平面度补偿.SelectedIndex = 0;

            // 初始化圆形/方形导热膏选择
            if (Parameters.detectParams.m方形导热膏)
            {
                chk方形导热膏.IsChecked = true;
            }
            else
            {
                chk圆形导热膏.IsChecked = true;
            }

            // 初始化位置度相关参数
            m位置补偿1.Text = Parameters.detectParams.m位置补偿[0].ToString("f5");
            m位置补偿2.Text = Parameters.detectParams.m位置补偿[1].ToString("f5");
            numX下限min.Text = Parameters.detectParams.m位置度下限[4].ToString("f3");
            numX上限max.Text = Parameters.detectParams.m位置度上限[4].ToString("f3");
            numY下限min.Text = Parameters.detectParams.m位置度下限[5].ToString("f3");
            numY上限max.Text = Parameters.detectParams.m位置度上限[5].ToString("f3");

            // 初始化高度测量相关参数
            num高度测量点数.Text = Parameters.detectParams.m高度测量数.ToString();
            num高度补偿.Text = Parameters.detectParams.m高度补偿[0].ToString("f3");
            num高度MIN.Text = Parameters.detectParams.m高度下限.ToString("f3");
            num高度MAX.Text = Parameters.detectParams.m高度上限.ToString("f3");
            num高度一致性补偿.Text = Parameters.detectParams.m高度一致性补偿.ToString("f4");

            // 初始化平面度测量相关参数
            num平面度测量点数.Text = Parameters.detectParams.m平面度测量数.ToString();
            num平面度补偿.Text = Parameters.detectParams.m平面度补偿[0].ToString("f3");
            num平面度MIN.Text = Parameters.detectParams.m平面度下限.ToString("f3");
            num平面度MAX.Text = Parameters.detectParams.m平面度上限.ToString("f3");
            num平面度一致性补偿.Text = Parameters.detectParams.m平面度一致性补偿.ToString("f4");

            // 初始化导热膏相关参数
            num导热膏直径下限.Text = Parameters.detectParams.m检测规格下限[0].ToString("f3");
            num导热膏直径上限.Text = Parameters.detectParams.m检测规格上限[0].ToString("f3");
            num导热膏长度下限.Text = Parameters.detectParams.m检测规格下限[1].ToString("f3");
            num导热膏长度上限.Text = Parameters.detectParams.m检测规格上限[1].ToString("f3");
            num导热膏宽度下限.Text = Parameters.detectParams.m检测规格下限[2].ToString("f3");
            num导热膏宽度上限.Text = Parameters.detectParams.m检测规格上限[2].ToString("f3");
            num导热膏面积下限.Text = Parameters.detectParams.m检测规格下限[3].ToString("f3");
            num导热膏面积上限.Text = Parameters.detectParams.m检测规格上限[3].ToString("f3");
            num导热膏凹凸下限.Text = Parameters.detectParams.m检测规格下限[4].ToString("f3");
            num导热膏凹凸上限.Text = Parameters.detectParams.m检测规格上限[4].ToString("f3");

            // 初始化同心度参数
            numericUpDown4.Text = Parameters.detectParams.m位置度上限[9].ToString("f3");

            // 初始化配方索引号
            numericUpDown3.Text = Parameters.detectParams.m配方索引.ToString();

            // 初始化选项设置
            chk位置度数据保存.IsChecked = Parameters.detectParams.m位置度数据保存;
            chk高度数据保存.IsChecked = Parameters.detectParams.m高度数据保存;
            chk平面度数据保存.IsChecked = Parameters.detectParams.m平面度数据保存;
            chkMES启用.IsChecked = Parameters.systemParam.mes启用;
        }

        // 保存按钮点击事件
        private void button2_Click(object sender, RoutedEventArgs e)
        {
            Parameters.communication.CSVSavePath = tbx_CSVPath.Text;
            Parameters.communication.ImagePath = tbx_RawImgPath.Text;
            Parameters.SaveConfig();
            MessageBox.Show("保存成功！");
        }

        // 刷新按钮点击事件
        private void button1_Click_2(object sender, RoutedEventArgs e)
        {
            InitControls();
            MessageBox.Show("刷新成功！");
        }

        // 圆形导热膏单选按钮点击事件
        private void radioButton1_CheckedChanged(object sender, RoutedEventArgs e)
        {
            Parameters.detectParams.m方形导热膏 = !chk圆形导热膏.IsChecked.Value;
        }

        // 方形导热膏单选按钮点击事件
        private void radioButton2_CheckedChanged(object sender, RoutedEventArgs e)
        {
            Parameters.detectParams.m方形导热膏 = chk方形导热膏.IsChecked.Value;
        }

        // 位置度数据保存复选框点击事件
        private void checkBox1_CheckedChanged(object sender, RoutedEventArgs e)
        {
            Parameters.detectParams.m位置度数据保存 = chk位置度数据保存.IsChecked.Value;
        }

        // 高度数据保存复选框点击事件
        private void checkBox2_CheckedChanged(object sender, RoutedEventArgs e)
        {
            Parameters.detectParams.m高度数据保存 = chk高度数据保存.IsChecked.Value;
        }

        // 平面度数据保存复选框点击事件
        private void checkBox3_CheckedChanged(object sender, RoutedEventArgs e)
        {
            Parameters.detectParams.m平面度数据保存 = chk平面度数据保存.IsChecked.Value;
        }

        // MES启用复选框点击事件
        private void checkBox4_CheckedChanged(object sender, RoutedEventArgs e)
        {
            Parameters.systemParam.mes启用 = chkMES启用.IsChecked.Value;
        }

        // 位置度索引下拉框选择事件
        private void comboBox2_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {
            // 实现位置度索引切换逻辑
        }

        // 高度工具索引下拉框选择事件
        private void comboBox1_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {
            // 实现高度工具索引切换逻辑
        }

        // 平面度补偿下拉框选择事件
        private void cmb平面度补偿_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {
            // 实现平面度补偿切换逻辑
        }

        // X位置补偿值改变事件
        private void m位置补偿1_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(m位置补偿1.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("X位置补偿值", Parameters.detectParams.m位置补偿[0].ToString("f5"), value.ToString("f5"));
                Parameters.detectParams.m位置补偿[0] = value;
            }
        }

        // Y位置补偿值改变事件
        private void m位置补偿2_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(m位置补偿2.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("Y位置补偿值", Parameters.detectParams.m位置补偿[1].ToString("f5"), value.ToString("f5"));
                Parameters.detectParams.m位置补偿[1] = value;
            }
        }

        // X下限值改变事件
        private void numX下限min_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(numX下限min.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("X下限值", Parameters.detectParams.m位置度下限[4].ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m位置度下限[4] = value;
            }
        }

        // X上限值改变事件
        private void numX上限max_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(numX上限max.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("X上限值", Parameters.detectParams.m位置度上限[4].ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m位置度上限[4] = value;
            }
        }

        // Y下限值改变事件
        private void numY下限min_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(numY下限min.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("Y下限值", Parameters.detectParams.m位置度下限[5].ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m位置度下限[5] = value;
            }
        }

        // Y上限值改变事件
        private void numY上限max_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(numY上限max.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("Y上限值", Parameters.detectParams.m位置度上限[5].ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m位置度上限[5] = value;
            }
        }

        // 高度测量点数改变事件
        private void num高度测量点数_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(num高度测量点数.Text, out int value))
            {
                Frm_主窗体.logger.InfoModify("高度测量点数", Parameters.detectParams.m高度测量数.ToString(), value.ToString());
                Parameters.detectParams.m高度测量数 = value;
            }
        }

        // 平面度测量点数改变事件
        private void num平面度测量点数_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(num平面度测量点数.Text, out int value))
            {
                Frm_主窗体.logger.InfoModify("平面度测量点数", Parameters.detectParams.m平面度测量数.ToString(), value.ToString());
                Parameters.detectParams.m平面度测量数 = value;
            }
        }

        // 高度补偿值改变事件
        private void numericUpDown1_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num高度补偿.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("高度补偿值", Parameters.detectParams.m高度补偿[0].ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m高度补偿[0] = value;
            }
        }

        // 平面度补偿值改变事件
        private void numericUpDown2_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num平面度补偿.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("平面度补偿值", Parameters.detectParams.m平面度补偿[0].ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m平面度补偿[0] = value;
            }
        }

        // 高度下限值改变事件
        private void num高度MIN_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num高度MIN.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("高度下限值", Parameters.detectParams.m高度下限.ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m高度下限 = value;
            }
        }

        // 高度上限值改变事件
        private void num高度MAX_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num高度MAX.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("高度上限值", Parameters.detectParams.m高度上限.ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m高度上限 = value;
            }
        }

        // 平面度下限值改变事件
        private void num平面度MIN_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num平面度MIN.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("平面度下限值", Parameters.detectParams.m平面度下限.ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m平面度下限 = value;
            }
        }

        // 平面度上限值改变事件
        private void num平面度MAX_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num平面度MAX.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("平面度上限值", Parameters.detectParams.m平面度上限.ToString("f3"), value.ToString("f3"));
                Parameters.detectParams.m平面度上限 = value;
            }
        }

        // 高度一致性补偿值改变事件
        private void num高度一致性补偿_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num高度一致性补偿.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("高度一致性补偿值", Parameters.detectParams.m高度一致性补偿.ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m高度一致性补偿 = value;
            }
        }

        // 平面度一致性补偿值改变事件
        private void num平面度一致性补偿_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num平面度一致性补偿.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("平面度一致性补偿值", Parameters.detectParams.m平面度一致性补偿.ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m平面度一致性补偿 = value;
            }
        }

        // 配方索引号改变事件
        private void numericUpDown3_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(numericUpDown3.Text, out int value))
            {
                Frm_主窗体.logger.InfoModify("配方索引号", Parameters.detectParams.m配方索引.ToString(), value.ToString());
                Parameters.detectParams.m配方索引 = value;
            }
        }

        // 同心度值改变事件
        private void numericUpDown4_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(numericUpDown4.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("同心度上限", Parameters.detectParams.m位置度上限[9].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m位置度上限[9] = value;
            }
        }

        // 导热膏直径下限值改变事件
        private void num导热膏直径下限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏直径下限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏直径下限", Parameters.detectParams.m检测规格下限[0].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格下限[0] = value;
            }
        }

        // 导热膏直径上限值改变事件
        private void num导热膏直径上限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏直径上限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏直径上限", Parameters.detectParams.m检测规格上限[0].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格上限[0] = value;
            }
        }

        // 导热膏长度下限值改变事件
        private void num导热膏长度下限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏长度下限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏长度下限", Parameters.detectParams.m检测规格下限[1].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格下限[1] = value;
            }
        }

        // 导热膏长度上限值改变事件
        private void num导热膏长度上限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏长度上限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏长度上限", Parameters.detectParams.m检测规格上限[1].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格上限[1] = value;
            }
        }

        // 导热膏宽度下限值改变事件
        private void num导热膏宽度下限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏宽度下限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏宽度下限", Parameters.detectParams.m检测规格下限[2].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格下限[2] = value;
            }
        }

        // 导热膏宽度上限值改变事件
        private void num导热膏宽度上限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏宽度上限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏宽度上限", Parameters.detectParams.m检测规格上限[2].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格上限[2] = value;
            }
        }

        // 导热膏面积下限值改变事件
        private void num导热膏面积下限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏面积下限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏面积下限", Parameters.detectParams.m检测规格下限[3].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格下限[3] = value;
            }
        }

        // 导热膏面积上限值改变事件
        private void num导热膏面积上限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏面积上限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏面积上限", Parameters.detectParams.m检测规格上限[3].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格上限[3] = value;
            }
        }

        // 导热膏凹凸下限值改变事件
        private void num导热膏凹凸下限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏凹凸下限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏凹凸下限", Parameters.detectParams.m检测规格下限[4].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格下限[4] = value;
            }
        }

        // 导热膏凹凸上限值改变事件
        private void num导热膏凹凸上限_ValueChanged(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(num导热膏凹凸上限.Text, out double value))
            {
                Frm_主窗体.logger.InfoModify("导热膏凹凸上限", Parameters.detectParams.m检测规格上限[4].ToString("f4"), value.ToString("f4"));
                Parameters.detectParams.m检测规格上限[4] = value;
            }
        }

        // CSV路径文本改变事件
        private void tbx_CSVPath_TextChanged(object sender, TextChangedEventArgs e)
        {
            // 实现CSV路径文本改变逻辑
        }
    }
}