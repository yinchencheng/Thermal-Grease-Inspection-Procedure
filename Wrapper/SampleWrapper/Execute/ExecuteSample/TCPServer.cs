using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt.TCP;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>TCP服务器</summary>
        public readonly TCPServer Server = null;

        /// <summary>TCP指令处理助手</summary>
        private LCommandExecuteEx commandExecuteHelper = null;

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
                if (message.TryGetEncodingString(out string text))
                {
                    OnMessageReceived(clientName, text);
                }
            }
        }
    }
}
