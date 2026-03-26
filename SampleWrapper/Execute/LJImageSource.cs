using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using Keyence.LjDevCommunication;
using System.Runtime.InteropServices;

public delegate void LJImageReceivedEventHandle(int DeviceID, LHeightImage[] heightImg, LGrayImage[] grayImg, string errorMsg);
/// <summary>LJ通讯基类、抽象类，必须实现</summary>
internal abstract class LJBase
{
    private (int,byte[], ushort, ushort) address;
    public bool IsEnable => address.Item1 > -1 && address.Item1 < 6 && address.Item2 != null && address.Item2.Length == 4;
    public int DeviceID => address.Item1;
    public bool Receiving { get; internal set; }
    public abstract int ProgramSize { get; }
    public (byte[], ushort, ushort) Address => (address.Item2,address.Item3,address.Item4);
    public readonly int TargetImageCount = 1;
    internal List<LHeightImage> heightImgBuf = new List<LHeightImage>();
    internal List<LGrayImage> grayImgBuf = new List<LGrayImage>();
    public virtual LHeightImage[] ReceivedHeightImages => heightImgBuf.ToArray();
    public virtual LGrayImage[] ReceivedGrayImages => grayImgBuf.ToArray();
    public LHeightImage ReceivedHeightImage => heightImgBuf == null || !heightImgBuf.Any() ?
        new LHeightImage() : heightImgBuf[0];
    public LGrayImage ReceivedGrayImage => grayImgBuf == null || !grayImgBuf.Any() ?
        new LGrayImage() : grayImgBuf[0];

