
namespace LjdCSSampleApp
{
    partial class Frm_主窗体
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_主窗体));
            this.tbx_ExecuteResultText = new System.Windows.Forms.TextBox();
            this.panel_View2D = new System.Windows.Forms.Panel();
            this.panel_View3D = new System.Windows.Forms.Panel();
            this.lbl_JudgeAll = new System.Windows.Forms.Label();
            this.logShowBoxs = new System.Windows.Forms.ListBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lab_用户Name = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUserInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_PLC = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel6 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_Cam3D = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_读码器Name = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_读码器 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_扫码枪Name = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_扫码枪 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_工程路径 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lab_Time = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.登陆管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.登录ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.登出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.修改密码ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.新增用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.编辑工具ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.检测判定ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.设定输出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cSV表头ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.系统参数ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.数据查询ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.修正参数ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MesApiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.语言选择ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.中文ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.英文ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.泰文ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.越语ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.繁体中文ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uiPieChart1 = new Sunny.UI.UIPieChart();
            this.txtCodeJudgeString = new System.Windows.Forms.TextBox();
            this.lab_Sn长度 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.lab_ReadCodeResult = new System.Windows.Forms.Label();
            this.txtReceivedData1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lab_判定字符 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lbl_ReturnCode = new System.Windows.Forms.Label();
            this.btn_连接相机 = new System.Windows.Forms.Button();
            this.btn_手动连接 = new System.Windows.Forms.Button();
            this.lab返回值 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.tbx_ImgFolder = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_StartMeasure = new System.Windows.Forms.Button();
            this.btn_RunLocalImage = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_ExecuteTimeCostMs = new System.Windows.Forms.Label();
            this.lab执行时间 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbx_ExecuteResultText
            // 
            this.tbx_ExecuteResultText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbx_ExecuteResultText.Location = new System.Drawing.Point(3, 101);
            this.tbx_ExecuteResultText.Multiline = true;
            this.tbx_ExecuteResultText.Name = "tbx_ExecuteResultText";
            this.tbx_ExecuteResultText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbx_ExecuteResultText.Size = new System.Drawing.Size(254, 459);
            this.tbx_ExecuteResultText.TabIndex = 31;
            // 
            // panel_View2D
            // 
            this.panel_View2D.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_View2D.Location = new System.Drawing.Point(0, 0);
            this.panel_View2D.Margin = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.panel_View2D.Name = "panel_View2D";
            this.panel_View2D.Size = new System.Drawing.Size(580, 535);
            this.panel_View2D.TabIndex = 33;
            this.panel_View2D.DoubleClick += new System.EventHandler(this.panel_View2D_DoubleClick);
            // 
            // panel_View3D
            // 
            this.panel_View3D.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_View3D.Location = new System.Drawing.Point(584, 0);
            this.panel_View3D.Margin = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.panel_View3D.Name = "panel_View3D";
            this.panel_View3D.Size = new System.Drawing.Size(580, 535);
            this.panel_View3D.TabIndex = 34;
            // 
            // lbl_JudgeAll
            // 
            this.lbl_JudgeAll.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lbl_JudgeAll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_JudgeAll.Font = new System.Drawing.Font("微软雅黑", 42F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_JudgeAll.ForeColor = System.Drawing.Color.White;
            this.lbl_JudgeAll.Location = new System.Drawing.Point(3, 0);
            this.lbl_JudgeAll.Name = "lbl_JudgeAll";
            this.lbl_JudgeAll.Size = new System.Drawing.Size(254, 98);
            this.lbl_JudgeAll.TabIndex = 19;
            this.lbl_JudgeAll.Text = "--";
            this.lbl_JudgeAll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // logShowBoxs
            // 
            this.logShowBoxs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logShowBoxs.FormattingEnabled = true;
            this.logShowBoxs.HorizontalScrollbar = true;
            this.logShowBoxs.ItemHeight = 12;
            this.logShowBoxs.Location = new System.Drawing.Point(260, 563);
            this.logShowBoxs.Margin = new System.Windows.Forms.Padding(0);
            this.logShowBoxs.Name = "logShowBoxs";
            this.logShowBoxs.Size = new System.Drawing.Size(1164, 201);
            this.logShowBoxs.TabIndex = 42;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lab_用户Name,
            this.lblUserInfo,
            this.toolStripStatusLabel1,
            this.lab_PLC,
            this.toolStripStatusLabel6,
            this.lab_Cam3D,
            this.lab_读码器Name,
            this.lab_读码器,
            this.lab_扫码枪Name,
            this.lab_扫码枪,
            this.lab_工程路径,
            this.toolStripStatusLabel5,
            this.toolStripStatusLabel2,
            this.lab_Time});
            this.statusStrip1.Location = new System.Drawing.Point(0, 789);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1424, 22);
            this.statusStrip1.TabIndex = 43;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lab_用户Name
            // 
            this.lab_用户Name.Name = "lab_用户Name";
            this.lab_用户Name.Size = new System.Drawing.Size(32, 17);
            this.lab_用户Name.Text = "用户";
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(32, 17);
            this.lblUserInfo.Text = "用户";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(29, 17);
            this.toolStripStatusLabel1.Text = "PLC";
            // 
            // lab_PLC
            // 
            this.lab_PLC.Name = "lab_PLC";
            this.lab_PLC.Size = new System.Drawing.Size(32, 17);
            this.lab_PLC.Text = "等待";
            // 
            // toolStripStatusLabel6
            // 
            this.toolStripStatusLabel6.Name = "toolStripStatusLabel6";
            this.toolStripStatusLabel6.Size = new System.Drawing.Size(57, 17);
            this.toolStripStatusLabel6.Text = "CAM-3D";
            // 
            // lab_Cam3D
            // 
            this.lab_Cam3D.Name = "lab_Cam3D";
            this.lab_Cam3D.Size = new System.Drawing.Size(32, 17);
            this.lab_Cam3D.Text = "等待";
            // 
            // lab_读码器Name
            // 
            this.lab_读码器Name.Name = "lab_读码器Name";
            this.lab_读码器Name.Size = new System.Drawing.Size(44, 17);
            this.lab_读码器Name.Text = "读码器";
            // 
            // lab_读码器
            // 
            this.lab_读码器.Name = "lab_读码器";
            this.lab_读码器.Size = new System.Drawing.Size(32, 17);
            this.lab_读码器.Text = "等待";
            // 
            // lab_扫码枪Name
            // 
            this.lab_扫码枪Name.Name = "lab_扫码枪Name";
            this.lab_扫码枪Name.Size = new System.Drawing.Size(44, 17);
            this.lab_扫码枪Name.Text = "扫码枪";
            // 
            // lab_扫码枪
            // 
            this.lab_扫码枪.Name = "lab_扫码枪";
            this.lab_扫码枪.Size = new System.Drawing.Size(32, 17);
            this.lab_扫码枪.Text = "等待";
            // 
            // lab_工程路径
            // 
            this.lab_工程路径.Name = "lab_工程路径";
            this.lab_工程路径.Size = new System.Drawing.Size(32, 17);
            this.lab_工程路径.Text = "路径";
            // 
            // toolStripStatusLabel5
            // 
            this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            this.toolStripStatusLabel5.Size = new System.Drawing.Size(749, 17);
            this.toolStripStatusLabel5.Spring = true;
            // 
            // lab_Time
            // 
            this.lab_Time.Name = "lab_Time";
            this.lab_Time.Size = new System.Drawing.Size(131, 17);
            this.lab_Time.Text = "toolStripStatusLabel6";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.登陆管理ToolStripMenuItem,
            this.编辑工具ToolStripMenuItem,
            this.检测判定ToolStripMenuItem,
            this.设定输出ToolStripMenuItem,
            this.cSV表头ToolStripMenuItem,
            this.系统参数ToolStripMenuItem,
            this.数据查询ToolStripMenuItem,
            this.修正参数ToolStripMenuItem,
            this.MesApiToolStripMenuItem,
            this.语言选择ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1424, 25);
            this.menuStrip1.TabIndex = 44;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 登陆管理ToolStripMenuItem
            // 
            this.登陆管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.登录ToolStripMenuItem,
            this.登出ToolStripMenuItem,
            this.修改密码ToolStripMenuItem,
            this.新增用户ToolStripMenuItem});
            this.登陆管理ToolStripMenuItem.Name = "登陆管理ToolStripMenuItem";
            this.登陆管理ToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.登陆管理ToolStripMenuItem.Text = "登陆选项";
            // 
            // 登录ToolStripMenuItem
            // 
            this.登录ToolStripMenuItem.Name = "登录ToolStripMenuItem";
            this.登录ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.登录ToolStripMenuItem.Text = "用户登录";
            this.登录ToolStripMenuItem.Click += new System.EventHandler(this.登录ToolStripMenuItem_Click);
            // 
            // 登出ToolStripMenuItem
            // 
            this.登出ToolStripMenuItem.Name = "登出ToolStripMenuItem";
            this.登出ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.登出ToolStripMenuItem.Text = "用户登出";
            this.登出ToolStripMenuItem.Click += new System.EventHandler(this.登出ToolStripMenuItem_Click);
            // 
            // 修改密码ToolStripMenuItem
            // 
            this.修改密码ToolStripMenuItem.Name = "修改密码ToolStripMenuItem";
            this.修改密码ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.修改密码ToolStripMenuItem.Text = "修改密码";
            this.修改密码ToolStripMenuItem.Visible = false;
            this.修改密码ToolStripMenuItem.Click += new System.EventHandler(this.管理ToolStripMenuItem_Click);
            // 
            // 新增用户ToolStripMenuItem
            // 
            this.新增用户ToolStripMenuItem.Name = "新增用户ToolStripMenuItem";
            this.新增用户ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.新增用户ToolStripMenuItem.Text = "用户管理";
            this.新增用户ToolStripMenuItem.Click += new System.EventHandler(this.新增用户ToolStripMenuItem_Click);
            // 
            // 编辑工具ToolStripMenuItem
            // 
            this.编辑工具ToolStripMenuItem.Enabled = false;
            this.编辑工具ToolStripMenuItem.Name = "编辑工具ToolStripMenuItem";
            this.编辑工具ToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.编辑工具ToolStripMenuItem.Text = "编辑工具";
            this.编辑工具ToolStripMenuItem.Visible = false;
            this.编辑工具ToolStripMenuItem.Click += new System.EventHandler(this.编辑工具ToolStripMenuItem_Click);
            // 
            // 检测判定ToolStripMenuItem
            // 
            this.检测判定ToolStripMenuItem.Enabled = false;
            this.检测判定ToolStripMenuItem.Name = "检测判定ToolStripMenuItem";
            this.检测判定ToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.检测判定ToolStripMenuItem.Text = "检测判定";
            this.检测判定ToolStripMenuItem.Click += new System.EventHandler(this.检测判定ToolStripMenuItem_Click);
            // 
            // 设定输出ToolStripMenuItem
            // 
            this.设定输出ToolStripMenuItem.Enabled = false;
            this.设定输出ToolStripMenuItem.Name = "设定输出ToolStripMenuItem";
            this.设定输出ToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.设定输出ToolStripMenuItem.Text = "设定输出";
            this.设定输出ToolStripMenuItem.Visible = false;
            this.设定输出ToolStripMenuItem.Click += new System.EventHandler(this.设定输出对象ToolStripMenuItem_Click);
            // 
            // cSV表头ToolStripMenuItem
            // 
            this.cSV表头ToolStripMenuItem.Enabled = false;
            this.cSV表头ToolStripMenuItem.Name = "cSV表头ToolStripMenuItem";
            this.cSV表头ToolStripMenuItem.Size = new System.Drawing.Size(67, 21);
            this.cSV表头ToolStripMenuItem.Text = "CSV表头";
            this.cSV表头ToolStripMenuItem.Click += new System.EventHandler(this.cSV表头参数ToolStripMenuItem_Click);
            // 
            // 系统参数ToolStripMenuItem
            // 
            this.系统参数ToolStripMenuItem.Enabled = false;
            this.系统参数ToolStripMenuItem.Name = "系统参数ToolStripMenuItem";
            this.系统参数ToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.系统参数ToolStripMenuItem.Text = "系统参数";
            this.系统参数ToolStripMenuItem.Click += new System.EventHandler(this.系统参数设置ToolStripMenuItem_Click);
            // 
            // 数据查询ToolStripMenuItem
            // 
            this.数据查询ToolStripMenuItem.Enabled = false;
            this.数据查询ToolStripMenuItem.Name = "数据查询ToolStripMenuItem";
            this.数据查询ToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.数据查询ToolStripMenuItem.Text = "数据查询";
            this.数据查询ToolStripMenuItem.Click += new System.EventHandler(this.数据查询ToolStripMenuItem_Click);
            // 
            // 修正参数ToolStripMenuItem
            // 
            this.修正参数ToolStripMenuItem.Enabled = false;
            this.修正参数ToolStripMenuItem.Name = "修正参数ToolStripMenuItem";
            this.修正参数ToolStripMenuItem.Size = new System.Drawing.Size(68, 21);
            this.修正参数ToolStripMenuItem.Text = "规格参数";
            this.修正参数ToolStripMenuItem.Click += new System.EventHandler(this.修正参数ToolStripMenuItem_Click);
            // 
            // MesApiToolStripMenuItem
            // 
            this.MesApiToolStripMenuItem.Enabled = false;
            this.MesApiToolStripMenuItem.Name = "MesApiToolStripMenuItem";
            this.MesApiToolStripMenuItem.Size = new System.Drawing.Size(39, 21);
            this.MesApiToolStripMenuItem.Text = "API";
            this.MesApiToolStripMenuItem.Click += new System.EventHandler(this.MesApiToolStripMenuItem_Click);
            // 
            // 语言选择ToolStripMenuItem
            // 
            this.语言选择ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.中文ToolStripMenuItem,
            this.英文ToolStripMenuItem,
            this.泰文ToolStripMenuItem,
            this.越语ToolStripMenuItem,
            this.繁体中文ToolStripMenuItem});
            this.语言选择ToolStripMenuItem.Name = "语言选择ToolStripMenuItem";
            this.语言选择ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
            this.语言选择ToolStripMenuItem.Text = "语言";
            // 
            // 中文ToolStripMenuItem
            // 
            this.中文ToolStripMenuItem.Name = "中文ToolStripMenuItem";
            this.中文ToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.中文ToolStripMenuItem.Text = "简体中文";
            this.中文ToolStripMenuItem.Click += new System.EventHandler(this.中文ToolStripMenuItem_Click);
            // 
            // 英文ToolStripMenuItem
            // 
            this.英文ToolStripMenuItem.Name = "英文ToolStripMenuItem";
            this.英文ToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.英文ToolStripMenuItem.Text = "英文 English";
            this.英文ToolStripMenuItem.Click += new System.EventHandler(this.英文ToolStripMenuItem_Click);
            // 
            // 泰文ToolStripMenuItem
            // 
            this.泰文ToolStripMenuItem.Name = "泰文ToolStripMenuItem";
            this.泰文ToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.泰文ToolStripMenuItem.Text = "泰语 ภาษาไทย";
            this.泰文ToolStripMenuItem.Click += new System.EventHandler(this.泰文ToolStripMenuItem_Click);
            // 
            // 越语ToolStripMenuItem
            // 
            this.越语ToolStripMenuItem.Name = "越语ToolStripMenuItem";
            this.越语ToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.越语ToolStripMenuItem.Text = "越语 Tiếng Việt";
            this.越语ToolStripMenuItem.Click += new System.EventHandler(this.越语ToolStripMenuItem_Click);
            // 
            // 繁体中文ToolStripMenuItem
            // 
            this.繁体中文ToolStripMenuItem.Name = "繁体中文ToolStripMenuItem";
            this.繁体中文ToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
            this.繁体中文ToolStripMenuItem.Text = "繁体中文";
            this.繁体中文ToolStripMenuItem.Click += new System.EventHandler(this.繁体中文ToolStripMenuItem_Click);
            // 
            // uiPieChart1
            // 
            this.uiPieChart1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPieChart1.LegendFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPieChart1.Location = new System.Drawing.Point(1636, 908);
            this.uiPieChart1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPieChart1.Name = "uiPieChart1";
            this.uiPieChart1.Size = new System.Drawing.Size(239, 229);
            this.uiPieChart1.SubFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPieChart1.TabIndex = 50;
            this.uiPieChart1.Text = "产能统计";
            // 
            // txtCodeJudgeString
            // 
            this.txtCodeJudgeString.Enabled = false;
            this.txtCodeJudgeString.Location = new System.Drawing.Point(498, 2);
            this.txtCodeJudgeString.Name = "txtCodeJudgeString";
            this.txtCodeJudgeString.Size = new System.Drawing.Size(113, 21);
            this.txtCodeJudgeString.TabIndex = 58;
            this.txtCodeJudgeString.TextChanged += new System.EventHandler(this.txtCodeJudgeString_TextChanged);
            // 
            // lab_Sn长度
            // 
            this.lab_Sn长度.Location = new System.Drawing.Point(617, 7);
            this.lab_Sn长度.Name = "lab_Sn长度";
            this.lab_Sn长度.Size = new System.Drawing.Size(106, 12);
            this.lab_Sn长度.TabIndex = 59;
            this.lab_Sn长度.Text = "SN长度";
            this.lab_Sn长度.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Enabled = false;
            this.numericUpDown1.Location = new System.Drawing.Point(729, 3);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(47, 21);
            this.numericUpDown1.TabIndex = 60;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // lab_ReadCodeResult
            // 
            this.lab_ReadCodeResult.AutoSize = true;
            this.lab_ReadCodeResult.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_ReadCodeResult.Location = new System.Drawing.Point(782, 7);
            this.lab_ReadCodeResult.Name = "lab_ReadCodeResult";
            this.lab_ReadCodeResult.Size = new System.Drawing.Size(49, 14);
            this.lab_ReadCodeResult.TabIndex = 61;
            this.lab_ReadCodeResult.Text = "SN解析";
            // 
            // txtReceivedData1
            // 
            this.txtReceivedData1.Enabled = false;
            this.txtReceivedData1.Location = new System.Drawing.Point(26, 4);
            this.txtReceivedData1.Name = "txtReceivedData1";
            this.txtReceivedData1.Size = new System.Drawing.Size(300, 21);
            this.txtReceivedData1.TabIndex = 46;
            this.txtReceivedData1.TextChanged += new System.EventHandler(this.txtReceivedData1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 12);
            this.label1.TabIndex = 48;
            this.label1.Text = "SN";
            // 
            // lab_判定字符
            // 
            this.lab_判定字符.Location = new System.Drawing.Point(309, 7);
            this.lab_判定字符.Name = "lab_判定字符";
            this.lab_判定字符.Size = new System.Drawing.Size(183, 12);
            this.lab_判定字符.TabIndex = 57;
            this.lab_判定字符.Text = "判定字符";
            this.lab_判定字符.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.logShowBoxs, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 25);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 201F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1424, 764);
            this.tableLayoutPanel1.TabIndex = 62;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(260, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1164, 563);
            this.tableLayoutPanel2.TabIndex = 43;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.panel_View3D, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel_View2D, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 28);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1164, 535);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lab_ReadCodeResult);
            this.panel1.Controls.Add(this.txtReceivedData1);
            this.panel1.Controls.Add(this.numericUpDown1);
            this.panel1.Controls.Add(this.lab_判定字符);
            this.panel1.Controls.Add(this.lab_Sn长度);
            this.panel1.Controls.Add(this.txtCodeJudgeString);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1164, 28);
            this.panel1.TabIndex = 1;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Controls.Add(this.lbl_JudgeAll, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.tbx_ExecuteResultText, 0, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 98F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(260, 563);
            this.tableLayoutPanel4.TabIndex = 44;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.lbl_ExecuteTimeCostMs);
            this.panel2.Controls.Add(this.lab执行时间);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 563);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(260, 201);
            this.panel2.TabIndex = 45;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lbl_ReturnCode);
            this.panel4.Controls.Add(this.btn_连接相机);
            this.panel4.Controls.Add(this.btn_手动连接);
            this.panel4.Controls.Add(this.lab返回值);
            this.panel4.Location = new System.Drawing.Point(3, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(254, 58);
            this.panel4.TabIndex = 54;
            // 
            // lbl_ReturnCode
            // 
            this.lbl_ReturnCode.AutoSize = true;
            this.lbl_ReturnCode.Location = new System.Drawing.Point(198, 34);
            this.lbl_ReturnCode.Name = "lbl_ReturnCode";
            this.lbl_ReturnCode.Size = new System.Drawing.Size(29, 12);
            this.lbl_ReturnCode.TabIndex = 56;
            this.lbl_ReturnCode.Text = "----";
            // 
            // btn_连接相机
            // 
            this.btn_连接相机.Location = new System.Drawing.Point(5, 3);
            this.btn_连接相机.Name = "btn_连接相机";
            this.btn_连接相机.Size = new System.Drawing.Size(110, 21);
            this.btn_连接相机.TabIndex = 53;
            this.btn_连接相机.Text = "相机断开";
            this.btn_连接相机.UseVisualStyleBackColor = true;
            this.btn_连接相机.Click += new System.EventHandler(this.button3_Click);
            // 
            // btn_手动连接
            // 
            this.btn_手动连接.Location = new System.Drawing.Point(140, 3);
            this.btn_手动连接.Name = "btn_手动连接";
            this.btn_手动连接.Size = new System.Drawing.Size(108, 21);
            this.btn_手动连接.TabIndex = 54;
            this.btn_手动连接.Text = "手动连接";
            this.btn_手动连接.UseVisualStyleBackColor = true;
            this.btn_手动连接.Click += new System.EventHandler(this.button2_Click);
            // 
            // lab返回值
            // 
            this.lab返回值.Location = new System.Drawing.Point(111, 27);
            this.lab返回值.Name = "lab返回值";
            this.lab返回值.Size = new System.Drawing.Size(81, 27);
            this.lab返回值.TabIndex = 55;
            this.lab返回值.Text = "返回值";
            this.lab返回值.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.tbx_ImgFolder);
            this.panel3.Controls.Add(this.button1);
            this.panel3.Controls.Add(this.btn_StartMeasure);
            this.panel3.Controls.Add(this.btn_RunLocalImage);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Location = new System.Drawing.Point(3, 71);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(254, 78);
            this.panel3.TabIndex = 53;
            this.panel3.Visible = false;
            // 
            // tbx_ImgFolder
            // 
            this.tbx_ImgFolder.Location = new System.Drawing.Point(62, 3);
            this.tbx_ImgFolder.Multiline = true;
            this.tbx_ImgFolder.Name = "tbx_ImgFolder";
            this.tbx_ImgFolder.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbx_ImgFolder.Size = new System.Drawing.Size(186, 44);
            this.tbx_ImgFolder.TabIndex = 49;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(92, 53);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 21);
            this.button1.TabIndex = 52;
            this.button1.Text = "本地加载";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_StartMeasure
            // 
            this.btn_StartMeasure.Location = new System.Drawing.Point(10, 53);
            this.btn_StartMeasure.Name = "btn_StartMeasure";
            this.btn_StartMeasure.Size = new System.Drawing.Size(67, 21);
            this.btn_StartMeasure.TabIndex = 46;
            this.btn_StartMeasure.Text = "相机触发";
            this.btn_StartMeasure.UseVisualStyleBackColor = true;
            this.btn_StartMeasure.Click += new System.EventHandler(this.btn_StartMeasure_Click);
            // 
            // btn_RunLocalImage
            // 
            this.btn_RunLocalImage.Location = new System.Drawing.Point(178, 53);
            this.btn_RunLocalImage.Name = "btn_RunLocalImage";
            this.btn_RunLocalImage.Size = new System.Drawing.Size(70, 21);
            this.btn_RunLocalImage.TabIndex = 48;
            this.btn_RunLocalImage.Text = "执行检测";
            this.btn_RunLocalImage.UseVisualStyleBackColor = true;
            this.btn_RunLocalImage.Click += new System.EventHandler(this.btn_RunLocalImage_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(3, 21);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 47;
            this.label8.Text = "本地图像";
            // 
            // lbl_ExecuteTimeCostMs
            // 
            this.lbl_ExecuteTimeCostMs.AutoSize = true;
            this.lbl_ExecuteTimeCostMs.Location = new System.Drawing.Point(213, 180);
            this.lbl_ExecuteTimeCostMs.Name = "lbl_ExecuteTimeCostMs";
            this.lbl_ExecuteTimeCostMs.Size = new System.Drawing.Size(41, 12);
            this.lbl_ExecuteTimeCostMs.TabIndex = 51;
            this.lbl_ExecuteTimeCostMs.Text = "0.0 ms";
            // 
            // lab执行时间
            // 
            this.lab执行时间.Location = new System.Drawing.Point(114, 180);
            this.lab执行时间.Name = "lab执行时间";
            this.lab执行时间.Size = new System.Drawing.Size(93, 21);
            this.lab执行时间.TabIndex = 50;
            this.lab执行时间.Text = "执行时间";
            this.lab执行时间.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 30000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Interval = 10000;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(131, 17);
            this.toolStripStatusLabel2.Text = "toolStripStatusLabel6";
            // 
            // timer3
            // 
            this.timer3.Interval = 60000;
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);
            // 
            // Frm_主窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1424, 811);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.uiPieChart1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Frm_主窗体";
            this.Text = "昆山曼赫电子科技有限公司";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox tbx_ExecuteResultText;
        private System.Windows.Forms.Panel panel_View2D;
        private System.Windows.Forms.Panel panel_View3D;
        private System.Windows.Forms.Label lbl_JudgeAll;
        private System.Windows.Forms.ListBox logShowBoxs;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel lab_PLC;
        private System.Windows.Forms.ToolStripStatusLabel lab_扫码枪Name;
        private System.Windows.Forms.ToolStripStatusLabel lab_Cam3D;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;
        private System.Windows.Forms.ToolStripStatusLabel lab_Time;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 登陆管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 编辑工具ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 检测判定ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 设定输出ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 系统参数ToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel lab_工程路径;
        private Sunny.UI.UIPieChart uiPieChart1;
        private System.Windows.Forms.TextBox txtCodeJudgeString;
        private System.Windows.Forms.Label lab_Sn长度;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label lab_ReadCodeResult;
        private System.Windows.Forms.ToolStripMenuItem 数据查询ToolStripMenuItem;
        private System.Windows.Forms.TextBox txtReceivedData1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lab_判定字符;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.ToolStripMenuItem 登录ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 登出ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 修改密码ToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel lblUserInfo;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lbl_ExecuteTimeCostMs;
        private System.Windows.Forms.Label lab执行时间;
        private System.Windows.Forms.TextBox tbx_ImgFolder;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_RunLocalImage;
        private System.Windows.Forms.Button btn_StartMeasure;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ToolStripMenuItem 修正参数ToolStripMenuItem;
        private System.Windows.Forms.Button btn_手动连接;
        private System.Windows.Forms.Button btn_连接相机;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lbl_ReturnCode;
        private System.Windows.Forms.Label lab返回值;
        private System.Windows.Forms.ToolStripMenuItem cSV表头ToolStripMenuItem;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.ToolStripMenuItem 新增用户ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MesApiToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel6;
        private System.Windows.Forms.ToolStripStatusLabel lab_扫码枪;
        private System.Windows.Forms.ToolStripStatusLabel lab_读码器Name;
        private System.Windows.Forms.ToolStripStatusLabel lab_读码器;
        private System.Windows.Forms.ToolStripMenuItem 语言选择ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 中文ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 英文ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 泰文ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 越语ToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel lab_用户Name;
        private System.Windows.Forms.ToolStripMenuItem 繁体中文ToolStripMenuItem;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.Timer timer3;
    }
}

