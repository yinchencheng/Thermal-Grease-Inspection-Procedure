using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LjdSampleWrapper
{
    internal class LCommandExecuteEx
    {
        private readonly List<(string, Func<LjdMeasureEx, string,(bool,string)>)> RegCommands = null;
        private readonly LjdMeasureEx LjdMeasure = null;
        public bool TryExecuteCMD(LjDevExt.TCP.TCPMessage tcpMessage,out string reply,out string cmdName)
        {
            cmdName = "";
            reply = "";
            if (RegCommands == null || tcpMessage == null || !tcpMessage.TryGetEncodingString(out string message))
            {
                return false;
            }
            message = message.Trim();
            int spiltIdx = message.IndexOf(',');
            string cmdname = spiltIdx < 0 ? message : message.Substring(0, spiltIdx);
            string param = spiltIdx < 0 ? "" : message.Substring(spiltIdx + 1);
            int cmdIdx = RegCommands.FindIndex(t => t.Item1 == cmdname);
            if(cmdIdx > -1)
            {
                cmdName = cmdname;
                (bool,string) rc = RegCommands[cmdIdx].Item2.Invoke(LjdMeasure, param);
                reply = rc.Item2;
                return rc.Item1;
            }
            return false;
        }
        private static (bool,string) ReceiveStartCMD(LjdMeasureEx ljdMeasure,string param)
        {
            if(ljdMeasure == null || ljdMeasure.Laser == null) { return (false,""); }
            int rc = ljdMeasure.Laser.StartImageReceiving();
            return (rc == 0,rc == 0 ? "" : string.Format("0x{0:X4}",rc));
        }
        private static (bool, string) ReceiveEndCMD(LjdMeasureEx ljdMeasure, string param)
        {
            if (ljdMeasure == null || ljdMeasure.Laser == null) { return (false,""); }
            int rc = ljdMeasure.Laser.StopImageReceiving();
            return (rc == 0, rc == 0 ? "" : string.Format("0x{0:X4}", rc));
        }
        private static (bool, string) TriggerCMD(LjdMeasureEx ljdMeasure, string param)
        {
            if (ljdMeasure == null || ljdMeasure.Laser == null) { return (false,""); }
            int rc = ljdMeasure.Laser.StartMeasure();
            return (rc == 0, rc == 0 ? "" : string.Format("0x{0:X4}", rc));
        }
        private static (bool, string) TriggerEndCMD(LjdMeasureEx ljdMeasure, string param)
        {
            if (ljdMeasure == null || ljdMeasure.Laser == null) { return (false,""); }
            int rc = ljdMeasure.Laser.StopMeasure();
            return (rc == 0, rc == 0 ? "" : string.Format("0x{0:X4}", rc));
        }
        private static (bool, string) StringWriteCMD(LjdMeasureEx ljdMeasure, string param)
        {
            if (ljdMeasure == null || param == null) { return (false,""); }

            ljdMeasure.AppendExternalString(param.Split(','));
            return (true,"");
        }
        private static (bool, string) StringReadCMD(LjdMeasureEx ljdMeasure, string param)
        {
            if (ljdMeasure == null) { return (false, ""); }
            return (true, ljdMeasure.ExternalString);
        }
        private static (bool, string) StringNextReadCMD(LjdMeasureEx ljdMeasure, string param)
        {
            if (ljdMeasure == null) { return (false, ""); }
            bool result = ljdMeasure.GetNextExternalString(out string tmpText,false);
            return (result, result ? tmpText : "");
        }
        private static (bool,string) CaptureNoReadCMD(LjdMeasureEx ljdMeasure,string param)
        {
            if (ljdMeasure == null || ljdMeasure.Laser == null) { return (false, ""); }
            int rc = ljdMeasure.Laser.GetProgramNo(out byte progNo);
            return (rc == 0, rc == 0 ? progNo.ToString() : string.Format("0x{0:X4}", rc));
        }
        private static (bool, string) CaptureNoWriteCMD(LjdMeasureEx ljdMeasure, string param)
        {
            if (ljdMeasure == null || ljdMeasure.Laser == null || !byte.TryParse(param,out byte progNo)) { return (false, ""); }
            int rc = ljdMeasure.Laser.SetProgramNo(progNo);
            return (rc == 0, rc == 0 ? "" : string.Format("0x{0:X4}", rc));
        }
        public LCommandExecuteEx(LjdMeasureEx ljdMeasure)
        {
            LjdMeasure = ljdMeasure;
            RegCommands = new List<(string, Func<LjdMeasureEx,string, (bool,string)>)>()
            {
                ("RS",ReceiveStartCMD),
                ("RE",ReceiveEndCMD),
                ("TS",TriggerCMD),
                ("TE",TriggerEndCMD),
                ("STW",StringWriteCMD),
                ("STR",StringReadCMD),
                ("STNR",StringNextReadCMD),
                ("PW",CaptureNoWriteCMD),
                ("PR",CaptureNoReadCMD)
            };
        }
    }
}
