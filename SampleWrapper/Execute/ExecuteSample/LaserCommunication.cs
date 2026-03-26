using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Keyence.LjDevCommon;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>激光硬件</summary>
        internal readonly LJMultiVarHead Laser = null;
        private const int NULLLJHead = 0x6666;
        /// <summary>处理接收到图像事件</summary>
        private void Laser_ImageReceived(int DeviceID, LHeightImage[] heightImg, LGrayImage[] grayImg, string errorMsg)
        {
            if (MeasureInstance == null || !MeasureInstance.IsEnable) { return; }
            Execute(heightImg, grayImg, true, true);
        }
        private static bool IsSameData(byte[] array1,byte[] array2)
        {
            if(array1 == null || array2 == null || array1.Length != array2.Length || array1.Length < 1) { return false; }
            for(int i = 0;i < array1.Length;i++)
            {
                if(array1[i] != array2[2]) { return false; }
            }
            return true;
        }
        /// <summary>
        /// 与硬件建立通讯连接，并开始获取图像数据（开启高速通信）
        /// </summary>
        /// <returns></returns>
        public int StartImageReceiving()
        {
            return StartImageReceiving(out uint settingError);
        }
        public int StartImageReceiving(out uint settingError)
        {
            settingError = 0;
            if (Laser == null) { return NULLLJHead; }
            int rc = 0;
            if (UseLocalCaptureSetting)
            {
                for(int i = 0;i < Laser.SensorCount;i++)
                {
                    if(ReadLocalHeadSetting(i,out byte[] localSetting, out string name))
                    {
                        rc = GetSetting(out byte[] headSetting,i);
                        if (rc == 0 && !IsSameData(headSetting, localSetting))
                        {
                            rc = Laser.SendSetting(i,localSetting, out byte no, out settingError);
                        }
                        if (rc != 0) { return rc; }
                    }
                }
            }
            return Laser.StartImageReceiving();
        }
        /// <summary>
        /// 停止获取图像数据，并断开与硬件通讯连接（断开高速通信）
        /// </summary>
        /// <returns></returns>
        public int StopImageReceiving()
        {
            return Laser == null ? NULLLJHead : Laser.StopImageReceiving();
        }
        /// <summary>
        /// 向硬件发送触发信号（批处理开始）
        /// </summary>
        /// <returns></returns>
        public int StartMeasure()
        {
            return Laser == null ? NULLLJHead : Laser.StartMeasure();
        }
        /// <summary>
        /// 向硬件发送批处理停止信号（仅LJX，LJS不支持，始终返回0)
        /// </summary>
        /// <returns></returns>
        public int StopMeasure()
        {
            return Laser == null ? NULLLJHead : Laser.StopMeasure();
        }
        /// <summary>
        /// 更新硬件的拍摄设定
        /// </summary>
        /// <returns></returns>
        public int SendSetting(byte[] settingData,out uint settingError,int id = 0)
        {
            settingError = 0;
            if (Laser == null) { return NULLLJHead; }
            if (IsReceiving)
            {
                StopImageReceiving();
            }
            return Laser.SendSetting(id,settingData, out byte progNo, out settingError);
        }
        /// <summary>
        /// 获取硬件的拍摄设定
        /// </summary>
        /// <returns></returns>
        public int GetSetting(out byte[] settingData,int id = 0)
        {
            settingData = null;
            return Laser == null ? NULLLJHead : Laser.GetSetting(out settingData, out byte progNo);
        }
        /// <summary>
        /// 获取硬件型号
        /// </summary>
        /// <returns></returns>
        public int GetModel(out string model)
        {
            model = null;
            return Laser == null ? NULLLJHead : Laser.GetHeadModel(out model);
        }
        public (byte[], ushort, ushort)[] LaserAddresses => Laser.Addresses;
        public (byte[], ushort, ushort) LaserAddress => Laser == null ? 
            (new byte[] { 192,168,0,1},(ushort)24691, (ushort)24692) : LaserAddresses.FirstOrDefault();
        public bool IsLJS => Laser == null ? true : Laser.AsLJS;
        public bool IsReceiving => Laser == null ? false : Laser.Receiving;
        /// <summary>
        /// 连接时使用本地备份的拍摄设定
        /// </summary>
        /// <returns></returns>
        public bool UseLocalCaptureSetting { get; set; } = false;
        /// <summary>
        /// 设置当前目标线激光的地址信息
        /// </summary>
        /// <returns></returns>
        public bool TrySetLaserAddress((byte[], ushort, ushort)[] addresses, bool isLJS)
        {
            if (Laser == null) { return false; }
            if (Laser.Receiving) { StopImageReceiving(); }
            Laser.AsLJS = isLJS;
            return Laser.UpdateAddress(addresses);
        }
        public bool TrySetLaserAddress(byte[] ip, ushort wPort, ushort hport, bool isLJS)
        {
            return TrySetLaserAddress(new (byte[], ushort, ushort)[] { (ip, wPort, hport) }, isLJS);
        }
        private const string LaserAddrFileName = "ljd_LaserAddress.txt";
        public bool SaveLaserAddress()
        {
            if (!IsEnable) { return false; }
            (byte[], ushort, ushort)[] ipaddrs = LaserAddresses;
            List<string> dstText = new List<string>();
            dstText.Add(UseLocalCaptureSetting ? "UseLocalSetting" : "UseSensorSetting");
            dstText.Add(IsLJS ? "LJ-S" : "LJ-X");
            for(int i = 0;i < ipaddrs.Length;i++)
            {
                var ipaddr = ipaddrs[i];
                dstText.Add(string.Format("{0:D}.{1:D}.{2:D}.{3:D}:{4:D}:{5:D}",
                    ipaddr.Item1[0], ipaddr.Item1[1], ipaddr.Item1[2], ipaddr.Item1[3], ipaddr.Item2, ipaddr.Item3));
            }
            System.IO.File.WriteAllText(System.IO.Path.Combine(ProjectFolder, LaserAddrFileName),
                string.Join("\r\n", dstText));
            return true;
        }
        private static bool ReadLaserAddress(string projectFolder,out string laserAddrText,
            out bool isLJS,out bool useLocalSetting)
        {
            laserAddrText = "192.168.0.1:24691:24692";
            isLJS = true;
            useLocalSetting = false;
            if (string.IsNullOrEmpty(projectFolder) || !System.IO.Directory.Exists(projectFolder)) { return false; }
            string fullName = System.IO.Path.Combine(projectFolder, LaserAddrFileName);
            if(System.IO.File.Exists(fullName))
            {
                string[] contents = System.IO.File.ReadAllLines(fullName);
                if(contents != null && contents.Length >= 3)
                {
                    useLocalSetting = contents[0] == "UseLocalSetting";
                    isLJS = contents[1] == "LJ-S";
                    string[] laserAddrs = new string[contents.Length - 2];
                    Array.Copy(contents, 2, laserAddrs, 0, laserAddrs.Length);
                    laserAddrText = string.Join("|", laserAddrs);
                    return true;
                }
            }
            return false;
        }
        private static bool TryGetLaserCaptureSettingName(int id,out string settingName)
        {
            settingName = null;
            if (id < 1 || id >= LJMultiVarHead.MAX_SENSOR_COUNT) { return false; }
            settingName = string.Format("HeadSetting_{0:S}.bin",((char)('A' + id)).ToString());
            return true;
        }
        public bool SaveHeadSetting(int id,byte[] settingData,string name)
        {
            if (!IsEnable || !TryGetLaserCaptureSettingName(id,out string settingFileName)) { return false; }
            if(settingData == null || settingData.Length < 1) { return false; }
            byte[] buf = new byte[32 + settingData.Length];
            if(!string.IsNullOrEmpty(name))
            {
                byte[] nameBytes = Encoding.ASCII.GetBytes(name);
                Array.Copy(nameBytes, buf, Math.Min(nameBytes.Length, 32));
            }
            Array.Copy(settingData, 0, buf, 32, settingData.Length);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(ProjectFolder, settingFileName), buf);
            return true;
        }
        public bool ReadLocalHeadSetting(int id,out byte[] settingData,out string name)
        {
            settingData = null;name = null;
            if (!IsEnable || !TryGetLaserCaptureSettingName(id,out string settingFileName)) { return false; }
            string fullName = System.IO.Path.Combine(ProjectFolder, settingFileName);
            if (System.IO.File.Exists(fullName))
            {
                byte[] fileDatas = System.IO.File.ReadAllBytes(fullName);
                if(fileDatas != null && fileDatas.Length > 32)
                {
                    byte[] nameBuf = new byte[32];
                    Array.Copy(fileDatas, nameBuf, 32);
                    name = Encoding.ASCII.GetString(nameBuf);
                    settingData = new byte[fileDatas.Length - 32];
                    Array.Copy(fileDatas, 32, settingData, 0, settingData.Length);
                }
            }
            return settingData != null;
        }
    }
}
