using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;

namespace LjdSampleWrapper
{
    internal static class LjdMeasureHelper
    {
        private static bool TryParseLaserIP(this string ipPort,out byte[] ip,out ushort wPort,out ushort hPort)
        {
            ip = new byte[] { 192, 168, 0, 1 };
            wPort = 24691;
            hPort = 24692;
            try
            {
                ipPort = ipPort.Trim().Replace("：", ":").Replace(" ","");
                string[] subStrs = ipPort.Split(':');
                string[] subIpStrs = subStrs[0].Split('.');
                byte[] tmpIP = new byte[] { 192, 168, 0, 1 };
                for(int i = 0;i < 4;i++)
                {
                    if(!byte.TryParse(subIpStrs[i],out tmpIP[i]))
                    {
                        return false;
                    }
                }
                if(ushort.TryParse(subStrs[1],out ushort wp) && ushort.TryParse(subStrs[2],out ushort hp))
                {
                    ip = tmpIP;
                    wPort = wp;
                    hPort = hp;
                    return true;
                }
            }
            catch
            {

            }
            return false;
        }
        public static bool TryParseLaserIPs(this string ipPort,out (byte[],ushort,ushort)[] ipAddrs)
        {
            ipAddrs = null;
            if (string.IsNullOrEmpty(ipPort)) { return false; }
            List<(byte[], ushort, ushort)> tmpIps = new List<(byte[], ushort, ushort)>();
            string[] eachIPText = ipPort.Replace(" ","").Split('|');
            for(int i = 0;i < eachIPText.Length;i++)
            {
                if(eachIPText[i].TryParseLaserIP(out byte[] tmpIp,out ushort tmpW,out ushort tmpH))
                {
                    tmpIps.Add((tmpIp, tmpW, tmpH));
                }
            }
            ipAddrs = tmpIps.ToArray();
            return ipAddrs.Length > 0;
        }
        public static bool GetJudgeDisplayString(this LResultJudge[] judges,out string[] judgeTexts)
        {
            judgeTexts = new string[0];
            if(judges == null || judges.Length == 0) { return false; }
            List<string> texts = new List<string>();
            foreach(LResultJudge judge in judges)
            {
                if(judge.IsEnable)
                {
                    texts.Add(string.Format("{0:S}: {1:S} {2:S}", judge.ResultName, 
                        judge.Value == null ? "NULL" : judge.Value.ToString(), judge.Judgement.ToString()));
                }
            }
            judgeTexts = texts.ToArray();
            return judgeTexts.Any();
        }
    }
}
