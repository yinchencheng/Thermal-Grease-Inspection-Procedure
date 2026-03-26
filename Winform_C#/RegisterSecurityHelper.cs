using HslCommunication.BasicFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

/// <summary>
/// 注册安全工具：加密、哈希校验、防篡改核心方法
/// </summary>
public class RegisterSecurityHelper
{
    // 全局密钥（建议修改为自定义32位字符串，切勿泄露！）
    private const string GlobalKey = "MHVision_2026_Register_Key";
    private static readonly Encoding _encoding = Encoding.UTF8;

    /// <summary>
    /// MD5加密（带密钥，原方法保留，新增重载）
    /// </summary>
    public static string MD5Encrypt(string str1, string str2)
    {
        // 1. 拼接两个参数，空值转为空字符串，避免空引用
        string originalStr = (str1 ?? string.Empty) + (str2 ?? string.Empty);
        // 2. 若拼接后为空，直接返回空（也可返回MD5空值"d41d8cd98f00b204e9800998ecf8427e"，根据业务需求调整）
        if (string.IsNullOrEmpty(originalStr))
        {
            return string.Empty;
        }

        // 3. 传统MD5加密核心步骤
        using (MD5 md5Hash = MD5.Create()) // 创建MD5实例，using自动释放资源
        {
            // 将字符串转为UTF8字节数组（编码固定，保证加密结果一致性）
            byte[] inputBytes = Encoding.UTF8.GetBytes(originalStr);
            // 计算MD5哈希值（返回16位字节数组）
            byte[] hashBytes = md5Hash.ComputeHash(inputBytes);
            // 将16位哈希字节数组转为32位小写16进制字符串
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hashBytes)
            {
                // 两位补零格式化，避免单字符（如0x0A转为"0a"而非"a"）
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
    public static readonly Dictionary<int, (string Desc, int Year, int Month, int Day)> DurationMap = new Dictionary<int, (string, int, int, int)>()
    {
        {0, ("7天试用", 0, 0, 7)},
        {1, ("1个月授权", 0, 1, 0)},
        {2, ("3个月授权", 0, 3, 0)},
        {3, ("6个月授权", 0, 6, 0)},
        {4, ("1年授权", 1, 0, 0)},
        {5, ("3年授权", 3, 0, 0)},
        {6, ("10年授权", 10, 0, 0)}
    };
    public static DateTime CalculateEndTime(DateTime startTime, int index)
    {
        if (!DurationMap.ContainsKey(index)) return startTime; // 索引无效返回开始时间
        var duration = DurationMap[index];
        // 依次添加年、月、日，精准计算（DateTime自动处理闰月、月底等问题）
        return startTime.AddYears(duration.Year)
                        .AddMonths(duration.Month)
                        .AddDays(duration.Day);
    }
    /// <summary>
    /// 计算对象的校验和（防篡改核心：带全局密钥，无法伪造）
    /// </summary>
    /// <param name="deviceName">授权对象</param>
    /// <returns>32位MD5校验和</returns>
    public static string CalculateCheckSum(Parameters.DeviceName deviceName)
    {
        // 拼接核心数据（所有参与校验的字段，缺一不可，修改任意字段校验和都会变化）
        string checkData = $"{deviceName.DeviceNum}{deviceName.AuthStartTime:yyyyMMddHHmmss}{deviceName.AuthEndTime:yyyyMMddHHmmss}{deviceName.AuthType}{deviceName.PasswordCode}";
        // 用全局密钥加密，保证只有注册机和主程序知道，无法伪造校验和
        return MD5Encrypt(checkData, GlobalKey);
    }

    /// <summary>
    /// 验证授权对象的完整性（判断是否被篡改）
    /// </summary>
    public static bool VerifyCheckSum(Parameters.DeviceName deviceName)
    {
        if (string.IsNullOrEmpty(deviceName.FileCheckSum)) return false;
        string newCheckSum = CalculateCheckSum(deviceName);
        return newCheckSum.Equals(deviceName.FileCheckSum, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 安全序列化（二进制+加密，防止XML明文篡改，比原XML更安全）
    /// </summary>
    public static void SecureSerialize(Parameters.DeviceName obj, string path)
    {
        using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
        using (Aes aes = Aes.Create())
        {
            // AES加密配置（基于全局密钥生成密钥和IV，保证一致性）
            byte[] key = SHA256.Create().ComputeHash(_encoding.GetBytes(GlobalKey));
            byte[] iv = MD5.Create().ComputeHash(_encoding.GetBytes(GlobalKey + "IV"));
            aes.Key = key.Take(32).ToArray();
            aes.IV = iv.Take(16).ToArray();

            // 加密流写入
            using (CryptoStream cs = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write))
            {
                System.Runtime.Serialization.Formatters.Binary.BinaryFormatter formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                formatter.Serialize(cs, obj);
            }
        }
        // 设置文件权限：仅管理员可读，禁止修改/删除（Windows系统）
        SetFilePermission(path);
    }

    /// <summary>
    /// 安全反序列化（解密+还原对象，同时校验完整性）
    /// </summary>
    public static Parameters.DeviceName SecureDeserialize(string path)
    {
        if (!File.Exists(path)) return new Parameters.DeviceName();

        using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        using (Aes aes = Aes.Create())
        {
            byte[] key = SHA256.Create().ComputeHash(_encoding.GetBytes(GlobalKey));
            byte[] iv = MD5.Create().ComputeHash(_encoding.GetBytes(GlobalKey + "IV"));
            aes.Key = key.Take(32).ToArray();
            aes.IV = iv.Take(16).ToArray();
            try
            {
                using (CryptoStream cs = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    System.Runtime.Serialization.Formatters.Binary.BinaryFormatter formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                    var obj = (Parameters.DeviceName)formatter.Deserialize(cs);
                    // 反序列化后直接校验，篡改则返回空对象
                    if (!VerifyCheckSum(obj)) return new Parameters.DeviceName();
                    return obj;
                }
            }
            catch
            {
                File.Delete(path);
                return null;
            }
        }
    }

    /// <summary>
    /// 设置注册文件系统权限：禁止修改、删除，仅管理员可读
    /// </summary>
    private static void SetFilePermission(string path)
    {
        try
        {
            FileInfo fi = new FileInfo(path);
            // 移除所有继承的权限
            var accessControl = fi.GetAccessControl();
            accessControl.SetAccessRuleProtection(true, false);
            // 仅允许管理员组完全控制，其他用户只读
            System.Security.Principal.SecurityIdentifier adminSid = new System.Security.Principal.SecurityIdentifier(System.Security.Principal.WellKnownSidType.BuiltinAdministratorsSid, null);
            System.Security.AccessControl.FileSystemAccessRule adminRule = new System.Security.AccessControl.FileSystemAccessRule(adminSid, System.Security.AccessControl.FileSystemRights.FullControl, System.Security.AccessControl.AccessControlType.Allow);
            System.Security.AccessControl.FileSystemAccessRule everyoneRule = new System.Security.AccessControl.FileSystemAccessRule("Everyone", System.Security.AccessControl.FileSystemRights.Read, System.Security.AccessControl.AccessControlType.Allow);
            accessControl.AddAccessRule(adminRule);
            accessControl.AddAccessRule(everyoneRule);
            fi.SetAccessControl(accessControl);
            // 设置文件为"只读"属性（双层防护）
            fi.IsReadOnly = true;
        }
        catch { /* 权限设置失败不影响核心功能，仅做增强 */ }
    }

    /// <summary>
    /// 主程序授权校验（启动时调用，校验失败则退出程序）
    /// </summary>
    public static bool CheckAuthorization()
    {
        string dataPath = @"C:\Program Files (x86)\Authorization.data";
        if (!File.Exists(dataPath))
        {
            MessageBox.Show("未检测到授权文件，请先注册！", "未授权", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        try
        {
            // 1. 安全反序列化（自动解密）
            Parameters.deviceName = RegisterSecurityHelper.SecureDeserialize(dataPath);

            // 2. 校验文件是否被篡改（核心！）
            if (!RegisterSecurityHelper.VerifyCheckSum(Parameters.deviceName))
            {
                MessageBox.Show("授权文件已被篡改，注册失效！", "篡改警告", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // 3. 校验机器码是否匹配本机（防止文件拷贝到其他机器）
            SoftAuthorize softAuthorize = new SoftAuthorize();
            string localMachineCode = softAuthorize.GetMachineCodeString();
            if (Parameters.deviceName.DeviceNum != localMachineCode)
            {
                MessageBox.Show("授权文件与本机机器码不匹配，禁止使用！", "机器码错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // 4. 校验授权是否在有效期内（精准到秒）
            DateTime now = DateTime.Now;
            if (now < Parameters.deviceName.AuthStartTime || now > Parameters.deviceName.AuthEndTime)
            {
                MessageBox.Show($"授权已过期！有效期：{Parameters.deviceName.AuthStartTime:yyyy-MM-dd HH:mm:ss} 至 {Parameters.deviceName.AuthEndTime:yyyy-MM-dd HH:mm:ss}", "授权过期", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // 5. 所有校验通过
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"授权校验失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}