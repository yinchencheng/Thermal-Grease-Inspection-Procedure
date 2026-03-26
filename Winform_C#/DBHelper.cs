using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 昆山曼赫电子科技
{
    public class DBHelper
    {
        private static string dbPath = "UserDB.db";
        private static string connectionString = $"Data Source={dbPath};Version=3;";

        // 初始化数据库（原有代码，不变）
        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    // 创建用户表
                    string sql = @"CREATE TABLE Users (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Username TEXT NOT NULL UNIQUE,
                                    Password TEXT NOT NULL,
                                    Role TEXT NOT NULL)";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.ExecuteNonQuery();

                    // 添加默认管理员用户
                    AddUser("admin", "admin123", "管理员");
                    // 添加其他测试用户（开发员用户仅初始化时添加，后续禁止新增/删除）
                    AddUser("developer", "developer123", "开发员");
                    AddUser("debugger", "debugger123", "调试员");
                    AddUser("operator", "operator123", "操作员");
                }
            }
        }

        // 验证用户登录（原有代码，不变）
        public static string ValidateUser(string username, string password)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Role FROM Users WHERE Username = @Username AND Password = @Password";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                object result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        // 优化：添加用户 - 禁止新增开发员用户
        public static bool AddUser(string username, string password, string role)
        {
            try
            {
                // 核心限制1：禁止新增开发员用户（判断角色是否为开发员，直接返回false）
                if (string.Equals(role, "开发员", StringComparison.OrdinalIgnoreCase))
                {
                    Frm_主窗体.logger.Warning($"您无权添加用户:开发员", true);
                    return false;
                }

                // 原有逻辑：校验用户是否已存在
                if (UserExists(username))
                {
                    Frm_主窗体.logger.Warning($"用户 {username} 已存在，无法添加",true);
                    return false;
                }

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Role", role);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // 修改密码（原有代码，不变）
        public static bool ChangePassword(string username, string newPassword)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE Users SET Password = @NewPassword WHERE Username = @Username";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@NewPassword", newPassword);
                cmd.Parameters.AddWithValue("@Username", username);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 检查用户是否存在（原有代码，不变）
        public static bool UserExists(string username)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        // 优化：删除用户 - 禁止删除开发员 + 保留最后一个管理员
        public static bool DeleteUser(string username)
        {
            try
            {
                // 先校验用户是否存在，不存在直接返回false
                if (!UserExists(username))
                {
                    return false;
                }

                // 核心限制2：禁止删除开发员用户（先获取该用户角色）
                string userRole = GetUserRole(username);
                if (string.Equals(userRole, "开发员", StringComparison.OrdinalIgnoreCase))
                {
                    Frm_主窗体.logger.Warning($"您无权删除用户 {username}:开发员", true);
                    return false;
                }

                // 核心限制3：保留最后一个管理员（若要删除的是管理员，先统计管理员总数）
                if (string.Equals(userRole, "管理员", StringComparison.OrdinalIgnoreCase))
                {
                    int adminCount = GetRoleUserCount("管理员");
                    // 若管理员总数仅为1，禁止删除（保留最后一个）
                    if (adminCount <= 1)
                    {
                        Frm_主窗体.logger.Warning($"已是最后一个管理员账户 {username}:无法删除", true);
                        return false;
                    }
                }

                // 原有删除逻辑
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Users WHERE Username = @Username";
                    SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Username", username);

                    int affectedRows = cmd.ExecuteNonQuery();
                    return affectedRows > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // 新增辅助方法：根据用户名获取用户角色
        private static string GetUserRole(string username)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Role FROM Users WHERE Username = @Username";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", username);

                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? string.Empty;
            }
        }

        // 新增辅助方法：统计指定角色的用户总数
        private static int GetRoleUserCount(string role)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Users WHERE Role = @Role";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Role", role);

                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    }
}