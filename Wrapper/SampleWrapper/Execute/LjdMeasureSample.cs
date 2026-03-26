using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using LjDevExt.TCP;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using System.IO;
using LjDevExt.DynamicUsage;
using System.Reflection;
using System.CodeDom.Compiler;
using System.Windows.Forms;

namespace LjdSampleWrapper
{
    public delegate void ImageExecutedEventHandler(LjdMeasureEx sender);
    public class LjdMeasureEx : IDisposable
    {
        public string fulltext { get; set; } = "";
        private Label intenalInvoker = new Label();
        private readonly string ProjectFolder = null;
        /// <summary>激光硬件</summary>
        internal readonly LJVarHead Laser = null;
        /// <summary>测量设定</summary>
        public readonly LjdMeasureInstance MeasureInstance = null;
        /// <summary>结果输出对象</summary>
        private LOutputTarget[] OutputTargets = null;
        /// <summary>OK/NG判定对象</summary>
        private LResultJudge[] Judgements = new LResultJudge[0];
        /// <summary>参数修改指令</summary>
        private LParaEditCommand[] ExternalParameters { get; set; } = null;
        /// <summary>外部字符串</summary>
        public string ExternalString { get; set; } = "";
        /// <summary>TCP服务器</summary>
        public readonly TCPServer Server = null;
        /// <summary>最新的检测结果</summary>
        public LjdExecuteResult ExecuteResult { get; private set; } = new LjdExecuteResult();
        /// <summary>执行次数</summary>
        public int ExecuteCount { get; internal protected set; } = 0;
        /// <summary>上次执行耗时</summary>
        public TimeSpan ExecuteTimeCost { get; internal protected set; } = new TimeSpan(0);
        /// <summary>综合判定OK/NG</summary>
        public bool IsJudgeAllOK
        {
            get
            {
                if (Judgements == null || Judgements.Length == 0) { return true; }
                return Judgements.All(t => t.Judgement == LJudgementStatus.OK);
            }
        }
        /// <summary>当前检测设定是否有效</summary>

