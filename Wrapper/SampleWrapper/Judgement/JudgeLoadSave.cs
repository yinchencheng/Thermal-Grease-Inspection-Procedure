using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using System.IO;

namespace LjdSampleWrapper
{
    internal static class JudgeLoadSave
    {
        private const string JudgeDataFileName = "ljd_Judgements.txt";
        /// <summary>
        /// 将判定对象写入到目标文件
        /// </summary>
        public static bool SaveJudgements(this LResultJudge[] targets, string targetFolder)
        {
            if (targets == null || string.IsNullOrEmpty(targetFolder))
            { return false; }
            string folder = targetFolder;
            string fullName = Path.Combine(folder, JudgeDataFileName);
            Directory.CreateDirectory(folder);
            if(targets.Length == 0)
            {
                if (File.Exists(fullName))
                {
                    File.Delete(fullName);
                }
                return !File.Exists(fullName);
            }
            List<string> itemCodes = new List<string>();
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i].IsEnable)
                {
                    itemCodes.Add(targets[i].ToString());
                }
            }
            if (!itemCodes.Any()) { return false; }
            File.WriteAllLines(fullName, itemCodes);
            return true;
        }
        /// <summary>
        /// 读取文件内容，然后尝试创建判定对象
        /// </summary>
        public static bool LoadJudgements(string targetFolder, out LResultJudge[] judges)
        {
            judges = null;
            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder)) { return false; }
            string fileFullName = Path.Combine(targetFolder, JudgeDataFileName);
            bool result = File.Exists(fileFullName);
            if (result)
            {
                string[] itemCodes = File.ReadAllLines(fileFullName);
                if (itemCodes != null && itemCodes.Length > 0)
                {
                    List<LResultJudge> targetList = new List<LResultJudge>();
                    for (int i = 0; i < itemCodes.Length; i++)
                    {
                        if (LResultJudge.TryParse(itemCodes[i], out LResultJudge target))
                        {
                            targetList.Add(target);
                        }
                    }
                    judges = targetList.ToArray();
                    result = targetList.Any();
                }
            }
            return result;
        }
    }
}
