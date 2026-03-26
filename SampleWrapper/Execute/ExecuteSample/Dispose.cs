using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>
        /// 停止TCP服务器，并断开与硬件的通讯连接，同时清除内部缓存
        /// </summary>
        /// <returns></returns>
        public void Dispose()
        {
            Server?.Stop();
            Laser?.StopImageReceiving();
            Laser?.ClearReceivedImages();
            resultBuffer?.Dispose();
            resultBuffer = null;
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
    }
}
