using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;

/// <summary>
/// SQLite 数据记录器（对齐 CsvDataLogger 功能，单库存储所有产品检测数据）
/// </summary>
public class SqliteDataLogger : IDisposable
{
    #region 私有字段
    private readonly string _dbFilePath; // 统一数据库文件路径
    private readonly string _connectionString;
    private readonly object _lockObject = new object(); // 线程安全锁
    private bool _disposed = false;
    #endregion

    #region 构造函数
    /// <summary>
    /// 初始化 SQLite 数据记录器
    /// </summary>
    /// <param name="dbFilePath">数据库文件路径（默认：D:\检测数据文件\检测数据\检测数据.db）</param>
    public SqliteDataLogger(string dbFilePath = null)
    {
        // 统一数据库路径（对齐 CsvDataLogger 的默认目录结构）
        if (string.IsNullOrWhiteSpace(dbFilePath))
        {
            string baseDir = Path.Combine(dbFilePath, "检测数据");
            _dbFilePath = Path.Combine(baseDir, "检测数据.db");
        }
        else
        {
            _dbFilePath = dbFilePath;
            // 确保数据库目录存在
            string dbDir = Path.GetDirectoryName(_dbFilePath);
            if (!string.IsNullOrWhiteSpace(dbDir) && !Directory.Exists(dbDir))
            {
                Directory.CreateDirectory(dbDir);
            }
        }

        // 构建 SQLite 连接字符串（开启 WAL 模式提升并发性能）
        _connectionString = $"Data Source={_dbFilePath};Version=3;Pooling=true;Max Pool Size=100;Journal Mode=WAL;";

        // 初始化数据库表结构和索引
        InitializeDatabase();
    }
    #endregion

    #region 数据模型（对齐 CsvDataLogger，优化字段命名）
    /// <summary>
    /// 检测数据模型（与 CsvDataLogger 功能对齐，优化字段命名规范）
    /// </summary>
    public class MeasurementData
    {
        // 核心分类与查询字段
        public int sequenceNumber { get; set; }
        public string ProductCode { get; set; } // 产品名称（对应 Csv 的 productName）
        public string Barcode { get; set; }     // 产品SN（对应 Csv 的 sn）

        // 基础信息字段（与 CsvDataLogger 一致）
        public string TestTime { get; set; }     // 测试时间（格式：yyyy-MM-dd HH:mm:ss）
        public string MachineNo { get; set; }    // 机台编号（对应 Csv 的 machineNo）
        public string GroupName { get; set; }    // 工站名称（对应 Csv 的 groupName）
        public string TestResult { get; set; }   // 测试结果（对应 Csv 的 result）
        public string TestUser { get; set; }     // 作业员工号（对应 Csv 的 testUser）
        public string WoNo { get; set; }         // 工单号（对应 Csv 的 woNo）

        // 分项测试结果
        public string TestHeightsResult { get; set; }
        public string TestFlatnessResult { get; set; }
        public string TestConcentricityResult { get; set; }
        public string TestPosizationResult { get; set; }

        // 数值统计字段
        public double Concentricity { get; set; }
        public double ConcentricityLimit { get; set; }
        public double HeightsAverage { get; set; }
        public double HeightsMax { get; set; }
        public double HeightsMin { get; set; }
        public double FlatnessAverage { get; set; }
        public double FlatnessMax { get; set; }
        public double FlatnessMin { get; set; }

        // 列表字段（与 CsvDataLogger 一致，初始化指定长度）
        public List<double> Heights { get; set; }
        public List<double> HeightsAverages { get; set; }
        public List<double> HeightsUpperLimits { get; set; }
        public List<double> HeightsLowerLimits { get; set; }
        public List<double> Flatness { get; set; }
        public List<double> FlatnessUpperLimits { get; set; }
        public List<double> FlatnessLowerLimits { get; set; }
        public List<double> DeltaX { get; set; }
        public List<double> DeltaY { get; set; }
        public List<double> XUpperLimits { get; set; }
        public List<double> XLowerLimits { get; set; }
        public List<double> YUpperLimits { get; set; }
        public List<double> YLowerLimits { get; set; }