    public event LJImageReceivedEventHandle ImageReceived;
    internal void AppendReceivedImage(LHeightImage heightImg,LGrayImage grayImg,string errorMsg)
    {
        if(string.IsNullOrEmpty(errorMsg))
        {
            if(heightImg.IsEnable())
            {
                if(heightImgBuf.Count >= TargetImageCount)
                {
                    heightImgBuf.Clear();
                    grayImgBuf.Clear();
                }
                heightImgBuf.Add(heightImg);
                grayImgBuf.Add(grayImg);
            }
            else
            {
                errorMsg = "InvalidDataReceived";
            }
        }
        OnImageReceivedEvent(ReceivedHeightImages,ReceivedGrayImages,errorMsg);
    }
    internal void OnImageReceivedEvent(LHeightImage[] heightImgs,LGrayImage[] grayImgs,string errorMsg)
    {
        if (string.IsNullOrEmpty(errorMsg) && heightImgs!= null)
        {
            if (heightImgs.Length >= TargetImageCount)
            {
                ImageReceived?.Invoke(DeviceID, heightImgs, grayImgs, "");
                return;
            }
        }
        else
        {
            ImageReceived?.Invoke(DeviceID, null, null, errorMsg);
            return;
        }
    }
    public abstract int StartImageReceiving();
    public abstract int StopImageReceiving();
    public abstract int StartMeasure();
    public abstract int StopMeasure();
    public abstract int SendSetting(byte[] settingDatas, out byte progNo, out uint settingError);
    public abstract int GetSetting(out byte[] settingDatas, out byte progNo);
    public abstract int GetHeadModel(out string model);
    public abstract int GetProgramNo(out byte progNo);
    public abstract int SetProgramNo(byte progNo);
    public virtual bool UpdateAddress(int deviceID,byte[] ip,ushort wPort,ushort hPort)
    {
        if (Receiving) { return false; }
        if(ip == null || ip.Length != 4 || deviceID  < 0 || deviceID > 5) { return false; }
        address.Item1 = deviceID;
        address.Item2 = ip;
        address.Item3 = wPort;
        address.Item4 = hPort;
        return true;
    }
    public LJBase(int id,byte[] ip,ushort wPort,ushort hPort,int targetImageCount)
    {
        address = (id,ip, wPort, hPort);
        TargetImageCount = Math.Min(6, Math.Max(1, targetImageCount));
    }
    public LJBase((int id, byte[] ip, ushort wPort, ushort hPort) addr, int targetImageCount)
    {
        address = addr;
        TargetImageCount = Math.Min(6, Math.Max(1, targetImageCount));
    }
}
/// <summary>LJS感测头通讯辅助类</summary>
internal class LJSHead: LJBase
{
    [DllImport("LJS8_IF.dll")]
    private static extern int LJS8IF_GetHeadModel(int lDeviceId, IntPtr pHeadModel);
    /// <summary>最后一次回调的状态</summary>
    public Ljs8IfReceivedStatus ReceivedStatus { get; private set; } = Ljs8IfReceivedStatus.InvalidDataReceived;
    public override int SendSetting(byte[] settingDatas, out byte progNo, out uint settingError)
    {
        ComInitializeHelper.InitializeLJS();
        if (Receiving)
        {
            StopImageReceiving();
        }
        settingError = 0;
        int rc = Ljs8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        progNo = 0;
        rc = rc == 0 ? Ljs8If.GetActiveProgram(DeviceID, ref progNo) : rc;
        Ljs8IfTargetSetting targetProgSetting = rc != 0 ? new Ljs8IfTargetSetting() :
            new Ljs8IfTargetSetting()
            {
                _type = (byte)(0x10 + progNo),
                _category = 0xFF,
                _item = 0x00,
                _target1 = 0x00,
                _target2 = 0x00,
                _target3 = 0x00,
                _target4 = 0x00
            };
        rc = rc == 0 ? Ljs8If.SetSetting(DeviceID, 1, targetProgSetting, ref settingDatas, ref settingError) : rc;
        Ljs8If.CommunicationClose(DeviceID);
        return rc;
    }
    public override int ProgramSize => 10980;
    public override int GetSetting(out byte[] settingDatas, out byte progNo)
    {
        ComInitializeHelper.InitializeLJS();
        if (Receiving)
        {
            StopImageReceiving();
        }
        int rc = Ljs8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        progNo = 0;
        rc = rc == 0 ? Ljs8If.GetActiveProgram(DeviceID, ref progNo) : rc;
        Ljs8IfTargetSetting targetProgSetting = rc != 0 ? new Ljs8IfTargetSetting() :
            new Ljs8IfTargetSetting()
            {
                _type = (byte)(0x10 + progNo),
                _category = 0xFF,
                _item = 0x00,
                _target1 = 0x00,
                _target2 = 0x00,
                _target3 = 0x00,
                _target4 = 0x00
            };
        byte[] tmpDatas = new byte[ProgramSize];
        rc = rc == 0 ? Ljs8If.GetSetting(DeviceID, 1, targetProgSetting, ref tmpDatas) : rc;
        Ljs8If.CommunicationClose(DeviceID);
        settingDatas = rc == 0 ? tmpDatas : null;
        return rc;
    }
    public override int GetHeadModel(out string model)
    {
        ComInitializeHelper.InitializeLJS();
        int rc = 0;
        if(!Receiving)
        {
            rc = Ljs8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        }
        byte[] modelBuf = new byte[32];
        unsafe
        {
            fixed(byte* pBuf = &modelBuf[0])
            {
                rc = rc == 0 ? LJS8IF_GetHeadModel(DeviceID, new IntPtr(pBuf)) : rc;
            }
        }
        model = rc == 0 ? Encoding.ASCII.GetString(modelBuf) : null;
        if(!Receiving)
        {
            Ljs8If.CommunicationClose(DeviceID);
        }
        return rc;
    }
    public override int StartImageReceiving()
    {
        ComInitializeHelper.InitializeLJS();
        if(Receiving)
        {
            StopImageReceiving();
        }
        int rc = Ljs8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        rc = rc == 0 ? Ljs8If.StartImageReceiving(DeviceID, Address.Item3, LJSImageReceived, (uint)DeviceID) : rc;
        Receiving = rc == 0;
        return rc;
    }
    public override int StartMeasure()
    {
        int rc = Ljs8If.StartMeasure(DeviceID);
        if(rc != 0)
        {
            Receiving = false;
        }
        return rc;
    }
    public override int StopMeasure()
    {
        return 0;
    }
    public override int StopImageReceiving()
    {
        Ljs8If.StopImageReceiving(DeviceID);
        int rc = Ljs8If.CommunicationClose(DeviceID);
        Receiving = false;
        return rc;
    }
    public override int GetProgramNo(out byte progNo)
    {
        byte tmpNo = 0;
        int rc = Ljs8If.GetActiveProgram(DeviceID,ref tmpNo);
        progNo = rc == 0 ? tmpNo : (byte)0;
        return rc;
    }
    public override int SetProgramNo(byte progNo)
    {
        int rc = Ljs8If.ChangeActiveProgram(DeviceID, progNo);
        return rc;
    }
    private void LJSImageReceived(LHeightImage heightImg, LGrayImage grayImg, Ljs8IfReceivedStatus status)
    {
        ReceivedStatus = status;
        //出现异常返回值时，将获取中的状态位改为False
        if(ReceivedStatus != Ljs8IfReceivedStatus.ImageReceived)
        {
            StopImageReceiving();
        }
        //调用事件委托
        AppendReceivedImage(heightImg, grayImg, status == Ljs8IfReceivedStatus.ImageReceived ? "" : status.ToString());
    }
    public LJSHead(int id, byte[] ip, ushort wPort, ushort hPort,int targetImgCount = 1) :base(id,ip,wPort,hPort,targetImgCount)
    {

    }
}
/// <summary>LJX8000A通讯辅助类</summary>
internal class LJX8000A : LJBase
{
    [DllImport("LJX8_IF.dll")]
    private static extern int LJX8IF_GetHeadModel(int lDeviceId, IntPtr pHeadModel);
    /// <summary>最后一次回调的状态</summary>
    public Ljx8IfReceivedStatus ReceivedStatus { get; private set; } = Ljx8IfReceivedStatus.InvalidDataReceived;
    public override int SendSetting(byte[] settingDatas,out byte progNo,out uint settingError)
    {
        ComInitializeHelper.InitializeLJX();
        if (Receiving)
        {
            StopImageReceiving();
        }
        settingError = 0;
        int rc = Ljx8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        progNo = 0;
        rc = rc == 0 ? Ljx8If.GetActiveProgram(DeviceID, ref progNo) : rc;
        Ljx8IfTargetSetting targetProgSetting = rc != 0 ? new Ljx8IfTargetSetting() :
            new Ljx8IfTargetSetting()
            {
                _type = (byte)(0x10 + progNo),
                _category = 0xFF,
                _item = 0x00,
                _target1 = 0x00, _target2 = 0x00, _target3 = 0x00, _target4 = 0x00
            };
        rc = rc == 0 ? Ljx8If.SetSetting(DeviceID, 1, targetProgSetting, ref settingDatas, ref settingError) : rc;
        Ljx8If.CommunicationClose(DeviceID);
        return rc;
    }
    public override int ProgramSize => 10980;
    public override int GetSetting(out byte[] settingDatas, out byte progNo)
    {
        ComInitializeHelper.InitializeLJX();
        if (Receiving)
        {
            StopImageReceiving();
        }
        int rc = Ljx8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        progNo = 0;
        rc = rc == 0 ? Ljx8If.GetActiveProgram(DeviceID, ref progNo) : rc;
        Ljx8IfTargetSetting targetProgSetting = rc != 0 ? new Ljx8IfTargetSetting() :
            new Ljx8IfTargetSetting()
            {
                _type = (byte)(0x10 + progNo),
                _category = 0xFF,
                _item = 0x00,
                _target1 = 0x00,
                _target2 = 0x00,
                _target3 = 0x00,
                _target4 = 0x00
            };
        byte[] tmpDatas = new byte[ProgramSize];
        rc = rc == 0 ? Ljx8If.GetSetting(DeviceID, 1, targetProgSetting, ref tmpDatas) : rc;
        Ljs8If.CommunicationClose(DeviceID);
        settingDatas = rc == 0 ? tmpDatas : null;
        return rc;
    }
    public override int GetHeadModel(out string model)
    {
        ComInitializeHelper.InitializeLJX();
        int rc = 0;
        if (!Receiving)
        {
            rc = Ljx8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        }
        byte[] modelBuf = new byte[32];
        unsafe
        {
            fixed (byte* pBuf = &modelBuf[0])
            {
                rc = rc == 0 ? LJX8IF_GetHeadModel(DeviceID, new IntPtr(pBuf)) : rc;
            }
        }
        model = rc == 0 ? Encoding.ASCII.GetString(modelBuf) : null;
        if (!Receiving)
        {
            Ljx8If.CommunicationClose(DeviceID);
        }
        return rc;
    }
    public override int StartImageReceiving()
    {
        ComInitializeHelper.InitializeLJX();
        if (Receiving)
        {
            StopImageReceiving();
        }
        int rc = Ljx8If.CommunicationOpen(DeviceID, Address.Item1, Address.Item2);
        rc = rc == 0 ? Ljx8If.StartImageReceiving(DeviceID, Address.Item3, LJXImageReceived, (uint)DeviceID) : rc;
        Receiving = rc == 0;
        return rc;
    }
    public override int StartMeasure()
    {
        int rc = Ljx8If.StartMeasure(DeviceID);
        if(rc != 0)
        {
            Receiving = false;
        }
        return rc;
    }
    public override int StopMeasure()
    {
        return Ljx8If.StopMeasure(DeviceID);
    }
    public override int StopImageReceiving()
    {
        Ljx8If.StopImageReceiving(DeviceID);
        int rc = Ljx8If.CommunicationClose(DeviceID);
        Receiving = false;
        return rc;
    }
    public override int GetProgramNo(out byte progNo)
    {
        byte tmpNo = 0;
        int rc = Ljx8If.GetActiveProgram(DeviceID, ref tmpNo);
        progNo = rc == 0 ? tmpNo : (byte)0;
        return rc;
    }
    public override int SetProgramNo(byte progNo)
    {
        int rc = Ljx8If.ChangeActiveProgram(DeviceID, progNo);
        return rc;
    }
    private void LJXImageReceived(LHeightImage heightImg, LGrayImage grayImg, Ljx8IfReceivedStatus status)
    {
        ReceivedStatus = status;
        //出现异常返回值时，将获取中的状态位改为False
        if (ReceivedStatus != Ljx8IfReceivedStatus.ImageReceived)
        {
            StopImageReceiving();
        }
        //调用事件委托
        AppendReceivedImage(heightImg, grayImg, status == Ljx8IfReceivedStatus.ImageReceived ? "" : status.ToString());
    }
    public LJX8000A(int id, byte[] ip, ushort wPort, ushort hPort, int targetImgCount = 1) : base(id, ip, wPort, hPort, targetImgCount)
    {

    }
}

