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
    public partial class Frm_用户登录 : Form
    {
        // 公共属性，用于返回登录用户的角色
        public string UserRole { get; private set; }
        public string Username { get; private set; }

        // 多语言文本字典（以简体中文为Key，映射各语言）
        private readonly Dictionary<string, Dictionary<string, string>> _loginLangMap = new Dictionary<string, Dictionary<string, string>>()
        {
            {
                "简体中文", new Dictionary<string, string>()
                {
                    ["FormTitle"] = "用户登录",
                    ["BtnLoginText"] = "登录",
                    ["BtnCancelText"] = "取消",
                    ["LblUsernameText"] = "用户名：",
                    ["LblPasswordText"] = "密码：",
                    ["EmptyTipMsg"] = "请输入用户名和密码",
                    ["EmptyTipTitle"] = "提示",
                    ["LoginFailMsg"] = "用户名或密码错误",
                    ["LoginFailTitle"] = "错误"
                }
            },
            {
                "英语", new Dictionary<string, string>()
                {
                    ["FormTitle"] = "User Login",
                    ["BtnLoginText"] = "Login",
                    ["BtnCancelText"] = "Cancel",
                    ["LblUsernameText"] = "Username：",
                    ["LblPasswordText"] = "Password：",
                    ["EmptyTipMsg"] = "Please enter username and password",
                    ["EmptyTipTitle"] = "Prompt",
                    ["LoginFailMsg"] = "Username or password is incorrect",
                    ["LoginFailTitle"] = "Error"
                }
            },
            {
                "泰语", new Dictionary<string, string>()
                {
                    ["FormTitle"] = "เข้าสู่ระบบผู้ใช้",
                    ["BtnLoginText"] = "เข้าสู่ระบบ",
                    ["BtnCancelText"] = "ยกเลิก",
                    ["LblUsernameText"] = "ชื่อผู้ใช้：",
                    ["LblPasswordText"] = "รหัสผ่าน：",
                    ["EmptyTipMsg"] = "กรุณากรอกชื่อผู้ใช้และรหัสผ่าน",
                    ["EmptyTipTitle"] = "ข้อความแจ้ง",
                    ["LoginFailMsg"] = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง",
                    ["LoginFailTitle"] = "ข้อผิดพลาด"
                }
            },
            {
                "越语", new Dictionary<string, string>()
                {
                    ["FormTitle"] = "Đăng nhập Người dùng",
                    ["BtnLoginText"] = "Đăng nhập",
                    ["BtnCancelText"] = "Hủy",
                    ["LblUsernameText"] = "Tên đăng nhập：",
                    ["LblPasswordText"] = "Mật khẩu：",
                    ["EmptyTipMsg"] = "Vui lòng nhập tên đăng nhập và mật khẩu",
                    ["EmptyTipTitle"] = "Thông báo",
                    ["LoginFailMsg"] = "Tên đăng nhập hoặc mật khẩu sai",
                    ["LoginFailTitle"] = "Lỗi"
                }
            },
            {
                "繁体中文", new Dictionary<string, string>()
                {
                    ["FormTitle"] = "使用者登入",
                    ["BtnLoginText"] = "登入",
                    ["BtnCancelText"] = "取消",
                    ["LblUsernameText"] = "使用者名稱：",
                    ["LblPasswordText"] = "密碼：",
                    ["EmptyTipMsg"] = "請輸入使用者名稱和密碼",
                    ["EmptyTipTitle"] = "提示",
                    ["LoginFailMsg"] = "使用者名稱或密碼錯誤",
                    ["LoginFailTitle"] = "錯誤"
                }
            }
        };

        public Frm_用户登录()
        {
            InitializeComponent();
            // 初始化时加载多语言
            LoadUILanguage();
        }

        /// <summary>
        /// 加载界面多语言文本
        /// </summary>
        private void LoadUILanguage()
        {
            // 兜底：如果当前语言不在字典中，使用简体中文
            if (!_loginLangMap.ContainsKey(Parameters.systemParam._Language))
            {
                Parameters.systemParam._Language = "简体中文";
            }

            // 获取当前语言的文本映射
            var langTexts = _loginLangMap[Parameters.systemParam._Language];

            // 设置窗体和控件文本
            this.Text = langTexts["FormTitle"];
            btnLogin.Text = langTexts["BtnLoginText"];
            btnCancel.Text = langTexts["BtnCancelText"];

            // 假设你的用户名/密码标签控件名是lblUsername、lblPassword（根据实际控件名修改）
            if (Controls.ContainsKey("lblUsername"))
            {
                ((Label)Controls["lblUsername"]).Text = langTexts["LblUsernameText"];
            }
            if (Controls.ContainsKey("lblPassword"))
            {
                ((Label)Controls["lblPassword"]).Text = langTexts["LblPasswordText"];
            }
        }

        /// <summary>
        /// 获取当前系统语言（需对接你的全局参数，Parameters.systemParam._Language）
        /// </summary>
        /// <returns>当前语言名称</returns>
        private string GetCurrentSystemLanguage()
        {
            try
            {
                // 替换为你实际的全局语言参数获取方式
                return Parameters.systemParam._Language;
            }
            catch
            {
                return "简体中文";
            }
        }

        /// <summary>
        /// 获取指定Key的多语言文本
        /// </summary>
        /// <param name="textKey">文本Key</param>
        /// <returns>对应语言的文本</returns>
        private string GetLangText(string textKey)
        {
            string currentLang = GetCurrentSystemLanguage();
            if (!_loginLangMap.ContainsKey(currentLang))
            {
                currentLang = "简体中文";
            }

            // 如果Key不存在，返回Key本身（兜底）
            return _loginLangMap[currentLang].ContainsKey(textKey)
                ? _loginLangMap[currentLang][textKey]
                : textKey;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                // 多语言提示：请输入用户名和密码
                MessageBox.Show(
                    GetLangText("EmptyTipMsg"),
                    GetLangText("EmptyTipTitle"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 验证用户
            string role = DBHelper.ValidateUser(username, password);
            if (!string.IsNullOrEmpty(role))
            {
                UserRole = role;
                Username = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // 多语言提示：用户名或密码错误
                MessageBox.Show(
                    GetLangText("LoginFailMsg"),
                    GetLangText("LoginFailTitle"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}