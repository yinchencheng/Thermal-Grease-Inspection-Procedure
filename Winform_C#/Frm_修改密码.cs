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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace 昆山曼赫电子科技
{
    /// <summary>
    /// 语言类型枚举（简体/英文/繁体/泰语/越语）
    /// </summary>

    public partial class Frm_修改密码 : Form
    {
        private string currentUsername;
        // 构造函数2：指定语言，对接全局语言配置
        public Frm_修改密码(string username)
        {
            InitializeComponent();
            currentUsername = username;
            lblCurrentUser.Text = $"{username}";
            UpdateUILanguage();
        }

        #region 核心：多语言切换主方法
        /// <summary>
        /// 更新界面所有控件的语言文本
        /// </summary>
        /// <param name="language">目标语言</param>
        private void UpdateUILanguage()
        {

            switch (Parameters.systemParam._Language)
            {
                case "英语":
                    SetUI_English();
                    break;
                case "繁体中文":
                    SetUI_TraditionalChinese();
                    break;
                case "泰语":
                    SetUI_Thai();
                    break;
                case "越语":
                    SetUI_Vietnamese();
                    break;
                default:
                    SetUI_SimplifiedChinese();
                    break;
            }
        }
        #endregion

        #region 各语言界面文本配置（窗体/标签/按钮）
        /// <summary>
        /// 简体中文界面
        /// </summary>
        private void SetUI_SimplifiedChinese()
        {
            this.Text = "修改密码";
            label4.Text = "当前用户：";
            label1.Text = "原密码：";
            label2.Text = "新密码：";
            label3.Text = "确认密码：";
            btnSave.Text = "保存";
            btnCancel.Text = "取消";
        }

        /// <summary>
        /// 英文界面
        /// </summary>
        private void SetUI_English()
        {
            this.Text = "Change Password";
            label4.Text = "Current User：";
            label1.Text = "Old Password：";
            label2.Text = "New Password：";
            label3.Text = "Confirm Password：";
            btnSave.Text = "Save";
            btnCancel.Text = "Cancel";
        }

        /// <summary>
        /// 繁体中文界面
        /// </summary>
        private void SetUI_TraditionalChinese()
        {
            this.Text = "修改密碼";
            label4.Text = "當前用戶：";
            label1.Text = "原密碼：";
            label2.Text = "新密碼：";
            label3.Text = "確認密碼：";
            btnSave.Text = "儲存";
            btnCancel.Text = "取消";
        }

        /// <summary>
        /// 泰语界面
        /// </summary>
        private void SetUI_Thai()
        {
            this.Text = "เปลี่ยนรหัสผ่าน";
            label4.Text = "ผู้ใช้ปัจจุบัน：";
            label1.Text = "รหัสผ่านเดิม：";
            label2.Text = "รหัสผ่านใหม่：";
            label3.Text = "ยืนยันรหัสผ่าน：";
            btnSave.Text = "บันทึก";
            btnCancel.Text = "ยกเลิก";
        }

        /// <summary>
        /// 越语界面
        /// </summary>
        private void SetUI_Vietnamese()
        {
            this.Text = "Thay Đổi Mật Khẩu";
            label4.Text = "Người Dùng Hiện Tại：";
            label1.Text = "Mật Khẩu Cũ：";
            label2.Text = "Mật Khẩu Mới：";
            label3.Text = "Xác Nhận Mật Khẩu：";
            btnSave.Text = "Lưu";
            btnCancel.Text = "Hủy";
        }
        #endregion

        #region 多语言提示文本获取（弹窗/提示）- 兼容C#7.3传统switch
        /// <summary>
        /// 根据语言和关键字获取提示文本
        /// </summary>
        /// <param name="textKey">文本关键字</param>
        /// <returns>对应语言的文本</returns>
        private string GetLangText(string textKey)
        {
            string resultText = textKey;
            switch (Parameters.systemParam._Language)
            {
                case "英语":
                    switch (textKey)
                    {
                        case "EmptyOldPwd": resultText = "Please enter old password"; break;
                        case "EmptyNewPwd": resultText = "Please enter new password"; break;
                        case "PwdNotMatch": resultText = "The two new passwords do not match"; break;
                        case "OldPwdError": resultText = "Old password is incorrect"; break;
                        case "PwdChangeSuccess": resultText = "Password changed successfully"; break;
                        case "PwdChangeFail": resultText = "Failed to change password"; break;
                        case "Tip": resultText = "Prompt"; break;
                        case "Error": resultText = "Error"; break;
                        case "Info": resultText = "Information"; break;
                    }
                    break;
                case "繁体中文":
                    switch (textKey)
                    {
                        case "EmptyOldPwd": resultText = "請輸入原密碼"; break;
                        case "EmptyNewPwd": resultText = "請輸入新密碼"; break;
                        case "PwdNotMatch": resultText = "兩次輸入的新密碼不一致"; break;
                        case "OldPwdError": resultText = "原密碼錯誤"; break;
                        case "PwdChangeSuccess": resultText = "密碼修改成功"; break;
                        case "PwdChangeFail": resultText = "密碼修改失敗"; break;
                        case "Tip": resultText = "提示"; break;
                        case "Error": resultText = "錯誤"; break;
                        case "Info": resultText = "提示"; break;
                    }
                    break;
                case "泰语":
                    switch (textKey)
                    {
                        case "EmptyOldPwd": resultText = "กรุณากรอกรหัสผ่านเดิม"; break;
                        case "EmptyNewPwd": resultText = "กรุณากรอกรหัสผ่านใหม่"; break;
                        case "PwdNotMatch": resultText = "รหัสผ่านใหม่สองครั้งไม่ตรงกัน"; break;
                        case "OldPwdError": resultText = "รหัสผ่านเดิมไม่ถูกต้อง"; break;
                        case "PwdChangeSuccess": resultText = "เปลี่ยนรหัสผ่านสำเร็จ"; break;
                        case "PwdChangeFail": resultText = "เปลี่ยนรหัสผ่านล้มเหลว"; break;
                        case "Tip": resultText = "แจ้งเตือน"; break;
                        case "Error": resultText = "ข้อผิดพลาด"; break;
                        case "Info": resultText = "ข้อมูล"; break;
                    }
                    break;
                case "越语":
                    switch (textKey)
                    {
                        case "EmptyOldPwd": resultText = "Vui lòng nhập mật khẩu cũ"; break;
                        case "EmptyNewPwd": resultText = "Vui lòng nhập mật khẩu mới"; break;
                        case "PwdNotMatch": resultText = "Hai mật khẩu mới không khớp"; break;
                        case "OldPwdError": resultText = "Mật khẩu cũ không đúng"; break;
                        case "PwdChangeSuccess": resultText = "Thay đổi mật khẩu thành công"; break;
                        case "PwdChangeFail": resultText = "Thay đổi mật khẩu thất bại"; break;
                        case "Tip": resultText = "Thông Báo"; break;
                        case "Error": resultText = "Lỗi"; break;
                        case "Info": resultText = "Thông Tin"; break;
                    }
                    break;
                default:
                    switch (textKey)
                    {
                        case "EmptyOldPwd": resultText = "请输入原密码"; break;
                        case "EmptyNewPwd": resultText = "请输入新密码"; break;
                        case "PwdNotMatch": resultText = "两次输入的新密码不一致"; break;
                        case "OldPwdError": resultText = "原密码错误"; break;
                        case "PwdChangeSuccess": resultText = "密码修改成功"; break;
                        case "PwdChangeFail": resultText = "密码修改失败"; break;
                        case "Tip": resultText = "提示"; break;
                        case "Error": resultText = "错误"; break;
                        case "Info": resultText = "提示"; break;
                    }
                    break;
            }
            return resultText;
        }
        #endregion

        #region 业务逻辑（多语言弹窗适配）
        private void btnSave_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOldPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // 空值验证-多语言提示
            if (string.IsNullOrEmpty(oldPassword))
            {
                MessageBox.Show(GetLangText("EmptyOldPwd"), GetLangText("Tip"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show(GetLangText("EmptyNewPwd"), GetLangText("Tip"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 密码一致性验证
            if (newPassword != confirmPassword)
            {
                MessageBox.Show(GetLangText("PwdNotMatch"), GetLangText("Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // 原密码正确性验证
            string role = DBHelper.ValidateUser(currentUsername, oldPassword);
            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show(GetLangText("OldPwdError"), GetLangText("Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // 修改密码操作
            if (DBHelper.ChangePassword(currentUsername, newPassword))
            {
                MessageBox.Show(GetLangText("PwdChangeSuccess"), GetLangText("Info"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(GetLangText("PwdChangeFail"), GetLangText("Error"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region 对外公共方法：运行时切换语言
        /// <summary>
        /// 外部调用切换当前窗体语言
        /// </summary>
        /// <param name="language">目标语言</param>
        //public void SwitchLanguage(LanguageType language)
        //{
        //    UpdateUILanguage(language);
        //}
        #endregion
    }
}
