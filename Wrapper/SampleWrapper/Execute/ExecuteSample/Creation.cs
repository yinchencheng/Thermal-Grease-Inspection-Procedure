using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using LjDevExt;
using LjDevExt.TCP;
using LjDevExt.LScript;
using LjDevExt.DynamicUsage;
using System.Reflection;
using System.CodeDom.Compiler;
using Keyence.LjDevCommon;

namespace LjdSampleWrapper
{
    public partial class LjdMeasureEx : IDisposable
    {
        private const int MaxBufferPixelCount = 3200 * 100000;
        private const int MaxBufferResultCount = 100;
        public readonly string ProjectFolder = null;
        public LjdMeasureEx(string projectName, string ljdMeasureFolder,
            string headIP, bool useLJS, ushort serverPort, bool compileAssembly, bool shownAsLongTimeTask,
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
                    LjdCompileError CompileResult = LjdCompiler.CompileLjdMeasureAssembly(ljdMeasureFolder, projectName,
                            out CompilerErrorCollection Errors, out ljdAssembly, "", ljdAssemblyPath);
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
                        LjdAssemblyEx.CreateMeasureInstance(ljdAssembly, out instance, Path.Combine(ljdMeasureFolder, "contents"));
                    return error == LjdCreationError.Success ? (true, "", "") : (false, error.ToString(), "");
                }));
            //读取本地配置任务
            LongTimeTask loadConfigTask = new LongTimeTask("加载本地配置", "载入配置参数文件", "",
                new Func<(bool, string, string)>(() =>
                {
                    JudgeLoadSave.LoadJudgements(ljdMeasureFolder, out judgements);
                    LDataOutputExtension.LoadOutputTarget(ljdMeasureFolder, out outputTarget);
                    ValueEditHelper.LoadParaEditCommands(ljdMeasureFolder, out externalCmds);
                    if (LScriptLoadSave.LoadScript(ljdMeasureFolder, out LBaseScriptTool tool, out string scriptErrorText, out bool isScriptExist))
                    {
                        scriptTool = tool;
                        return (true, "", "");
                    }
                    else
                    {
                        if (isScriptExist)
                        {
                            return (false, "脚本实例化失败", scriptErrorText);
                        }
                    }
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
                new List<LongTimeTask>() { compileTask, creationTask, loadConfigTask }, serverPort > 0 ?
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
            bool useLocal = false;
            if(string.IsNullOrEmpty(headIP))
            {
                ReadLaserAddress(ljdMeasureFolder, out headIP, out useLJS, out useLocal);
            }
            headIP.TryParseLaserIPs(out (byte[],ushort,ushort)[] ipAddrs);
            if(MeasureInstance != null && ipAddrs != null && ipAddrs.Length > 0 &&
                (MeasureInstance.CombineImageCount < 2 || ipAddrs.Length == 1 ||
                ipAddrs.Length == MeasureInstance.CombineImageCount))
            {
                Laser = ipAddrs.Length == 1 || MeasureInstance.CombineImageCount < 2 ? new LJMultiVarHead(ipAddrs[0].Item1,ipAddrs[0].Item2,ipAddrs[0].Item3,
                    Math.Max(1,MeasureInstance.CombineImageCount)) : new LJMultiVarHead(ipAddrs);
                // Laser.AsLJS = IsLJS;
                Laser.AsLJS = useLJS;
                Laser.ImageReceived += Laser_ImageReceived; ;
                UseLocalCaptureSetting = useLocal;
            }
            Server = tcpServer;
            if (Server != null)
            {
                Server.MessageReceived += Server_MessageReceived;
                commandExecuteHelper = new LCommandExecuteEx(this);
            }
            LHeightImage refHeighImage = MeasureInstance != null && MeasureInstance.IsEnable ?
                MeasureInstance.ReferenceHeightImage : new LHeightImage();
            int loopBufSize = 0;
            if(refHeighImage.IsEnable())
            {
                int pixCount = refHeighImage.XSize * refHeighImage.YSize;
                loopBufSize = MaxBufferPixelCount / pixCount;
            }
            resultBuffer = new ReusltLoopBuffer(loopBufSize.Between(3, MaxBufferResultCount));
            IsEnable = result && MeasureInstance != null && MeasureInstance.IsEnable && Laser != null && Laser.IsEnable
                && !string.IsNullOrEmpty(ProjectFolder) && resultBuffer != null;
            if(IsEnable)
            {
                UpdateReferenceResult();
            }
        }
    }
}