        public readonly bool IsEnable = false;
        /// <summary>保存输出值的CSV文件</summary>
        public string CsvFile { get; set; } = null;
        /// <summary>历史图像文件夹</summary>
        public string RawImageFolder { get; set; } = null;
        /// <summary>处理后图像文件夹</summary>
        public string FilteredImageFolder { get; set; } = null;
        /// <summary>TCP指令处理</summary>
        private void Server_MessageReceived(TCPServer server, string clientName, TCPMessage message)
        {
            if (!message.IsEnable) { return; }
            if (message.MessageType == MessageType.EncodingString)
            {
                bool result = commandExecuteHelper.TryExecuteCMD(message, out string reply, out string cmdName);
                server.SendMessage(clientName, string.IsNullOrEmpty(cmdName) ? "InvalidCommand" :
                    string.Format("{0:S},{1:S}{2:S}", cmdName,
                    result ? "OK" : "NG", string.IsNullOrEmpty(reply) ? "" : "," + reply));
            }
        }
        /// <summary>接收到的图像的缓存</summary>
        private List<LHeightImage> receivedHeightImages = new List<LHeightImage>();
        private List<LGrayImage> receivedGrayImages = new List<LGrayImage>();
        /// <summary>处理接收到图像事件</summary>
        private void Laser_ImageReceived(int DeviceID, LHeightImage heightImg, LGrayImage grayImg, string errorMsg)
        {
            if(MeasureInstance == null || !MeasureInstance.IsEnable) { return; }
            if(heightImg.IsEnable())
            {
                if(MeasureInstance.IsCombinedEnable)
                {
                    receivedHeightImages.Add(heightImg);
                    receivedGrayImages.Add(grayImg);
                    if (receivedHeightImages.Count == MeasureInstance.CombineImageCount)
                    {
                        Execute(receivedHeightImages.ToArray(), receivedGrayImages.ToArray(), true, true);
                        receivedHeightImages.Clear();
                        receivedGrayImages.Clear();
                    }
                }
                else
                {
                    Execute(heightImg, grayImg, true, true);
                }
            }
        }
        private void ExportData()
        {
            if (OutputTargets == null || OutputTargets.Length == 0) { return; }
            bool tcpResult = ExecuteResult.TryExportViaTCP(Server, ExternalString, OutputTargets, out Exception tcpEx);
            bool csvResult = ExecuteResult.TryExportViaCSV(CsvFile, ExternalString, OutputTargets, out Exception csvEx);
        }
        /// <summary>更新全部判定值</summary>
        private void UpdateJudgement(List<ILToolInfo> toolInfos)
        {
            if (Judgements != null)
            {
                for (int i = 0; i < Judgements.Length; i++)
                {
                    Judgements[i].UpdateJudgement(toolInfos);
                }
            }
        }
        private static string[] rawFolderNames = new string[] { "A", "B", "C", "D", "E", "F" };
        private int nextSaveIndex = 0;
        /// <summary>保存历史图像</summary>
        private bool SaveRawImages(LHeightImage[] heightImg, LGrayImage[] grayImg,LHeightImage filteredHegiht,LGrayImage filterGray)
        {
            try
            {
                if (heightImg == null || heightImg.Length == 0) { return false; }
                grayImg = grayImg == null ? new LGrayImage[0] : grayImg;
                if (RawImageFolder == null || string.IsNullOrEmpty(RawImageFolder)) { return false; }
                if (!Directory.Exists(RawImageFolder)) { Directory.CreateDirectory(RawImageFolder); }
                int count = Math.Min(rawFolderNames.Length, heightImg.Length);
                int saveCount = 0;
                bool isAlreadyExist = true;
                DirectoryInfo aFolder = new DirectoryInfo(Path.Combine(RawImageFolder, rawFolderNames[0]));
                while (isAlreadyExist)
                {
                    nextSaveIndex++;
                    isAlreadyExist = aFolder.Exists && File.Exists(Path.Combine(aFolder.FullName, string.Format("height_{0:D}.png", nextSaveIndex)));
                }
                if (FilteredImageFolder != null && !string.IsNullOrEmpty(FilteredImageFolder) && filteredHegiht.IsEnable())
                {
                    if (!Directory.Exists(FilteredImageFolder)) { Directory.CreateDirectory(FilteredImageFolder); }
                    filteredHegiht.Write(Path.Combine(FilteredImageFolder, string.Format("height_{0:D}.png", nextSaveIndex)));
                    filterGray.Write(Path.Combine(FilteredImageFolder, string.Format("gray_{0:D}.png", nextSaveIndex)));
                }
                for (int i = 0; i < count; i++)
                {
                    DirectoryInfo curFolder = new DirectoryInfo(Path.Combine(RawImageFolder, rawFolderNames[i]));
                    if (!curFolder.Exists) { Directory.CreateDirectory(curFolder.FullName); }
                    LFileIOErrorCode FC = heightImg[i].Write(Path.Combine(curFolder.FullName,
                        string.Format("height_{0:D}.png", nextSaveIndex)));
                    saveCount = FC == LFileIOErrorCode.Success ? saveCount + 1 : saveCount;
                    if (grayImg.Length > i && grayImg[i].IsEnable())
                    {
                        grayImg[i].Write(Path.Combine(curFolder.FullName,
                        string.Format("gray_{0:D}.png", nextSaveIndex)));
                    }
                }
                return saveCount > 0;
            }
            catch
            {

            }
            return false;
        }
        /// <summary>TCP指令处理助手</summary>
        private LCommandExecuteEx commandExecuteHelper = null;
        /// <summary>图像处理完成事件</summary>
        public event ImageExecutedEventHandler ImageExecuted;
        /// <summary>触发图像处理完成事件</summary>
        private void OnImageExecuted()
        {
            if(intenalInvoker == null || !intenalInvoker.IsHandleCreated || ImageExecuted == null) { return; }
            intenalInvoker.Invoke(new Action(() =>
            {
                ImageExecuted.Invoke(this);
            }));
        }
        /// <summary>使用图像执行检测</summary>
        public bool Execute(LHeightImage heightImage, LGrayImage grayImage, bool exportData,bool saveImage)
        {
            if (MeasureInstance == null || !MeasureInstance.IsEnable) { return false; }
            if (!heightImage.IsEnable()) { return false; }
            DateTime start = DateTime.Now;
            ExecuteResult = MeasureInstance.Execute(heightImage, grayImage);
/*            Keyence.LjDevMeasure.LProfilePositionToolInfo position = (Keyence.LjDevMeasure.LProfilePositionToolInfo)ExecuteResult.Results[5];
            Keyence.LjDevMeasure.LProfilePositionResult center = (Keyence.LjDevMeasure.LProfilePositionResult) position.Result;
            Keyence.LjDevMeasure.LEachProfilePositionResult[] fil  = center.EachResults;
            
            for (int i = 0; i < fil.Length; i++)
            {
                fulltext = fulltext + "X:"+ fil[i].ProfilePosition.Point.X.ToString();
                fulltext = fulltext + "Z:"+ fil[i].ProfilePosition.Point.Z.ToString();
            }
*/

            UpdateJudgement(ExecuteResult.Results);
            if (exportData) { ExportData(); }
            if (saveImage) { SaveRawImages(new LHeightImage[] { heightImage }, new LGrayImage[] { grayImage },ExecuteResult.DstHeightImage,ExecuteResult.DstGrayImage); }
            TimeSpan timeCost = DateTime.Now - start;
            ExecuteTimeCost = timeCost;
            ExecuteCount++;
            OnImageExecuted();
            return ExecuteResult.IsEnable;
        }
        /// <summary>使用图像执行检测</summary>
        public bool Execute(LHeightImage[] heightImages, LGrayImage[] grayImages, bool exportData,bool saveImage)
        {
            if (MeasureInstance == null || !MeasureInstance.IsEnable) { return false; }
            if (heightImages == null || !grayImages.Any()) { return false; }
            if (!MeasureInstance.IsCombinedEnable)
            {
                return Execute(heightImages[0], grayImages != null && grayImages.Any() ? grayImages[0] : new LGrayImage(),exportData,saveImage);
            }
            DateTime start = DateTime.Now;
            ExecuteResult = MeasureInstance.Execute(heightImages, grayImages);
            UpdateJudgement(ExecuteResult.Results);
            TimeSpan timeCost = DateTime.Now - start;
            if (exportData) { ExportData(); }
            if (saveImage) { SaveRawImages(heightImages,grayImages, ExecuteResult.DstHeightImage, ExecuteResult.DstGrayImage); }
            ExecuteCount++;
            ExecuteTimeCost = timeCost;
            OnImageExecuted();
            return ExecuteResult.IsEnable;
        }
        /// <summary>
        /// 编辑工具判定对象，并将相应内容保存到项目文件夹内（下次启动时将继续使用）
        /// </summary>
        /// <returns></returns>
        public bool SetJudgement()
        {
            if (MeasureInstance == null) { return false; }
            if (!ExecuteResult.IsEnable) { Execute(MeasureInstance.ReferenceHeightImage, MeasureInstance.ReferenceGrayImage, false, false); }
            if (ExecuteResult.IsEnable)
            {
                using (JudgementForm JF = new JudgementForm())
                {
                    JF.TopMost = true;
                    JF.ProjectName = MeasureInstance.Name;
                    JF.Judgements = Judgements;
                    JF.SetToolInfo(ExecuteResult.Results);
                    if (JF.ShowDialog() == DialogResult.OK)
                    {
                        Judgements = JF.Judgements;
                        return JudgeLoadSave.SaveJudgements(Judgements, ProjectFolder);
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// 编辑数据输出对象，并将相应内容保存到项目文件夹内（下次启动时将继续使用）
        /// </summary>
        /// <returns></returns>
        public bool SetDataExport()
        {
            if (MeasureInstance == null) { return false; }
            if (!ExecuteResult.IsEnable) { Execute(MeasureInstance.ReferenceHeightImage, MeasureInstance.ReferenceGrayImage, false, false); }
            if (ExecuteResult.IsEnable)
            {
                using (SelectOutputDataForm odf = new SelectOutputDataForm())
                {
                    odf.TopMost = true;
                    odf.ProjectName = MeasureInstance.Name;
                    odf.OutputTargets = OutputTargets;
                    odf.SetToolInfo(ExecuteResult.Results);
                    if (odf.ShowDialog() == DialogResult.OK)
                    {
                        OutputTargets = odf.OutputTargets;
                        return LDataOutputExtension.SaveOutputTarget(odf.OutputTargets, ProjectFolder);
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// 编辑工具检测参数，并将相应内容保存到项目文件夹内（下次启动时将继续使用）
        /// </summary>
        /// <returns></returns>
        public bool SetToolParameter()
        {
            if(MeasureInstance == null) { return false; }
            if(System.Threading.Thread.CurrentThread.GetApartmentState() != System.Threading.ApartmentState.STA)
            {
                System.Threading.Thread setParaThread = new System.Threading.Thread(
                    ()=> { SetToolParameter(); });
                setParaThread.SetApartmentState(System.Threading.ApartmentState.STA);
                setParaThread.Start();
                return false;
            }
            using (LjdMeasureParamterEditForm ljdpe = new LjdMeasureParamterEditForm(MeasureInstance, ExternalParameters))
            {
                ljdpe.TopMost = true;
                ljdpe.ShowDialog();
                MeasureInstance.UpdatePattern();
                MeasureInstance.UpdateReference();
                ExternalParameters = ljdpe.Commands;
                return ValueEditHelper.SaveParaEditCommands(ExternalParameters,ProjectFolder);
            }
        }
        /// <summary>
        /// 与硬件建立通讯连接，并开始获取图像数据（开启高速通信）
        /// </summary>
        /// <returns></returns>
        public int StartImageReceiving()
        {
            return Laser == null ? 0x6666 : Laser.StartImageReceiving();
        }
        /// <summary>
        /// 停止获取图像数据，并断开与硬件通讯连接（断开高速通信）
        /// </summary>
        /// <returns></returns>
        public int StopImageReceiving()
        {
            return Laser == null ? 0x6666 : Laser.StopImageReceiving();
        }
        /// <summary>
        /// 向硬件发送触发信号（批处理开始）
        /// </summary>
        /// <returns></returns>
        public int StartMeasure()
        {
            return Laser == null ? 0x6666 : Laser.StartMeasure();
        }
        /// <summary>
        /// 向硬件发送批处理停止信号（仅LJX，LJS不支持，始终返回0)
        /// </summary>
        /// <returns></returns>
        public int StopMeasure()
        {
            return Laser == null ? 0x6666 : Laser.StopMeasure();
        }
        /// <summary>
        /// 停止TCP服务器，并断开与硬件的通讯连接，同时清除内部缓存
        /// </summary>
        /// <returns></returns>
        public void Dispose()
        {
            Server?.Stop();
            Laser?.StopImageReceiving();
            receivedHeightImages.Clear();
            receivedGrayImages.Clear();
            intenalInvoker?.Dispose();
            intenalInvoker = null;
        }
        /// <summary>
        /// 尝试释放对应LJD检测设定的资源（断开控制器、并停止TCP服务、清除内部缓存）
        /// 若对象为NULL，直接返回
        /// </summary>
        /// <returns></returns>
        public static void TryDispose(LjdMeasureEx ljdMeasureEx)
        {
            ljdMeasureEx?.Dispose();
        }

        /// <summary>
        /// 获取结果显示文本及判定显示文本
        /// </summary>
        /// <returns></returns>
        public bool GetDisplayText(out string[] resultTexts,out string[] judgeTexts)
        {
            resultTexts = new string[0];
            judgeTexts = new string[0];
            if (MeasureInstance == null || !MeasureInstance.IsEnable || !ExecuteResult.IsEnable) { return false; }
            resultTexts = MeasureInstance.GetDisplayText(ExecuteResult.Results);
            Judgements.GetJudgeDisplayString(out judgeTexts);
            return resultTexts.Any() || judgeTexts.Any();
        }
        /// <summary>
        /// 显示开源库许可证内容
        /// </summary>
        /// <returns></returns>
        public static void ShowOpenSourceLicense()
        {
            using(OpenSourceLicense osl = new OpenSourceLicense())
            {
                osl.TopMost = true;
                osl.ShowDialog();
            }
        }
        public LjdMeasureEx(string projectName,string ljdMeasureFolder,
            byte headID,string headIP,bool useLJS,ushort serverPort,bool compileAssembly,bool shownAsLongTimeTask,
            string ljdAssemblyPath = "")
        {
            IsEnable = false;
            MeasureInstance = null;
            //判断是否使用编译后DLL
            string dllPath = compileAssembly ? "" : Path.Combine(ljdMeasureFolder, LjdCompiler.FixLJDProjectName(projectName) + ".dll");
            bool isDllExist = !string.IsNullOrEmpty(dllPath) && File.Exists(dllPath);
            Assembly ljdAssembly = null;
            LjdMeasureInstance instance = null;
            LOutputTarget[] outputTarget = null;
            LResultJudge[] judgements = null;
            LParaEditCommand[] externalCmds = null;
            TCPServer tcpServer = null;
            //代码编译任务
            LongTimeTask compileTask = new LongTimeTask("编译导出代码", "读取并编译ljd_measure.cs", "FileSyncOutlined",
                new Func<(bool, string, string)>(() =>
                {
                    LjdCompileError CompileResult = LjdCompiler.CompileLjdMeasureAssembly(ljdMeasureFolder,projectName, 
                            out CompilerErrorCollection Errors, out ljdAssembly,"", ljdAssemblyPath);
                    return CompileResult == LjdCompileError.Success ? (true, "", "") :
                    (false, CompileResult.ToString(), Errors != null && Errors.HasErrors ?
                    string.Join("\r\n", Errors.GetCompilerErrorText()) : "");
                }));
            //测量类实例化任务
            LongTimeTask creationTask = new LongTimeTask("创建测量实例", "实例化测量库", "FileSyncOutlined",
                new Func<(bool, string, string)>(() =>
                {
                    LjdCreationError error = isDllExist ?
                        LjdAssemblyEx.CreateMeasureInstance(dllPath, out instance) :
                        LjdAssemblyEx.CreateMeasureInstance(ljdAssembly, out instance,Path.Combine(ljdMeasureFolder,"contents"));
                    return error == LjdCreationError.Success ? (true, "", "") : (false, error.ToString(), "");
                }));
            //读取本地配置任务
            LongTimeTask loadConfigTask = new LongTimeTask("加载本地配置", "载入配置参数文件", "",
                new Func<(bool, string, string)>(() =>
                {
                    JudgeLoadSave.LoadJudgements(ljdMeasureFolder, out judgements);
                    LDataOutputExtension.LoadOutputTarget(ljdMeasureFolder, out outputTarget);
                    ValueEditHelper.LoadParaEditCommands(ljdMeasureFolder, out externalCmds);
                    return (true, "", "");
                }));
            //启动TCP服务器
            LongTimeTask tcpTask = new LongTimeTask("启动TCP服务器", string.Format("启动TCP服务\r\n端口:{0:D}", serverPort), "",
               new Func<(bool, string, string)>(() =>
               {
                   tcpServer = new TCPServer(Encoding.GetEncoding("GB2312"));
                   bool status = tcpServer.Start(serverPort);
                   return (status, status ? "已启动" : "启动失败", "");
               }));
            //顺序执行上述任务，如果DLL已存在，则不执行编译任务
            LongTimeProcess proc = new LongTimeProcess("载入测量设定",
                isDllExist ? "实例化ljd_measure测量类" : "编译并实例化ljd_measure测量类",
                "", isDllExist ? new List<LongTimeTask>() { creationTask, loadConfigTask } :
                new List<LongTimeTask>() { compileTask, creationTask, loadConfigTask },serverPort > 0 ?
                new List<LongTimeTask>() { tcpTask } : new List<LongTimeTask>());
            bool result = shownAsLongTimeTask ? proc.ExecuteAsync(null, 50, true) : proc.ExecuteSync();
            if (result) { instance.Name = projectName; }
            ProjectFolder = ljdMeasureFolder;
            MeasureInstance = instance;
            ExternalParameters = externalCmds;
            Judgements = judgements;
            OutputTargets = outputTarget;
            if (ExternalParameters != null && ExternalParameters.Length > 0)
            {
                foreach (LParaEditCommand cmd in ExternalParameters)
                {
                    cmd.TryExecute(MeasureInstance);
                }
                MeasureInstance?.UpdatePattern();
                MeasureInstance?.UpdateReference();
            }
            headIP.TryParseLaserIP(out byte[] ip, out ushort wPort, out ushort hPort);
            Laser = new LJVarHead(headID, ip, wPort, hPort) { AsLJS = useLJS };
            Laser.ImageReceived += Laser_ImageReceived;
            Server = tcpServer;
            if(Server != null)
            {
                Server.MessageReceived += Server_MessageReceived;
                commandExecuteHelper = new LCommandExecuteEx(this);
            }
            IsEnable = result && MeasureInstance != null && MeasureInstance.IsEnable && Laser != null && Laser.IsEnable
                && !string.IsNullOrEmpty(ProjectFolder);
            intenalInvoker.CreateControl();
        }
    }

    public static class DotNetFunc
    {
        /// <summary>
        /// 判断对应.Net对象是否为NULL
        /// </summary>
        public static bool IsNullObject(this object obj)
        {
            return obj == null;
        }
    }
}