internal class LJVarHead:LJBase
{
    internal readonly LJSHead LJS = null;
    internal readonly LJX8000A LJX = null;
    public bool AsLJS { get; set; } = true;
    public override int ProgramSize => AsLJS ? LJS.ProgramSize : LJX.ProgramSize;
    public override int SendSetting(byte[] settingDatas, out byte progNo, out uint settingError)
    {
        return AsLJS ? LJS.SendSetting(settingDatas,out progNo,out settingError) 
            : LJX.SendSetting(settingDatas,out progNo,out settingError);
    }
    public override int GetSetting(out byte[] settingDatas, out byte progNo)
    {
        return AsLJS ? LJS.GetSetting(out settingDatas, out progNo)
            : LJX.GetSetting(out settingDatas, out progNo);
    }
    public override int GetHeadModel(out string model)
    {
        return AsLJS ? LJS.GetHeadModel(out model) : LJX.GetHeadModel(out model);
    }
    public override int StartImageReceiving()
    {
        int rc = AsLJS ? LJS.StartImageReceiving() : LJX.StartImageReceiving();
        Receiving = AsLJS ? LJS.Receiving : LJX.Receiving;
        return rc;
    }
    public override int StartMeasure()
    {
        return AsLJS ? LJS.StartMeasure() : LJX.StartMeasure();
    }
    public override int StopImageReceiving()
    {
        int rc = AsLJS ? LJS.StopImageReceiving() : LJX.StopImageReceiving();
        Receiving = AsLJS ? LJS.Receiving : LJX.Receiving;
        return rc;
    }
    public override int StopMeasure()
    {
        return AsLJS ? LJS.StopMeasure() : LJX.StopMeasure();
    }
    public override int GetProgramNo(out byte progNo)
    {
        return AsLJS ? LJS.GetProgramNo(out progNo) : LJX.GetProgramNo(out progNo);
    }
    public override int SetProgramNo(byte progNo)
    {
        return AsLJS ? LJS.SetProgramNo(progNo) : LJX.SetProgramNo(progNo);
    }
    public LJVarHead(int id,byte[] ip,ushort wPort,ushort hPort,int targetImgCount = 1)
        :base(id,ip,wPort,hPort,targetImgCount)
    {
        LJS = new LJSHead(id, ip, wPort, hPort,targetImgCount);
        LJS.ImageReceived += InternalImageReceived;
        LJX = new LJX8000A(id, ip, wPort, hPort,targetImgCount);
        LJX.ImageReceived += InternalImageReceived;
    }
    private void InternalImageReceived(int DeviceID, LHeightImage[] heightImgs, LGrayImage[] grayImgs, string errorMsg)
    {
        OnImageReceivedEvent(heightImgs, grayImgs,errorMsg);
    }
}