        /// <summary>
        /// 构造函数（初始化列表，避免索引越界）
        /// </summary>
        public MeasurementData()
        {
            Heights = new List<double>(new double[Parameters.detectParams.m高度测量数]);
            HeightsAverages = new List<double>(new double[Parameters.detectParams.m高度工具数]);
            HeightsUpperLimits = new List<double>(new double[Parameters.detectParams.m高度工具数]);
            HeightsLowerLimits = new List<double>(new double[Parameters.detectParams.m高度工具数]);
            Flatness = new List<double>(new double[Parameters.detectParams.m平面度测量数]);
            FlatnessUpperLimits = new List<double>(new double[Parameters.detectParams.m平面度测量数]);
            FlatnessLowerLimits = new List<double>(new double[Parameters.detectParams.m平面度测量数]);
            DeltaX = new List<double>(new double[4]);
            DeltaY = new List<double>(new double[4]);
            XUpperLimits = new List<double>(new double[4]);
            XLowerLimits = new List<double>(new double[4]);
            YUpperLimits = new List<double>(new double[4]);
            YLowerLimits = new List<double>(new double[4]);
        }
    }
    #endregion

    #region 核心功能：写入数据（对齐 CsvDataLogger，事务保障）
    /// <summary>
    /// 写入检测数据（线程安全，事务保障数据完整性，自动生成产品内序号）
    /// </summary>
    /// <param name="data">检测数据</param>
    /// <returns>是否写入成功</returns>
    public bool LogData(MeasurementData data)
    {
        // 1. 参数校验
        if (data == null)
        {
            LogError("写入失败：检测数据不能为空");
            throw new ArgumentNullException(nameof(data), "检测数据不能为空");
        }
        if (string.IsNullOrWhiteSpace(data.ProductCode))
        {
            LogError("写入失败：产品名称（ProductCode）不能为空");
            return false;
        }
        if (string.IsNullOrWhiteSpace(data.Barcode))
        {
            LogError("写入失败：产品SN（Barcode）不能为空");
            return false;
        }
        if (!DateTime.TryParse(data.TestTime, out _))
        {
            LogError($"写入失败：测试时间格式错误，需为 yyyy-MM-dd HH:mm:ss，当前值：{data.TestTime}");
            return false;
        }

        lock (_lockObject)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                try
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction()) // 事务保障数据完整性
                    {
                        // 2. 获取产品内下一个顺序号（对齐 Csv 的测试顺序）
                        string testDate = DateTime.Parse(data.TestTime).ToString("yyyyMMdd");
                        data.sequenceNumber = GetNextSequenceNumber(data.ProductCode, testDate);

                        // 3. 构建插入 SQL
                        string insertSql = $@"
INSERT INTO MeasurementData (
    TestDate,
    SequenceNumber,
    ProductCode,
    Barcode,
    TestTime,
    MachineNo,
    GroupName,
    TestResult,
    TestUser,
    WoNo,
    TestFlatnessResult,
    TestHeightsResult,
    TestConcentricityResult,
    TestPosizationResult,
    FlatnessAverage,
    FlatnessMax,
    FlatnessMin,
    HeightsAverage,
    HeightsMax,
    HeightsMin,
    Concentricity,
    ConcentricityLimit,
    {BuildTableColumnsForInsert()}
) VALUES (
    @TestDate,
    @SequenceNumber,
    @ProductCode,
    @Barcode,
    @TestTime,
    @MachineNo,
    @GroupName,
    @TestResult,
    @TestUser,
    @WoNo,
    @TestFlatnessResult,
    @TestHeightsResult,
    @TestConcentricityResult,
    @TestPosizationResult,
    @FlatnessAverage,
    @FlatnessMax,
    @FlatnessMin,
    @HeightsAverage,
    @HeightsMax,
    @HeightsMin,
    @Concentricity,
    @ConcentricityLimit,
    {BuildParametersForInsert()}
);";

                        // 4. 构建命令并添加参数
                        using (var cmd = new SQLiteCommand(insertSql, conn, transaction))
                        {
                            // 基础参数
                            cmd.Parameters.AddWithValue("@TestDate", testDate);
                            cmd.Parameters.AddWithValue("@SequenceNumber", data.sequenceNumber);
                            cmd.Parameters.AddWithValue("@ProductCode", data.ProductCode.Trim());
                            cmd.Parameters.AddWithValue("@Barcode", data.Barcode.Trim());
                            cmd.Parameters.AddWithValue("@TestTime", data.TestTime);
                            cmd.Parameters.AddWithValue("@MachineNo", data.MachineNo ?? string.Empty);
                            cmd.Parameters.AddWithValue("@GroupName", data.GroupName ?? string.Empty);
                            cmd.Parameters.AddWithValue("@TestResult", data.TestResult ?? string.Empty);
                            cmd.Parameters.AddWithValue("@TestUser", data.TestUser ?? string.Empty);
                            cmd.Parameters.AddWithValue("@WoNo", data.WoNo ?? string.Empty);
                            cmd.Parameters.AddWithValue("@TestFlatnessResult", data.TestFlatnessResult ?? string.Empty);
                            cmd.Parameters.AddWithValue("@TestHeightsResult", data.TestHeightsResult ?? string.Empty);
                            cmd.Parameters.AddWithValue("@TestConcentricityResult", data.TestConcentricityResult ?? string.Empty);
                            cmd.Parameters.AddWithValue("@TestPosizationResult", data.TestPosizationResult ?? string.Empty);

                            // 数值统计参数
                            cmd.Parameters.AddWithValue("@FlatnessAverage", data.FlatnessAverage);
                            cmd.Parameters.AddWithValue("@FlatnessMax", data.FlatnessMax);
                            cmd.Parameters.AddWithValue("@FlatnessMin", data.FlatnessMin);
                            cmd.Parameters.AddWithValue("@HeightsAverage", data.HeightsAverage);
                            cmd.Parameters.AddWithValue("@HeightsMax", data.HeightsMax);
                            cmd.Parameters.AddWithValue("@HeightsMin", data.HeightsMin);
                            cmd.Parameters.AddWithValue("@Concentricity", data.Concentricity);
                            cmd.Parameters.AddWithValue("@ConcentricityLimit", data.ConcentricityLimit);

                            // 批量添加列表参数（高度、平面度、坐标等）
                            AddListParameters(cmd, data.Flatness, "Flatness", Parameters.detectParams.m平面度测量数);
                            AddListParameters(cmd, data.Heights, "Heights", Parameters.detectParams.m高度测量数);
                            AddListParameters(cmd, data.DeltaX, "DeltaX", 4);
                            AddListParameters(cmd, data.DeltaY, "DeltaY", 4);
                            AddListParameters(cmd, data.FlatnessUpperLimits, "FlatnessUpperLimit", Parameters.detectParams.m平面度测量数);
                            AddListParameters(cmd, data.FlatnessLowerLimits, "FlatnessLowerLimit", Parameters.detectParams.m平面度测量数);
                            AddListParameters(cmd, data.HeightsAverages, "HeightsAverages", Parameters.detectParams.m高度工具数);

                            AddListParameters(cmd, data.HeightsUpperLimits, "HeightsUpperLimit", Parameters.detectParams.m高度工具数);
                            AddListParameters(cmd, data.HeightsLowerLimits, "HeightsLowerLimit", Parameters.detectParams.m高度工具数);
                            AddListParameters(cmd, data.XUpperLimits, "XUpperLimit", 4);
                            AddListParameters(cmd, data.XLowerLimits, "XLowerLimit", 4);
                            AddListParameters(cmd, data.YUpperLimits, "YUpperLimit", 4);
                            AddListParameters(cmd, data.YLowerLimits, "YLowerLimit", 4);

                            // 5. 执行插入
                            cmd.ExecuteNonQuery();
                            transaction.Commit();

                            LogInfo($"数据写入成功：产品={data.ProductCode}，SN={data.Barcode}，序号={data.sequenceNumber}");
                            return true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogError($"数据写入失败：{ex.Message}，产品={data.ProductCode}，SN={data.Barcode}");
                    return false;
                }
            }
        }
    }
    #endregion

    #region 私有辅助方法
    /// <summary>
    /// 初始化数据库：创建表结构和索引
    /// </summary>
    private void InitializeDatabase()
    {
        lock (_lockObject)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                try
                {
                    conn.Open();

                    // 1. 创建主表（包含所有检测数据字段）
                    string createTableSql = $@"
CREATE TABLE IF NOT EXISTS MeasurementData (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TestDate TEXT NOT NULL, -- 测试日期（yyyyMMdd，对齐 Csv 目录）
    SequenceNumber INTEGER NOT NULL, -- 产品内日期维度递增序号（对齐 Csv 测试顺序）
    ProductCode TEXT NOT NULL,
    Barcode TEXT NOT NULL,
    TestTime TEXT NOT NULL,
    MachineNo TEXT,
    GroupName TEXT,
    TestResult TEXT,
    TestUser TEXT,
    WoNo TEXT,
    TestFlatnessResult TEXT,
    TestHeightsResult TEXT,
    TestConcentricityResult TEXT,
    TestPosizationResult TEXT,
    FlatnessAverage REAL,
    FlatnessMax REAL,
    FlatnessMin REAL,
    HeightsAverage REAL,
    HeightsMax REAL,
    HeightsMin REAL,
    Concentricity REAL,
    ConcentricityLimit REAL,
    {BuildTableColumnsDefinition()}
);";
                    using (var cmd = new SQLiteCommand(createTableSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 2. 创建索引（优化查询性能，避免全表扫描）
                    var indexSqls = new List<string>
                    {
                        "CREATE INDEX IF NOT EXISTS IDX_MeasurementData_Product_SN ON MeasurementData(ProductCode, Barcode);",
                        "CREATE INDEX IF NOT EXISTS IDX_MeasurementData_Product_Date ON MeasurementData(ProductCode, TestDate);",
                        "CREATE INDEX IF NOT EXISTS IDX_MeasurementData_TestTime ON MeasurementData(TestTime);"
                    };
                    foreach (var indexSql in indexSqls)
                    {
                        using (var cmd = new SQLiteCommand(indexSql, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogError($"数据库初始化失败：{ex.Message}");
                    throw; // 初始化失败抛出异常，避免后续操作异常
                }
            }
        }
    }

    /// <summary>
    /// 构建表结构字段定义（用于创建表）
    /// </summary>
    /// <summary>
    /// 构建表结构字段定义（用于创建表）- 已补全HeightsAverages+统一高度上下限条件
    /// </summary>
    private string BuildTableColumnsDefinition()
    {
        var columns = new List<string>();

        // 平面度字段
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            columns.Add($"Flatness{i} REAL");
        }
        // 高度字段
        for (int i = 1; i <= Parameters.detectParams.m高度测量数; i++)
        {
            columns.Add($"Heights{i} REAL");
        }
        // 坐标Delta字段
        for (int i = 1; i <= 4; i++)
        {
            columns.Add($"DeltaX{i} REAL");
            columns.Add($"DeltaY{i} REAL");
        }
        // 平面度上下限
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            columns.Add($"FlatnessUpperLimit{i} REAL");
            columns.Add($"FlatnessLowerLimit{i} REAL");
        }
        // 新增：HeightsAverages列（与高度工具数一致，必须加！）
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            columns.Add($"HeightsAverages{i} REAL");
        }
        // 修复：高度上下限循环条件改为m高度工具数（与插入/模型统一）
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            columns.Add($"HeightsUpperLimit{i} REAL");
            columns.Add($"HeightsLowerLimit{i} REAL");
        }
        // X/Y坐标上下限
        for (int i = 1; i <= 4; i++)
        {
            columns.Add($"XUpperLimit{i} REAL");
            columns.Add($"XLowerLimit{i} REAL");
            columns.Add($"YUpperLimit{i} REAL");
            columns.Add($"YLowerLimit{i} REAL");
        }

        return string.Join(", ", columns);
    }

    /// <summary>
    /// 构建插入用的表字段名（修复：移除冗余的Concentricity字段）
    /// </summary>
    private string BuildTableColumnsForInsert()
    {
        var columns = new List<string>();
        // 移除冗余的Concentricity字段，避免插入时列重复
        // 平面度字段
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            columns.Add($"Flatness{i}");
        }
        // 高度字段
        for (int i = 1; i <= Parameters.detectParams.m高度测量数; i++)
        {
            columns.Add($"Heights{i}");
        }
        // 坐标Delta字段
        for (int i = 1; i <= 4; i++)
        {
            columns.Add($"DeltaX{i}");
            columns.Add($"DeltaY{i}");
        }
        // 平面度上下限
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            columns.Add($"FlatnessUpperLimit{i}");
            columns.Add($"FlatnessLowerLimit{i}");
        }
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            columns.Add($"HeightsAverages{i}");
        }
        // 高度上下限
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            columns.Add($"HeightsUpperLimit{i}");
            columns.Add($"HeightsLowerLimit{i}");
        }
        // X/Y坐标上下限
        for (int i = 1; i <= 4; i++)
        {
            columns.Add($"XUpperLimit{i}");
            columns.Add($"XLowerLimit{i}");
            columns.Add($"YUpperLimit{i}");
            columns.Add($"YLowerLimit{i}");
        }

        return string.Join(", ", columns);
    }

    /// <summary>
    /// 构建插入用的参数占位符
    /// </summary>
    private string BuildParametersForInsert()
    {
        var parameters = new List<string>();

        // 平面度参数
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            parameters.Add($"@Flatness{i}");
        }
        // 高度参数
        for (int i = 1; i <= Parameters.detectParams.m高度测量数; i++)
        {
            parameters.Add($"@Heights{i}");
        }
        // 坐标Delta参数
        for (int i = 1; i <= 4; i++)
        {
            parameters.Add($"@DeltaX{i}");
            parameters.Add($"@DeltaY{i}");
        }
        // 平面度上下限参数
        for (int i = 1; i <= Parameters.detectParams.m平面度测量数; i++)
        {
            parameters.Add($"@FlatnessUpperLimit{i}");
            parameters.Add($"@FlatnessLowerLimit{i}");
        }
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            parameters.Add($"@HeightsAverages{i}");
        }
        // 高度上下限参数
        for (int i = 1; i <= Parameters.detectParams.m高度工具数; i++)
        {
            parameters.Add($"@HeightsUpperLimit{i}");
            parameters.Add($"@HeightsLowerLimit{i}");
        }
        // X/Y坐标上下限参数
        for (int i = 1; i <= 4; i++)
        {
            parameters.Add($"@XUpperLimit{i}");
            parameters.Add($"@XLowerLimit{i}");
            parameters.Add($"@YUpperLimit{i}");
            parameters.Add($"@YLowerLimit{i}");
        }

        return string.Join(", ", parameters);
    }

    /// <summary>
    /// 批量添加列表参数到SQL命令
    /// </summary>
    private void AddListParameters(SQLiteCommand cmd, List<double> values, string paramPrefix, int count)
    {
        if (values == null || values.Count < count)
        {
            throw new ArgumentException($"列表长度不足：{paramPrefix} 需至少 {count} 个元素", nameof(values));
        }

        for (int i = 0; i < count; i++)
        {
            cmd.Parameters.AddWithValue($"@{paramPrefix}{i + 1}", values[i]);
        }
    }

    /// <summary>
    /// 获取产品+日期的下一个递增序号
    /// </summary>
    private int GetNextSequenceNumber(string productCode, string testDate)
    {
        using (var conn = new SQLiteConnection(_connectionString))
        {
            conn.Open();
            string sql = $@"
SELECT COALESCE(MAX(SequenceNumber), 0) 
FROM MeasurementData 
WHERE ProductCode = @ProductCode AND TestDate = @TestDate;";

            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProductCode", productCode);
                cmd.Parameters.AddWithValue("@TestDate", testDate);

                var result = cmd.ExecuteScalar();
                if (result == DBNull.Value || result == null)
                {
                    return 1;
                }

                if (int.TryParse(result.ToString(), out int maxSeq))
                {
                    return maxSeq + 1;
                }
                return 1;
            }
        }
    }

    /// <summary>
    /// 从DataReader解析检测数据
    /// </summary>
    private MeasurementData ParseMeasurementDataFromReader(SQLiteDataReader reader)
    {
        try
        {
            var data = new MeasurementData();

            // 核心字段
            data.ProductCode = GetReaderValue<string>(reader, "ProductCode");
            data.Barcode = GetReaderValue<string>(reader, "Barcode");
            data.sequenceNumber = reader.StepCount;
            // 基础信息字段
            data.TestTime = GetReaderValue<string>(reader, "TestTime");
            data.MachineNo = GetReaderValue<string>(reader, "MachineNo");
            data.GroupName = GetReaderValue<string>(reader, "GroupName");
            data.TestResult = GetReaderValue<string>(reader, "TestResult");
            data.TestUser = GetReaderValue<string>(reader, "TestUser");
            data.WoNo = GetReaderValue<string>(reader, "WoNo");
            data.TestFlatnessResult = GetReaderValue<string>(reader, "TestFlatnessResult");
            data.TestHeightsResult = GetReaderValue<string>(reader, "TestHeightsResult");
            data.TestConcentricityResult = GetReaderValue<string>(reader, "TestConcentricityResult");
            data.TestPosizationResult = GetReaderValue<string>(reader, "TestPosizationResult");

            // 数值统计字段
            data.FlatnessAverage = GetReaderValue<double>(reader, "FlatnessAverage");
            data.FlatnessMax = GetReaderValue<double>(reader, "FlatnessMax");
            data.FlatnessMin = GetReaderValue<double>(reader, "FlatnessMin");
            data.HeightsAverage = GetReaderValue<double>(reader, "HeightsAverage");
            data.HeightsMax = GetReaderValue<double>(reader, "HeightsMax");
            data.HeightsMin = GetReaderValue<double>(reader, "HeightsMin");
            data.Concentricity = GetReaderValue<double>(reader, "Concentricity");
            data.ConcentricityLimit = GetReaderValue<double>(reader, "ConcentricityLimit");

            // 解析列表字段
            ParseListFromReader(reader, data.Flatness, "Flatness", Parameters.detectParams.m平面度测量数);
            ParseListFromReader(reader, data.Heights, "Heights", Parameters.detectParams.m高度测量数);
            ParseListFromReader(reader, data.DeltaX, "DeltaX", 4);
            ParseListFromReader(reader, data.DeltaY, "DeltaY", 4);
            ParseListFromReader(reader, data.FlatnessUpperLimits, "FlatnessUpperLimit", Parameters.detectParams.m平面度测量数);
            ParseListFromReader(reader, data.FlatnessLowerLimits, "FlatnessLowerLimit", Parameters.detectParams.m平面度测量数);
            ParseListFromReader(reader, data.HeightsAverages, "HeightsAverages", Parameters.detectParams.m高度工具数);
            //ParseListFromReader(reader, data.HeightsUpperLimits, "HeightsUpperLimits", Parameters.detectParams.m高度测量数);
            //ParseListFromReader(reader, data.HeightsLowerLimits, "HeightsLowerLimits", Parameters.detectParams.m高度测量数);
            ParseListFromReader(reader, data.XUpperLimits, "XUpperLimit", 4);
            ParseListFromReader(reader, data.XLowerLimits, "XLowerLimit", 4);
            ParseListFromReader(reader, data.YUpperLimits, "YUpperLimit", 4);
            ParseListFromReader(reader, data.YLowerLimits, "YLowerLimit", 4);

            return data;
        }
        catch (Exception ex)
        {
            LogError($"数据解析失败：{ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 根据产品SN查询检测数据（修复所有已知问题，复用封装方法）
    /// </summary>
    /// <param name="dbFileName">数据库文件名（可选，默认使用类内统一数据库）</param>
    /// <param name="targetBarcode">目标产品SN</param>
    /// <returns>检测数据列表</returns>
    public List<MeasurementData> QueryByProductAndSn(bool m精准匹配, string dbFileName,string targetBarcode)
    {
        var result = new List<MeasurementData>();
        // 1. 数据库路径（根据实际情况修改）
        string dbDir = @"D:\检测数据";
        string dbFilePath = Path.Combine(dbDir, dbFileName);

        // 2. 检查数据库文件是否存在
        if (!File.Exists(dbFilePath))
        {
            Frm_主窗体.logger?.Error($"数据库文件不存在：{dbFilePath}",true);
            return result;
        }
        string querySql;
        if (m精准匹配)
        {
            // 3. 构建SQL查询（参数化，避免硬编码）
            querySql = @"SELECT * FROM MeasurementData WHERE Barcode = @TargetBarcode ORDER BY TestTime DESC, Id DESC;";  // 按时间和序号倒序
        }
        else
        {
            querySql = @"SELECT * FROM MeasurementData WHERE Barcode LIKE @TargetBarcode ORDER BY TestTime DESC, Id DESC;";  // 按时间和序号倒序
        }
            // 4. 连接字符串
            string connectionString = $"Data Source={dbFilePath};Version=3;Pooling=true;Journal Mode=WAL;";

        lock (_lockObject) // 添加线程安全锁
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    using (var cmd = new SQLiteCommand(querySql, conn))
                    {
                        if (m精准匹配)
                        {
                            // 添加参数（精准匹配Barcode）
                            cmd.Parameters.AddWithValue("@TargetBarcode", targetBarcode ?? string.Empty);
                        }
                        else
                        {
                            string fuzzyBarcode = $"%{targetBarcode ?? string.Empty}%"; // 前后模糊（推荐）
                            cmd.Parameters.AddWithValue("@TargetBarcode", fuzzyBarcode);
                        }
                        using (var reader = cmd.ExecuteReader())
                        {
                            // 检查是否有数据
                            if (!reader.HasRows)
                            {
                                string infoMsg = "未查询到符合条件的数据";
                                Frm_主窗体.logger?.Info(infoMsg, true);
                                LogInfo(infoMsg);
                                return result;
                            }

                            // 5. 解析查询结果（复用封装方法，安全高效）
                            while (reader.Read())
                            {
                                var data = ParseMeasurementDataFromReader(reader);
                                if (data != null)
                                {
                                    result.Add(data);
                                }
                            }
                        }
                    }
                }

                string successMsg = $"查询完成，共获取 {result.Count} 条数据";
                Frm_主窗体.logger?.Info(successMsg, false);
                LogInfo(successMsg);
            }
            catch (Exception ex)
            {
                string errorMsg = $"查询出错：{ex.Message}";
                Frm_主窗体.logger?.Error(errorMsg, true);
                LogError(errorMsg);
            }
        }

        return result;
    }

    /// <summary>
    /// 从DataReader解析列表数据
    /// </summary>
    private void ParseListFromReader(SQLiteDataReader reader, List<double> list, string columnPrefix, int count)
    {
        for (int i = 0; i < count; i++)
        {
            string columnName = $"{columnPrefix}{i + 1}";
            list[i] = GetReaderValue<double>(reader, columnName);
        }
    }

    /// <summary>
    /// 安全获取Reader中的值（处理DBNull）
    /// </summary>
    private T GetReaderValue<T>(SQLiteDataReader reader, string columnName)
    {
        try
        {
            int ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
            {
                return default(T);
            }

            object value = reader.GetValue(ordinal);
            if (value is T tValue)
            {
                return tValue;
            }

            // 尝试类型转换（主要针对数值类型）
            if (typeof(T) == typeof(double) && value is IConvertible convertible)
            {
                return (T)(object)convertible.ToDouble(null);
            }
            if (typeof(T) == typeof(string))
            {
                return (T)(object)value.ToString();
            }

            return default(T);
        }
        catch
        {
            return default(T);
        }
    }

    /// <summary>
    /// 日志输出（兼容窗体日志+控制台兜底，输出统一）
    /// </summary>
    private void LogInfo(string message)
    {
        string logMsg = $"[INFO {DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        Console.WriteLine(logMsg);
        // 兼容窗体日志，避免空引用
        Frm_主窗体.logger?.Info(message, false);
    }

    /// <summary>
    /// 错误日志输出（兼容窗体日志+控制台兜底，输出统一）
    /// </summary>
    private void LogError(string message)
    {
        string logMsg = $"[ERROR {DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
        Console.WriteLine(logMsg);
        // 兼容窗体日志，避免空引用
        Frm_主窗体.logger?.Error(message, false);
    }
    #endregion

    #region 资源释放（IDisposable 实现）
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            _disposed = true;
            // 释放托管资源（SQLite连接由using自动释放，此处无需额外处理）
            if (disposing)
            {
                // 清理缓存等托管资源（当前无额外托管资源）
            }
        }
    }

    ~SqliteDataLogger()
    {
        Dispose(false);
    }
    #endregion
}