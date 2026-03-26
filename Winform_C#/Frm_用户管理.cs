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
    public partial class Frm_用户管理 : Form
    {
        // 构造函数1：默认初始化（自动读取全局语言）
        public Frm_用户管理()
        {
            InitializeComponent();
            // 初始化界面语言（直接对接全局变量）
            UpdateUILanguage();
        }

        #region 核心：多语言切换主方法（直接对接Parameters.systemParam._Language）
        /// <summary>
        /// 更新界面所有控件的语言文本（读取全局语言变量自动切换）
        /// </summary>
        private void UpdateUILanguage()
        {
            // 直接使用全局语言变量判断，无额外定义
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
                default: // 默认简体中文
                    SetUI_SimplifiedChinese();
                    break;
            }
            // 同步更新角色下拉框多语言选项
            UpdateRoleComboBox();
        }
        #endregion

        #region 各语言界面文本配置（窗体/标签/按钮）
        /// <summary>
        /// 简体中文界面
        /// </summary>
        private void SetUI_SimplifiedChinese()
        {
            this.Text = "用户管理";
            label1.Text = "用户名：";
            label2.Text = "密码：";
            label3.Text = "确认密码：";
            label4.Text = "用户角色：";
            btnSave.Text = "新增用户";
            btnCancel.Text = "关闭";
            button1.Text = "删除用户";
        }

        /// <summary>
        /// 英语界面
        /// </summary>
        private void SetUI_English()
        {
            this.Text = "User Management";
            label1.Text = "User Name：";
            label2.Text = "Password：";
            label3.Text = "Confirm Password：";
            label4.Text = "User Role：";
            btnSave.Text = "Add User";
            btnCancel.Text = "Close";
            button1.Text = "Delete User";
        }

        /// <summary>
        /// 繁体中文界面
        /// </summary>
        private void SetUI_TraditionalChinese()
        {
            this.Text = "用戶管理";
            label1.Text = "用戶名：";
            label2.Text = "密碼：";
            label3.Text = "確認密碼：";
            label4.Text = "用戶角色：";
            btnSave.Text = "新增用戶";
            btnCancel.Text = "關閉";
            button1.Text = "刪除用戶";
        }

        /// <summary>
        /// 泰语界面
        /// </summary>
        private void SetUI_Thai()
        {
            this.Text = "การจัดการผู้ใช้";
            label1.Text = "ชื่อผู้ใช้：";
            label2.Text = "รหัสผ่าน：";
            label3.Text = "ยืนยันรหัสผ่าน：";
            label4.Text = "บทบาทผู้ใช้：";
            btnSave.Text = "เพิ่มผู้ใช้";
            btnCancel.Text = "ปิด";
            button1.Text = "ลบผู้ใช้";
        }

        /// <summary>
        /// 越语界面
        /// </summary>
        private void SetUI_Vietnamese()
        {
            this.Text = "Quản Lý Người Dùng";
            label1.Text = "Tên Người Dùng：";
            label2.Text = "Mật Khẩu：";
            label3.Text = "Xác Nhận Mật Khẩu：";
            label4.Text = "Vai Trò Người Dùng：";
            btnSave.Text = "Thêm Người Dùng";
            btnCancel.Text = "Đóng";
            button1.Text = "Xóa Người Dùng";
        }
        #endregion

        #region 多语言角色下拉框（联动全局语言，无额外定义）
        /// <summary>
        /// 更新用户角色下拉框选项（根据全局语言自动切换）
        /// </summary>
        private void UpdateRoleComboBox()
        {
            // 保留当前选中项，切换语言不丢失选择
            string selectedRole = comboBox1.SelectedItem?.ToString();
            comboBox1.Items.Clear();

            // 直接根据全局语言变量加载对应语言的角色选项
            switch (Parameters.systemParam._Language)
            {
                case "英语":
                    comboBox1.Items.AddRange(new string[] { "Admin", "Developer", "Operator", "Viewer" });
                    break;
                case "繁体中文":
                    comboBox1.Items.AddRange(new string[] { "管理員", "開發員", "操作員", "查看員" });
                    break;
                case "泰语":
                    comboBox1.Items.AddRange(new string[] { "ผู้ดูแลระบบ", "นักพัฒนา", "ผู้ปฏิบัติงาน", "ผู้มองหา" });
                    break;
                case "越语":
                    comboBox1.Items.AddRange(new string[] { "Quản Trị Viên", "Lập Trình Viên", "Nhân Viên Thực Hiện", "Người Xem" });
                    break;
                default: // 简体中文
                    comboBox1.Items.AddRange(new string[] { "管理员", "开发员", "操作员", "查看员" });
                    break;
            }

            // 恢复选中项（匹配当前语言的选项文本）
            if (!string.IsNullOrEmpty(selectedRole) && comboBox1.Items.Contains(selectedRole))
            {
                comboBox1.SelectedItem = selectedRole;
            }
            else if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }
        #endregion

        #region 多语言提示文本（弹窗专用，直接对接全局语言，无额外定义）
        /// <summary>
        /// 获取多语言提示文本（根据全局语言自动匹配）
        /// </summary>
        /// <param name="textKey">内部标识关键字</param>
        /// <returns>对应语言的提示文本</returns>
        private string GetLangText(string textKey)
        {
            string result = textKey;
            // 直接使用全局语言变量判断，无枚举/额外定义
            switch (Parameters.systemParam._Language)
            {
                case "英语":
                    switch (textKey)
                    {
                        case "EmptyUserName": result = "Please enter user name"; break;
                        case "EmptyPwd": result = "Please enter password"; break;
                        case "PwdNotMatch": result = "The two passwords do not match"; break;
                        case "AddUserSuccess": result = "User added successfully"; break;
                        case "AddUserFail": result = "Failed to add user (user already exists)"; break;
                        case "DelEmptyUserName": result = "Please enter the user name to delete"; break;
                        case "DelUserSuccess": result = "User deleted successfully"; break;
                        case "DelUserFail": result = "Failed to delete user (user not exist or is the last admin)"; break;
                        case "Tip": result = "Prompt"; break;
                        case "Error": result = "Error"; break;
                        case "Info": result = "Information"; break;
                    }
                    break;
                case "繁体中文":
                    switch (textKey)
                    {
                        case "EmptyUserName": result = "請輸入用戶名"; break;
                        case "EmptyPwd": result = "請輸入密碼"; break;
                        case "PwdNotMatch": result = "兩次輸入的密碼不一致"; break;
                        case "AddUserSuccess": result = "用戶新增成功"; break;
                        case "AddUserFail": result = "用戶新增失敗（用戶已存在）"; break;
                        case "DelEmptyUserName": result = "請輸入要刪除的用戶名"; break;
                        case "DelUserSuccess": result = "用戶刪除成功"; break;
                        case "DelUserFail": result = "用戶刪除失敗（用戶不存在或為最後一位管理員）"; break;
                        case "Tip": result = "提示"; break;
                        case "Error": result = "錯誤"; break;
                        case "Info": result = "提示"; break;
                    }
                    break;
                case "泰语":
                    switch (textKey)
                    {
                        case "EmptyUserName": result = "กรุณากรอกชื่อผู้ใช้"; break;
                        case "EmptyPwd": result = "กรุณากรอกรหัสผ่าน"; break;
                        case "PwdNotMatch": result = "รหัสผ่านสองครั้งไม่ตรงกัน"; break;
                        case "AddUserSuccess": result = "เพิ่มผู้ใช้สำเร็จ"; break;
                        case "AddUserFail": result = "เพิ่มผู้ใช้ล้มเหลว (ผู้ใช้ตั้งอยู่แล้ว)"; break;
                        case "DelEmptyUserName": result = "กรุณากรอกชื่อผู้ใช้ที่จะลบ"; break;
                        case "DelUserSuccess": result = "ลบผู้ใช้สำเร็จ"; break;
                        case "DelUserFail": result = "ลบผู้ใช้ล้มเหลว (ไม่มีผู้ใช้หรือเป็นผู้ดูแลระบบคนสุดท้าย)"; break;
                        case "Tip": result = "แจ้งเตือน"; break;
                        case "Error": result = "ข้อผิดพลาด"; break;
                        case "Info": result = "ข้อมูล"; break;
                    }
                    break;
                case "越语":
                    switch (textKey)
                    {
                        case "EmptyUserName": result = "Vui lòng nhập tên người dùng"; break;
                        case "EmptyPwd": result = "Vui lòng nhập mật khẩu"; break;
                        case "PwdNotMatch": result = "Hai mật khẩu không khớp"; break;
                        case "AddUserSuccess": result = "Thêm người dùng thành công"; break;
                        case "AddUserFail": result = "Thêm người dùng thất bại (người dùng đã tồn tại)"; break;
                        case "DelEmptyUserName": result = "Vui lòng nhập tên người dùng cần xóa"; break;
                        case "DelUserSuccess": result = "Xóa người dùng thành công"; break;
                        case "DelUserFail": result = "Xóa người dùng thất bại (không tồn tại hoặc là quản trị viên cuối cùng)"; break;
                        case "Tip": result = "Thông Báo"; break;
                        case "Error": result = "Lỗi"; break;
                        case "Info": result = "Thông Tin"; break;
                    }
                    break;
                default: // 简体中文
                    switch (textKey)
                    {
                        case "EmptyUserName": result = "请输入用户名"; break;
                        case "EmptyPwd": result = "请输入密码"; break;
                        case "PwdNotMatch": result = "两次输入的密码不一致"; break;
                        case "AddUserSuccess": result = "用户新增成功"; break;
                        case "AddUserFail": result = "用户新增失败（用户已存在）"; break;
                        case "DelEmptyUserName": result = "请输入要删除的用户名"; break;
                        case "DelUserSuccess": result = "用户删除成功"; break;
                        case "DelUserFail": result = "用户删除失败（用户不存在或为最后一位管理员）"; break;
                        case "Tip": result = "提示"; break;
                        case "Error": result = "错误"; break;
                        case "Info": result = "提示"; break;
                    }
                    break;
            }
            return result;
        }
        #endregion

        #region 业务逻辑（完整多语言弹窗适配，功能无修改）
        private void btnSave_Click(object sender, EventArgs e)
        {
            string UserName = textBox1.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();
            string UserRolo = comboBox1.Text.ToString();

            // 验证输入（多语言提示）
            if (string.IsNullOrEmpty(UserName))
            {
                MessageBox.Show(GetLangText("EmptyUserName"), GetLangText("Tip"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show(GetLangText("EmptyPwd"), GetLangText("Tip"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show(GetLangText("PwdNotMatch"), GetLangText("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 新增用户并提示结果（多语言）
            bool isSuccess = DBHelper.AddUser(UserName, newPassword, UserRolo);
            if (isSuccess)
            {
                MessageBox.Show(GetLangText("AddUserSuccess"), GetLangText("Info"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                // 新增成功清空输入框
                textBox1.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
            else
            {
                MessageBox.Show(GetLangText("AddUserFail"), GetLangText("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string UserName = textBox1.Text.Trim();

            // 验证删除用户名（多语言提示）
            if (string.IsNullOrEmpty(UserName))
            {
                MessageBox.Show(GetLangText("DelEmptyUserName"), GetLangText("Tip"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 删除用户并提示结果（多语言）
            bool delSuccess = DBHelper.DeleteUser(UserName);
            if (delSuccess)
            {
                MessageBox.Show(GetLangText("DelUserSuccess"), GetLangText("Info"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
            else
            {
                MessageBox.Show(GetLangText("DelUserFail"), GetLangText("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
        }
        #endregion

        #region 可选：窗体加载时刷新语言（防止全局语言已修改）
        private void Frm_用户管理_Load(object sender, EventArgs e)
        {
            // 窗体加载时重新刷新语言，确保和全局参数保持一致
            UpdateUILanguage();
        }
        #endregion
    }
}