internal class LJMultiVarHead : LJBase
{
    public const int MAX_SENSOR_COUNT = 6;
    public const int NOT_SUPPORT_RETURN_CODE = 0x888888;
    public readonly int SensorCount;
    private LJVarHead[] Sensors = new LJVarHead[MAX_SENSOR_COUNT];
    private (LHeightImage Height, LGrayImage Gray)[] ReceivedImageBuffers = 
        new (LHeightImage Height, LGrayImage Gray)[MAX_SENSOR_COUNT];

    public override LHeightImage[] ReceivedHeightImages
    {
        get
        {
            LHeightImage[] imgs = new LHeightImage[SensorCount];
            for(int i = 0;i < SensorCount;i++)
            {
                imgs[i] = ReceivedImageBuffers[i].Height;
            }
            return imgs;
        }
    }
    public override LGrayImage[] ReceivedGrayImages
    {
        get
        {
            LGrayImage[] imgs = new LGrayImage[SensorCount];
            for (int i = 0; i < SensorCount; i++)
            {
                imgs[i] = ReceivedImageBuffers[i].Gray;
            }
            return imgs;
        }
    }
    public bool AsLJS
    {
        get => Sensors[0].AsLJS;
        set
        {
            for(int i = 0; i < MAX_SENSOR_COUNT; i++)
            {
                Sensors[i].AsLJS = value;
            }
        }
    }
    public override int ProgramSize => Sensors[0].ProgramSize;
    public override int GetHeadModel(out string model)
    {
        string[] eachHead = new string[SensorCount];
        int rc = 0;
        int lastIdx = 0;
        for(int i = 0;i < SensorCount && rc == 0 ;i++)
        {
            rc = Sensors[i].GetHeadModel(out eachHead[i]);
            lastIdx = i;
        }
        model = rc == 0 ? string.Join(" | ", eachHead) : "";
        return rc == 0 ? 0 : 0x100000 * lastIdx + rc;
    }
    public int GetHeadModel(int idx, out string model)
    {
        model = "";
        return idx > -1 && idx < SensorCount ? Sensors[idx].GetHeadModel(out model) : NOT_SUPPORT_RETURN_CODE;
    }
    /// <summary>不支持，默认返回0x888888, 请调用另一个方法（指定ID) </summary>
    public override int GetProgramNo(out byte progNo)
    {
        progNo = 255;
        return NOT_SUPPORT_RETURN_CODE;
    }
    public int GetProgramNo(int idx,out byte progNo)
    {
        progNo = 255;
        return idx > -1 && idx < SensorCount ? Sensors[idx].GetProgramNo(out progNo) : NOT_SUPPORT_RETURN_CODE;
    }
    public override int SetProgramNo(byte progNo)
    {
        int rc = 0;
        int lastIdx = 0;
        for (int i = 0; i < SensorCount && rc == 0; i++)
        {
            rc = Sensors[i].SetProgramNo(progNo);
            lastIdx = i;
        }
        return rc == 0 ? 0 : 0x100000 * lastIdx + rc;
    }
    public int SetProgramNo(int idx,byte progNo)
    {
        return idx > -1 && idx < SensorCount ? Sensors[idx].SetProgramNo(progNo) : NOT_SUPPORT_RETURN_CODE;
    }
    public override int GetSetting(out byte[] settingDatas, out byte progNo)
    {
        progNo = 255;settingDatas = null;
        return NOT_SUPPORT_RETURN_CODE;
    }
    public int GetSetting(int idx,out byte[] settingDatas, out byte progNo)
    {
        settingDatas = null;progNo = 255;
        return idx > -1 && idx < SensorCount ? Sensors[idx].GetSetting(out settingDatas, out progNo) : NOT_SUPPORT_RETURN_CODE;
    }
    public override int SendSetting(byte[] settingDatas, out byte progNo, out uint settingError)
    {
        progNo = 255;settingError = 0;
        int rc = 0;
        int lastIdx = 0;
        for (int i = 0; i < SensorCount && rc == 0; i++)
        {
            rc = Sensors[i].SendSetting(settingDatas,out progNo,out settingError);
            lastIdx = i;
        }
        return rc == 0 ? 0 : 0x100000 * lastIdx + rc;
    }
    public int SendSetting(int idx,byte[] settingDatas, out byte progNo, out uint settingError)
    {
        progNo = 255; settingError = 0;
        return idx > -1 && idx < SensorCount ? Sensors[idx].SendSetting(settingDatas, out progNo,out settingError) : NOT_SUPPORT_RETURN_CODE;
    }
    public override int StartImageReceiving()
    {
        int rc = 0;
        int lastIdx = 0;
        for (int i = 0; i < SensorCount && rc == 0; i++)
        {
            rc = Sensors[i].StartImageReceiving();
            lastIdx = i;
        }
        Receiving = rc == 0;
        return rc == 0 ? 0 : 0x100000 * lastIdx + rc;
    }
    public override int StopImageReceiving()
    {
        int rc = 0;
        int lastIdx = 0;
        for (int i = 0; i < SensorCount && rc == 0; i++)
        {
            rc = Sensors[i].StopImageReceiving();
            lastIdx = i;
        }
        Receiving = rc == 0;
        return rc == 0 ? 0 : 0x100000 * lastIdx + rc;
    }
    public override int StartMeasure()
    {
        int rc = 0;
        int lastIdx = 0;
        for (int i = 0; i < SensorCount && rc == 0; i++)
        {
            rc = Sensors[i].StartMeasure();
            lastIdx = i;
        }
        return rc == 0 ? 0 : 0x100000 * lastIdx + rc;
    }
    public override int StopMeasure()
    {
        int rc = 0;
        int lastIdx = 0;
        for (int i = 0; i < SensorCount && rc == 0; i++)
        {
            rc = Sensors[i].StopMeasure();
            lastIdx = i;
        }
        return rc == 0 ? 0 : 0x100000 * lastIdx + rc;
    }
    public int StartImageReceiving(int idx)
    {
        return idx > -1 && idx < SensorCount ? Sensors[idx].StartImageReceiving() : NOT_SUPPORT_RETURN_CODE;
    }
    public int StopImageReceiving(int idx)
    {
        return idx > -1 && idx < SensorCount ? Sensors[idx].StopImageReceiving() : NOT_SUPPORT_RETURN_CODE;
    }
    public int StartMeasure(int idx)
    {
        return idx > -1 && idx < SensorCount ? Sensors[idx].StartMeasure() : NOT_SUPPORT_RETURN_CODE;
    }
    public int StopMeasure(int idx)
    {
        return idx > -1 && idx < SensorCount ? Sensors[idx].StopMeasure() : NOT_SUPPORT_RETURN_CODE;
    }
    public void ClearReceivedImages()
    {
        for(int i = 0;i < SensorCount; i++)
        {
            ReceivedImageBuffers[i] = (new LHeightImage(), new LGrayImage());
        }
    }
    public bool[] ImageReceivedStatus
    {
        get
        {
            bool[] status = new bool[SensorCount];
            for(int i = 0;i < SensorCount;i++)
            {
                status[i] = ReceivedImageBuffers[i].Height.IsEnable();
            }
            return status;
        }
    }
    public bool IsAllImageReceived => ImageReceivedStatus.All(t => t);
    public (byte[],ushort,ushort)[] Addresses
    {
        get
        {
            (byte[], ushort, ushort)[] addrs = new (byte[], ushort, ushort)[SensorCount];
            for(int i = 0;i < SensorCount;i++)
            {
                addrs[i] = Sensors[i].Address;
            }
            return addrs;
        }
    }
    public bool UpdateAddress((byte[], ushort, ushort)[] addresses)
    {
        if(addresses == null || addresses.Length != SensorCount) { return false; }
        for(int i = 0;i < SensorCount;i++)
        {
            if(!Sensors[i].UpdateAddress(i, addresses[i].Item1, addresses[i].Item2, addresses[i].Item3))
            {
                return false;
            }
        }
        return true;
    }
    public LJMultiVarHead((byte[] ip, ushort wPort, ushort hPort)[] sensorAddresses):
        base(sensorAddresses == null ? (0,new byte[] { 192,168,0,1},(ushort)24691, (ushort)24692) :
        (0, sensorAddresses[0].ip,sensorAddresses[0].wPort,sensorAddresses[0].hPort), 1)
    {
        SensorCount = Math.Min(MAX_SENSOR_COUNT, sensorAddresses == null ? 0 : sensorAddresses.Length);
        for(int i = 0;i < MAX_SENSOR_COUNT; i++)
        {
            Sensors[i] = i < SensorCount ? new LJVarHead(i, sensorAddresses[i].ip,
                sensorAddresses[i].wPort, sensorAddresses[i].hPort,1) :
                new LJVarHead(i, new byte[] { 192, 168, 0, (byte)(i + 1) }, 24691, 24692,1);
            Sensors[i].ImageReceived += LJMultiVarHead_ImageReceived; ;
        }
    }

