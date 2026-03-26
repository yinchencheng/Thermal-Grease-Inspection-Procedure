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
    public partial class Frm_MesApi : Form
    {
        public Frm_MesApi()
        {
            InitializeComponent();

            mesUrl.Text = Parameters.communication.mesurl;
            checkroute.Text = Parameters.communication.snCheckApi;
            updatesfc.Text = Parameters.communication.updatesfcApi;
            upload.Text = Parameters.communication.dataLoadApi;
            getsetting.Text = Parameters.communication.setDownApi;
            switch (Frm_主窗体.currentUserRole)
            {
                case "管理员":
                    {
                        mesUrl.Enabled = true;
                        checkroute.Enabled = true;
                        updatesfc.Enabled = true;
                        upload.Enabled = true;
                        getsetting.Enabled = true;
                    }
                    break;
                case "开发员":
                    {
                        mesUrl.Enabled = true;
                        checkroute.Enabled = true;
                        updatesfc.Enabled = true;
                        upload.Enabled = true;
                        getsetting.Enabled = true;
                    }
                    break;
                case "调试员":
                    {
                        mesUrl.Enabled = true;
                        checkroute.Enabled = true;
                        updatesfc.Enabled = true;
                        upload.Enabled = true;
                        getsetting.Enabled = false;
                    }
                    break;
                case "操作员":
                    {
                        mesUrl.Enabled = true;
                        checkroute.Enabled = false;
                        updatesfc.Enabled = true;
                        upload.Enabled = false;
                        getsetting.Enabled = false;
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
            Parameters.communication.mesurl = mesUrl.Text;
            Parameters.communication.snCheckApi = checkroute.Text;
            Parameters.communication.updatesfcApi = updatesfc.Text;
            Parameters.communication.dataLoadApi = upload.Text;
            Parameters.communication.setDownApi = getsetting.Text;
            XMLHelper.serialize<Parameters.Communication>(Parameters.communication, "Parameters/Communication.xml");
            this.Close();
        }

        private void 检测参数设置_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (MessageBox.Show("是否保存配置文件？", "保存提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Parameters.communication.mesurl = mesUrl.Text;
                Parameters.communication.snCheckApi = checkroute.Text;
                Parameters.communication.updatesfcApi = updatesfc.Text;
                Parameters.communication.dataLoadApi = upload.Text;
                Parameters.communication.setDownApi = getsetting.Text;
                XMLHelper.serialize<Parameters.Communication>(Parameters.communication, "Parameters/Communication.xml");
            }
        }
    }
}
