using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using LjDevExt.TCP;
using System.IO;

namespace LjdSampleWrapper
{
    internal static class LDataOutputExtension
    {
        private const string ExportTargetFileName = "ljd_ExportData.txt";
        /// <summary>
        /// 根据执行结果获取作为输出对象的字符串对象数据
        /// </summary>
        public static bool TryGetOutputDatas(this LjdExecuteResult result,
            LOutputTarget[] targets, out string[] datas)
        {
            datas = null;
            if (result.Results == null || targets == null) { return false; }
            datas = new string[targets.Length];
            for(int i = 0;i < targets.Length;i++)
            {
                targets[i].UpdateData(result.Results);
                datas[i] = targets[i].Value.ToString();
            }
            return datas != null && datas.Length > 0;
        }
        /// <summary>
        /// 获取输出对象的字符串对象数据并通过TCP发送
        /// </summary>
        public static bool TryExportViaTCP(this LjdExecuteResult result,TCPServer server,
            string dataMark,LOutputTarget[] targets,out Exception exception)
        {
            exception = null;
            try
            {
                string judgeText = result.IsJudgeOK ? "OK" : "NG";
                dataMark = string.IsNullOrEmpty(dataMark) ? judgeText : string.Format("{0:S},{1:S}", judgeText, dataMark);
                return server != null && server.State == ServerState.Running
               && server.SendMessage(
                   string.Format("{0:S}\r\n", result.TryGetOutputDatas(targets, out string[] datas) ? 
                    string.Format("{1:S},{0:S}",string.Join(",", datas),dataMark): dataMark),
                   Encoding.GetEncoding("GB2312"));
            }
            catch(Exception ex)
            {
                exception = ex;
                return false;
            }             
        }
        /// <summary>
        /// 获取输出对象的字符串对象数据并写入到指定的文件内
        /// </summary>
        public static bool TryExportViaCSV(this LjdExecuteResult result,
            string csvFilePath, string dataMark, LOutputTarget[] targets, out Exception exception)
        {
            exception = null;
            try
            {
                result.TryGetOutputDatas(targets, out string[] datas);
                if (string.IsNullOrEmpty(csvFilePath)) { return false; }
                if (!File.Exists(csvFilePath))
                {
                    string path = Path.GetDirectoryName(csvFilePath);
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    FileStream fs = File.Create(csvFilePath);
                    fs.Close();
                }
                string judgeText = result.IsJudgeOK ? "OK" : "NG";
                dataMark = string.IsNullOrEmpty(dataMark) ? judgeText : string.Format("{0:S},{1:S}", judgeText, dataMark);
                using (StreamWriter sw = File.AppendText(csvFilePath))
                {
                    sw.WriteLine(datas != null && datas.Length > 0 ?
                        string.Format("{1:S},{0:S}", string.Join(",", datas), dataMark) : dataMark);
                }
                return true;
            }
            catch(Exception ex)
            {
                exception = ex;
                return false;
            }
        }
        private static List<string> GetExportJudgeText(this LResultJudge[] judgements)
        {
            if (judgements == null) { return new List<string>(); }
            List<string> judgeText = new List<string>();
            for (int i = 0; i < judgements.Length; i++)
            {
                if (judgements[i].IsEnable)
                {
                    judgeText.Add(string.Format("{0:S},{1:S},{2:S}", judgements[i].ResultName, judgements[i].Value.ToString(), judgements[i].Judgement.ToString()));
                }
            }
            judgeText.RemoveAll(t => string.IsNullOrEmpty(t));
            return judgeText;
        }
        public static bool TryExportViaTCP(this LResultJudge[] judgements,TCPServer server,
            string dataMark,out Exception exception)
        {
            exception = null;
            try
            {
                exception = null; if (judgements == null) { return false; }
                List<string> exportText = new List<string>();
                exportText.Add(dataMark);
                exportText.AddRange(judgements.GetExportJudgeText());
                exportText.RemoveAll(t => string.IsNullOrEmpty(t));
                return server != null && server.State == ServerState.Running &&
                  server.SendMessage(string.Format("{0:S}\r\n",string.Join(",",exportText)),Encoding.GetEncoding("GB2312"));
            }
            catch (Exception ex)
            {
                exception = ex;
                return false;
            }
        }

        /// <summary>
        /// 将输出对象写入到目标文件
        /// </summary>
        public static bool SaveOutputTarget(this LOutputTarget[] targets,string targetFolder)
        {
            if(targets == null || string.IsNullOrEmpty(targetFolder))
            { return false; }
            string folder = targetFolder;
            string fullName = Path.Combine(folder, ExportTargetFileName);
            Directory.CreateDirectory(folder);
            if (targets.Length == 0)
            {
                if(File.Exists(fullName))
                {
                    File.Delete(fullName);
                }
                return !File.Exists(fullName);
            }
            List<string> itemCodes = new List<string>();
            for(int i = 0;i < targets.Length;i++)
            {
                if(targets[i].IsEnable)
                {
                    itemCodes.Add(targets[i].ToString());
                }
            }
            if (!itemCodes.Any()) { return false; }
            File.WriteAllLines(fullName, itemCodes);
            return true;
        }
        /// <summary>
        /// 读取文件内容，然后尝试创建输出对象
        /// </summary>
        public static bool LoadOutputTarget(string targetFolder, out LOutputTarget[] targets)
        {
            targets = null;
            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder)) { return false; }
            string fileFullName = Path.Combine(targetFolder, ExportTargetFileName);
            bool result = File.Exists(fileFullName);
            if (result)
            {
                string[] itemCodes = File.ReadAllLines(fileFullName);
                if (itemCodes != null && itemCodes.Length > 0)
                {
                    List<LOutputTarget> targetList = new List<LOutputTarget>();
                    for (int i = 0; i < itemCodes.Length; i++)
                    {
                        if (LOutputTarget.TryParse(itemCodes[i],out LOutputTarget target))
                        {
                            targetList.Add(target);
                        }
                    }
                    targets = targetList.ToArray();
                    result = targetList.Any();
                }
            }
            return result;
        }
    }
}