    public LJMultiVarHead(byte[] ip, ushort wPort, ushort hPort,int targetImgCount):base((0,ip,wPort,hPort),targetImgCount)
    {
        SensorCount = 1;
        for (int i = 0; i < MAX_SENSOR_COUNT; i++)
        {
            Sensors[i] = i < SensorCount ? new LJVarHead(i, ip, wPort, hPort, targetImgCount) :
                new LJVarHead(i, new byte[] { 192, 168, 0, (byte)(i + 1) }, 24691, 24692, 1);
            Sensors[i].ImageReceived += LJMultiVarHead_ImageReceived; ;
        }
    }
    private void LJMultiVarHead_ImageReceived(int DeviceID, LHeightImage[] heightImg, LGrayImage[] grayImg, string errorMsg)
    {
        if(DeviceID < 0 || DeviceID >= SensorCount) { return; }
        if(SensorCount == 1)
        {
            OnImageReceivedEvent(heightImg, grayImg, errorMsg);
            return;
        }
        if(!string.IsNullOrEmpty(errorMsg))
        {
            OnImageReceivedEvent(null,null,string.Format("Deveice{0:D}:{1:S}",DeviceID,errorMsg));
            return;
        }
        if(heightImg != null && heightImg.Length > 0)
        {
            if(IsAllImageReceived)
            {
                ClearReceivedImages();
            }
            ReceivedImageBuffers[DeviceID] = (heightImg[0], grayImg != null && grayImg.Length > 0 ? grayImg[0] : new LGrayImage());
            if (IsAllImageReceived)
            {
                OnImageReceivedEvent(ReceivedHeightImages, ReceivedGrayImages, "");
            }
            return;
        }
    }
}
internal static class ComInitializeHelper
{
    private static bool isLJXInitialized = false;
    private static bool isLJSInitialized = false;
    public static void InitializeLJX()
    {
        if (isLJXInitialized) { return; }
        isLJXInitialized = Ljx8If.Initialize() == 0;
    }
    public static void InitializeLJS()
    {
        if (isLJSInitialized) { return; }
        isLJSInitialized = Ljs8If.Initialize() == 0;
    }
}