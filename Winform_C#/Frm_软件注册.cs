using LjdCSSampleApp;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


/// <summary>
/// 软件注册窗体类
/// </summary>
/// <remarks>
/// 该类用于软件注册和授权管理，包括：
/// 1. 显示机器码和注册码
/// 2. 验证用户验证码
/// 3. 获取机器码
/// 4. 生成注册码
/// 5. 设置授权时长
/// 6. 本机注册或生成密钥
/// 
/// 使用方法：
/// 1. 创建实例
/// 2. 调用ShowDialog()方法显示对话框
/// 3. 输入用户验证码
/// 4. 点击用户验证按钮验证身份
/// 5. 点击获取机器码按钮获取机器码
/// 6. 选择授权时长
/// 7. 点击生成授权按钮生成注册码
/// 8. 选择本机注册或复制密钥
/// </remarks>
public partial class Frm_软件注册 : Form
{
    // 设备信息对象
    RegisterHelper.DeviceName deviceName = Frm_主窗体.deviceName;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <remarks>
    /// 初始化流程：
    /// 1. 初始化组件
    /// 2. 反序列化设备信息
    /// 3. 显示机器码和注册码
    /// 4. 设置授权时长默认值
    /// </remarks>
    public Frm_软件注册()
    {
        InitializeComponent();
        try
        {
            // 反序列化设备信息
            RegisterHelper.SecureDeserialize(ref deviceName);

            // 赋值控件
            txt_机器码.Text = deviceName.DeviceNum;    // 显示机器码
            txt_注册码.Text = deviceName.DeviceID;     // 显示注册码
            cmb_授权时长.SelectedIndex = 0;           // 设置授权时长默认值
        }
        catch
        {
        }
    }

