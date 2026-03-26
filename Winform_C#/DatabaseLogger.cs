using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using static CsvDataLogger;

public class SQLiteDataManager : IDisposable
{
    private string _connectionString;
    private SQLiteConnection _connection;
    private string _databasePath;

    public SQLiteDataManager(string databasePath = null)
    {
        _databasePath = databasePath ?? Path.Combine(Parameters.detectParam._CSVSavePath, "检测数据", "MeasurementData.db");
        _connectionString = $"Data Source={_databasePath};Version=3;";
        _connection = new SQLiteConnection(_connectionString);
        InitializeDatabase();
    }

    /// <summary>
    /// 初始化数据库和表结构
    /// </summary>
    private void InitializeDatabase()
    {
        try
        {
            _connection.Open();

            // 创建表的SQL语句
            string createTableSql = @"
                CREATE TABLE IF NOT EXISTS MeasurementData (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SN TEXT NOT NULL,
                    Result TEXT NOT NULL,
                    Time DATETIME NOT NULL,
                    DeltaX REAL NOT NULL,
                    DeltaY REAL NOT NULL,";

            // 动态添加Height和Flatness字段
            for (int i = 1; i <= 25; i++)
            {
                createTableSql += $"Height{i} REAL NOT NULL DEFAULT 0,";
            }

            for (int i = 1; i <= 25; i++)
            {
                createTableSql += $"Flatness{i} REAL NOT NULL DEFAULT 0";
                if (i < 25) createTableSql += ",";
            }

            createTableSql += ");";

            // 创建索引以提高查询性能
            string createIndexSql = @"
                CREATE INDEX IF NOT EXISTS idx_SN ON MeasurementData(SN);
                CREATE INDEX IF NOT EXISTS idx_Time ON MeasurementData(Time);";

            using (var command = new SQLiteCommand(createTableSql, _connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(createIndexSql, _connection))
            {
                command.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"数据库初始化失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 插入测量数据
    /// </summary>
    public bool InsertData(MeasurementData data)
    {
        try
        {
            string insertSql = @"
                INSERT INTO MeasurementData 
                (ID, SN, Result, Time, DeltaX, DeltaY, ";

            // 添加Height字段
            for (int i = 1; i <= 25; i++)
            {
                insertSql += $"Height{i},";
            }

            // 添加Flatness字段
            for (int i = 1; i <= 25; i++)
            {
                insertSql += $"Flatness{i}";
                if (i < 25) insertSql += ",";
            }

            insertSql += @")
                VALUES (@ID, @SN, @Result, @Time, @DeltaX, @DeltaY, ";

            // 添加Height参数
            for (int i = 1; i <= 25; i++)
            {
                insertSql += $"@Height{i},";
            }

            // 添加Flatness参数
            for (int i = 1; i <= 25; i++)
            {
                insertSql += $"@Flatness{i}";
                if (i < 25) insertSql += ",";
            }

            insertSql += ")";

            using (var command = new SQLiteCommand(insertSql, _connection))
            {
                command.Parameters.AddWithValue("@ID", data.ID);
                command.Parameters.AddWithValue("@SN", data.SN);
                command.Parameters.AddWithValue("@Result", data.Result);
                command.Parameters.AddWithValue("@Time", data.Time);
                command.Parameters.AddWithValue("@DeltaX1", data.DeltaX1);
                command.Parameters.AddWithValue("@DeltaY1", data.DeltaY1);
                command.Parameters.AddWithValue("@DeltaX2", data.DeltaX2);
                command.Parameters.AddWithValue("@DeltaY2", data.DeltaY2);
                command.Parameters.AddWithValue("@DeltaX3", data.DeltaX3);
                command.Parameters.AddWithValue("@DeltaY3", data.DeltaY3);
                command.Parameters.AddWithValue("@DeltaX4", data.DeltaX4);
                command.Parameters.AddWithValue("@DeltaY4", data.DeltaY4);

                // 添加Height参数值
                for (int i = 0; i < 25; i++)
                {
                    command.Parameters.AddWithValue($"@Height{i + 1}", data.Heights[i]);
                }

                // 添加Flatness参数值
                for (int i = 0; i < data.Flatness.Count; i++)
                {
                    command.Parameters.AddWithValue($"@Flatness{i + 1}", data.Flatness[i]);
                }

                int result = command.ExecuteNonQuery();
                return result > 0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"插入数据失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 根据扫码结果查询指定时间范围内的数据
    /// </summary>
    public List<MeasurementData> QueryDataBySNAndTime(string sn, DateTime startTime, DateTime? endTime = null)
    {
        var results = new List<MeasurementData>();

        try
        {
            string querySql = @"
                SELECT * FROM MeasurementData 
                WHERE SN = @SN AND Time >= @StartTime";

            if (endTime.HasValue)
            {
                querySql += " AND Time <= @EndTime";
            }

            querySql += " ORDER BY Time ASC";

            using (var command = new SQLiteCommand(querySql, _connection))
            {
                command.Parameters.AddWithValue("@SN", sn);
                command.Parameters.AddWithValue("@StartTime", startTime);

                if (endTime.HasValue)
                {
                    command.Parameters.AddWithValue("@EndTime", endTime.Value);
                }

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var data = ReadDataFromReader(reader);
                        results.Add(data);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"查询数据失败: {ex.Message}");
        }

        return results;
    }

    /// <summary>
    /// 导出指定时间范围内的数据到CSV文件
    /// </summary>
    public bool ExportDataToCsv(string sn, DateTime startTime, DateTime? endTime, string filePath)
    {
        try
        {
            var dataList = QueryDataBySNAndTime(sn, startTime, endTime);

            if (dataList.Count == 0)
            {
                Console.WriteLine("没有找到要导出的数据");
                return false;
            }

            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // 写入CSV表头
                var header = new StringBuilder();
                header.Append("Id,SN,Result,Time,DeltaX,DeltaY,");

                for (int i = 1; i <= 25; i++)
                {
                    header.Append($"Height{i},");
                }

                for (int i = 1; i <= 25; i++)
                {
                    header.Append($"Flatness{i}");
                    if (i < 25) header.Append(",");
                }

                writer.WriteLine(header.ToString());

                // 写入数据
                foreach (var data in dataList)
                {
                    var line = new StringBuilder();
                    line.Append($"{data.ID},{data.SN},{data.Result},{data.Time:yyyy-MM-dd HH:mm:ss},{data.DeltaX1},{data.DeltaY1},{data.DeltaX2},{data.DeltaY2},{data.DeltaX3},{data.DeltaY3},{data.DeltaX4},{data.DeltaY4},");

                    for (int i = 0; i < 25; i++)
                    {
                        line.Append($"{data.Heights[i]},");
                    }

                    for (int i = 0; i < 25; i++)
                    {
                        line.Append($"{data.Flatness[i]}");
                        if (i < 24) line.Append(",");
                    }

                    writer.WriteLine(line.ToString());
                }
            }

            Console.WriteLine($"数据已成功导出到: {filePath}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"导出数据失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 从DataReader读取数据到对象
    /// </summary>
    private MeasurementData ReadDataFromReader(SQLiteDataReader reader)
    {
        var data = new MeasurementData
        {
            ID = reader.GetInt32(0),
            SN = reader.GetString(1),
            Result = reader.GetString(2),
            Time = reader.GetDateTime(3).ToString("F"),
            DeltaX1 = reader.GetDouble(4),
            DeltaY1 = reader.GetDouble(5),
            DeltaX2 = reader.GetDouble(7),
            DeltaY2 = reader.GetDouble(8),
            DeltaX3 = reader.GetDouble(9),
            DeltaY3 = reader.GetDouble(10),
            DeltaX4 = reader.GetDouble(11),
            DeltaY4 = reader.GetDouble(12)
        };

        // 读取Height数据
        for (int i = 0; i < 25; i++)
        {
            data.Heights[i] = reader.GetDouble(13 + i);
        }

        // 读取Flatness数据
        for (int i = 0; i < 25; i++)
        {
            data.Flatness[i] = reader.GetDouble(38 + i);
        }

        return data;
    }

    /// <summary>
    /// 获取所有不同的SN列表
    /// </summary>
    public List<string> GetAllSN()
    {
        var snList = new List<string>();

        try
        {
            string querySql = "SELECT DISTINCT SN FROM MeasurementData ORDER BY SN";

            using (var command = new SQLiteCommand(querySql, _connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    snList.Add(reader.GetString(0));
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取SN列表失败: {ex.Message}");
        }

        return snList;
    }

    public void Dispose()
    {
        _connection?.Close();
        _connection?.Dispose();
    }
}