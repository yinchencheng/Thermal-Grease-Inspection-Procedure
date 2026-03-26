using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LjDevExt;

namespace LjdSampleWrapper
{
    internal partial class JudgeDetail : UserControl
    {
        public event PropertyValueChangedEventHandler ValueChanged;
        public JudgeDetail()
        {
            InitializeComponent();
            UpdateView();
        }
        public bool Editable
        {
            get => this.Enabled;
            set { this.Enabled = value; }
        }
        private bool Judgeable => Judgement != null && Judgement.IsEnable;
        public LResultJudge Judgement { get; private set; } = null;
        public void SetJudgement(LResultJudge judgement,bool allowEdit)
        {
            Judgement = judgement;
            Editable = Judgeable && allowEdit;
            UpdateView();
        }
        private bool Updating = false;
        private void UpdateView()
        {
            Updating = true;
            if (Judgeable)
            {
                tbx_Name.Text = Judgement.ResultName;
                bool judgeable = Judgement.Value != null &&
                    Judgement.Value.Type != LValueDataType.Bool;
                cbx_UseLowLimit.Visible = judgeable;
                cbx_UseUpLimit.Visible = judgeable;
                tbx_LowLimit.Visible = judgeable;
                tbx_HiLimit.Visible = judgeable;
                int decimalPalces = judgeable && Judgement.Value.Type == LValueDataType.Integer ? 0 : 3;
                tbx_LowLimit.DecimalPlaces = decimalPalces;
                tbx_HiLimit.DecimalPlaces = decimalPalces;
                cbx_UseLowLimit.Checked = !double.IsNaN(Judgement.LowLimit);
                cbx_UseUpLimit.Checked = !double.IsNaN(Judgement.UpLimit);
                tbx_LowLimit.Enabled = cbx_UseLowLimit.Checked;
                tbx_LowLimit.Value = cbx_UseLowLimit.Checked ? ((decimal)Judgement.LowLimit) : -5;
                tbx_HiLimit.Enabled = cbx_UseUpLimit.Checked;
                tbx_HiLimit.Value = cbx_UseUpLimit.Checked ? ((decimal)Judgement.UpLimit) : 5;
                lbl_VarName.Text = Judgement.ResultItemCode;
                tip.SetTip(lbl_VarName,lbl_VarName.Text);
                lbl_ValueText.Text = Judgement.Value != null ? Judgement.Value.ToString() : "";
                lbl_Judge.Text = Judgement.Judgement == LJudgementStatus.OK ? "OK" : "NG";
                lbl_Judge.BackColor = Judgement.Judgement == LJudgementStatus.OK ? Color.LimeGreen : Color.Red;
                tip.SetTip(lbl_Judge, Judgement.Judgement.ToString());
            }
            else
            {
                Editable = false;
                tbx_Name.Text = "";
                cbx_UseLowLimit.Checked = false;
                cbx_UseUpLimit.Checked = false;
                tbx_LowLimit.Value = -5;
                tbx_HiLimit.Value = 5;
                lbl_ValueText.Text = "";
                lbl_Judge.Text = "--";
                lbl_Judge.BackColor = Color.Silver;
                lbl_VarName.Text = "";
                tip.SetTip(lbl_Judge, "");
            }
            Updating = false;
        }
        private void tbx_Name_TextChanged(object sender, EventArgs e)
        {
            if(!Updating && Judgeable && !string.IsNullOrEmpty(tbx_Name.Text))
            {
                Judgement.ResultName = tbx_Name.Text.Replace(",","_");
                ValueChanged(this, null);
            }
        }
        private void cbx_UseLowLimit_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (!Updating && Judgeable)
            {
                tbx_LowLimit.Enabled = cbx_UseLowLimit.Checked;
                Judgement.UpdateLimit(cbx_UseLowLimit.Checked ? ((double)tbx_LowLimit.Value) : double.NaN,Judgement.UpLimit);
                ValueChanged(this, null);
                UpdateView();
            }
        }
        private void tbx_HiLimit_ValueChanged(object sender, AntdUI.DecimalEventArgs e)
        {
            if (!Updating && Judgeable)
            {
                Judgement.UpdateLimit(Judgement.LowLimit, (double)tbx_HiLimit.Value);
                ValueChanged(this, null);
                UpdateView();
            }
        }
        private void tbx_LowLimit_ValueChanged(object sender, AntdUI.DecimalEventArgs e)
        {
            if (!Updating && Judgeable)
            {
                Judgement.UpdateLimit((double)tbx_LowLimit.Value, Judgement.UpLimit);
                ValueChanged(this, null);
                UpdateView();
            }
        }
        private void cbx_UseUpLimit_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (!Updating && Judgeable)
            {
                tbx_HiLimit.Enabled = cbx_UseUpLimit.Checked;
                Judgement.UpdateLimit(Judgement.LowLimit, cbx_UseUpLimit.Checked ? ((double)tbx_HiLimit.Value) : double.NaN);
                ValueChanged(this, null);
                UpdateView();
            }
        }
    }
}
