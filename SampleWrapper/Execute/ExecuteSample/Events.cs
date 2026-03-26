using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt.TCP;

namespace LjdSampleWrapper
{
    public delegate void ImageExecutedEventHandler(LjdMeasureEx sender);
    public delegate void TCPMessagedReceivedEventHandler(LjdMeasureEx sender,string messageSource,string message);
    partial class LjdMeasureEx
    {
        /// <summary>图像处理完成事件</summary>
        public event ImageExecutedEventHandler ImageExecuted;
        /// <summary>触发图像处理完成事件</summary>
        private void OnImageExecuted()
        {
            try
            {
                ImageExecuted?.Invoke(this);
            }
            catch
            {

            }
        }
        /// <summary>接收到TCP消息事件</summary>

        public event TCPMessagedReceivedEventHandler MessagedReceived;
        /// <summary>触发收到TCP消息事件</summary>
        private void OnMessageReceived(string messageSource,string message)
        {
            try
            {
                MessagedReceived?.Invoke(this, messageSource, message);
            }
            catch
            {

            }
        }
    }
}