    /// <summary>
    /// 关闭按钮点击事件
    /// </summary>
    /// <param name="sender">发送者</param>
    /// <param name="e">事件参数</param>
    /// <remarks>
    /// 该方法处理关闭按钮点击事件，直接关闭窗体
    /// </remarks>
    private void pictureBox2_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    /// <summary>
    /// 用户验证按钮点击事件
    /// </summary>
    /// <param name="sender">发送者</param>
    /// <param name="e">事件参数</param>
    /// <remarks>
    /// 该方法处理用户验证按钮点击事件，包括：
    /// 1. 验证用户验证码是否为空
    /// 2. 将用户输入的原始密码与当天日期进行MD5加密
    /// 3. 验证加密后的验证码是否正确
    /// 4. 根据验证结果启用或禁用控件
    /// </remarks>
    private void btn_用户验证_Click(object sender, EventArgs e)
    {
        // 验证用户验证码是否为空
        if (string.IsNullOrEmpty(txt_用户验证码.Text))
        {
            MessageBox.Show("请输入验证码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 获取用户输入的原始密码
        string encryptedInput0 = txt_用户验证码.Text.Trim();
        string encryptedInput1 = RegisterHelper.GenerateDailyPassword(deviceName.PasswordAdmin);
        string encryptedInput2 = RegisterHelper.GenerateDailyPassword(deviceName.PasswordUser);
        if (encryptedInput0 == encryptedInput1 || encryptedInput0 == encryptedInput2)
        {
            // 验证成功，启用相关控件
            txt_注册码.Enabled = false;
            txt_机器码.Enabled = true;
            cmb_授权时长.Enabled = true;
            txt_用户验证码.Enabled = false; // 验证后禁止修改验证码
            MessageBox.Show("验证成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            // 验证失败，禁用相关控件
            txt_用户验证码.Enabled = true;
            txt_注册码.Enabled = false;
            txt_机器码.Enabled = false;
            MessageBox.Show("验证码错误！请确认", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 获取机器码按钮点击事件
    /// </summary>
    /// <param name="sender">发送者</param>
    /// <param name="e">事件参数</param>
    /// <remarks>
    /// 该方法处理获取机器码按钮点击事件，包括：
    /// 1. 创建软件授权对象
    /// 2. 获取机器码
    /// 3. 存储机器码
    /// 4. 启用和禁用相关控件
    /// </remarks>
    private void uiButton2_Click(object sender, EventArgs e)
    {
        // 创建软件授权对象
        RegisterHelper.SoftAuthorize softAuthorize = new RegisterHelper.SoftAuthorize();
        // 获取机器码
        txt_机器码.Text = softAuthorize.GetMachineCodeString();
        // 存储机器码
        deviceName.DeviceNum = txt_机器码.Text;
        // 启用和禁用相关控件
        txt_注册码.Enabled = true;
        txt_机器码.Enabled = false;
    }

    /// <summary>
    /// 生成授权按钮点击事件
    /// </summary>
    /// <param name="sender">发送者</param>
    /// <param name="e">事件参数</param>
    /// <remarks>
    /// 该方法处理生成授权按钮点击事件，包括：
    /// 1. 验证机器码是否为空
    /// 2. 设置授权开始时间
    /// 3. 计算授权结束时间
    /// 4. 生成注册码
    /// 5. 生成文件校验和
    /// 6. 本机注册或复制密钥
    /// </remarks>
    private void uiButton3_Click(object sender, EventArgs e)
    {
        // 验证机器码是否为空
        if (string.IsNullOrEmpty(deviceName.DeviceNum))
        {
            MessageBox.Show("请先获取机器码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // 1. 精准计算授权时长：开始时间（当前时间，精确到秒）+ 结束时间（工具类计算）
            deviceName.AuthStartTime = DateTime.Now;
            int selectedIndex = cmb_授权时长.SelectedIndex;
            deviceName.AuthEndTime = RegisterHelper.CalculateEndTime(deviceName.AuthStartTime, selectedIndex);
            deviceName.AuthType = selectedIndex; // 记录授权类型（对应下拉框索引）

            // 2. 生成注册码：MD5(机器码+加密密钥) + 授权类型索引
            string md5Code = RegisterHelper.MD5Encrypt(deviceName.DeviceNum, "MHVision_2026_Register_Key");
            deviceName.DeviceID = md5Code;
            txt_注册码.Text = $"{md5Code}{selectedIndex}";
            // 4. 生成文件校验和（防篡改核心）：计算核心数据的带密钥哈希值
            deviceName.FileCheckSum = RegisterHelper.CalculateCheckSum(deviceName);

            // 5. 本机注册/生成密钥分支
            if (chk_本机注册.Checked)
            {
                // 本机注册：生成加密防篡改的注册文件
                RegisterHelper.SecureSerialize(deviceName);
                MessageBox.Show("授权文件生成成功，已设置防篡改保护。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                // 生成密钥：复制到剪贴板
                Clipboard.SetText(txt_注册码.Text);
                MessageBox.Show("授权密钥生成成功，已复制到剪贴板，请发送给注册机完成注册。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"生成授权失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// 本机注册复选框状态改变事件
    /// </summary>
    /// <param name="sender">发送者</param>
    /// <param name="e">事件参数</param>
    /// <remarks>
    /// 该方法处理本机注册复选框状态改变事件，启用或禁用机器码输入框
    /// </remarks>
    private void chk_本机注册_CheckedChanged(object sender, EventArgs e)
    {
        // 根据复选框状态启用或禁用机器码输入框
        txt_机器码.Enabled = chk_本机注册.Checked;
    }

    // 鼠标按下位置
    Point downPoint;

    /// <summary>
    /// 鼠标移动事件
    /// </summary>
    /// <param name="sender">发送者</param>
    /// <param name="e">事件参数</param>
    /// <remarks>
    /// 该方法处理鼠标移动事件，实现窗体拖动功能
    /// </remarks>
    private void frm_MouseMove(object sender, MouseEventArgs e)
    {
        // 当鼠标左键按下时，拖动窗体
        if (e.Button == MouseButtons.Left)
        {
            this.Location = new Point(this.Location.X + e.X - downPoint.X,
                this.Location.Y + e.Y - downPoint.Y);
        }
    }

    /// <summary>
    /// 鼠标按下事件
    /// </summary>
    /// <param name="sender">发送者</param>
    /// <param name="e">事件参数</param>
    /// <remarks>
    /// 该方法处理鼠标按下事件，记录鼠标按下位置
    /// </remarks>
    private void frm_MouseDown(object sender, MouseEventArgs e)
    {
        // 记录鼠标按下位置
        downPoint = new Point(e.X, e.Y);
    }
}