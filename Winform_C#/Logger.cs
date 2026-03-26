using HslCommunication.LogNet;
using HslCommunication.Profinet.OpenProtocol;
using LjdCSSampleApp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 昆山曼赫电子科技
{
    public enum LogLevel
    {
        信息,
        警告,
        错误,
        调试,
        成功
    }

    public class LogItem
    {
        public DateTime Timestamp { get; set; }
        public LogLevel Level { get; set; }
        public string Message { get; set; }
        public Color Color { get; set; }

        public LogItem(LogLevel level, string message)
        {
            Timestamp = DateTime.Now;
            Level = level;
            Message = message;
            Color = GetLevelColor(level);
        }

        private Color GetLevelColor(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.信息:
                    return Color.Black;
                case LogLevel.警告:
                    return Color.Orange;
                case LogLevel.错误:
                    return Color.Red;
                case LogLevel.调试:
                    return Color.Gray;
                case LogLevel.成功:
                    return Color.Green;
                default:
                    return Color.Black;
            }
        }

        public override string ToString()
        {
            return string.Format("[{0:yyyy-MM-dd HH:mm:ss}] [{1}] {2}", Timestamp, Level, Message);
        }
    }

    public class ColoredLogger
    {
        private ListBox _listBox;
        private int _maxItems;
        private bool _showTimestamp;
        static string pathD = @"D:\";
        static string path = @"D:\Logs";
        static string pathError = @"C:\Logs";
        static string pathModify = @"D:\LogsModify";
        static string pathModifyError = @"C:\LogsModify";
        public static ILogNet iLogNet = new LogNetDateTime(Directory.Exists(pathD) ? path : pathError, GenerateMode.ByEveryHour);

        public static ILogNet iLogNetModify = new LogNetDateTime(Directory.Exists(pathD) ? pathModify : pathModifyError, GenerateMode.ByEveryHour);
        public ColoredLogger(ListBox listBox, int maxItems = 500, bool showTimestamp = true)
        {
            _listBox = listBox ?? throw new ArgumentNullException(nameof(listBox));
            _maxItems = maxItems;
            _showTimestamp = showTimestamp;
            SetupListBox();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param 修改参数名称="message"></param>
        /// <param 旧值="oldValue"></param>
        /// <param 新值="newValue"></param>
        public void InfoModify(string message, string oldValue, string newValue)
        {
            if(!oldValue.Equals(newValue))
            {
                Log(LogLevel.信息, message);
                iLogNetModify.WriteInfo($"参数--{message}--由旧值: {oldValue} -> 修改为新值: {newValue} ");
            }
           
        }
        public void InfoModify(string message)
        {
            iLogNetModify.WriteInfo(message);
        }
        private void SetupListBox()
        {
            _listBox.DrawMode = DrawMode.OwnerDrawFixed;
            _listBox.DrawItem += ListBox_DrawItem;
            _listBox.HorizontalScrollbar = true;
        }

        public void Log(LogLevel level, string message)
        {
            if (_listBox.InvokeRequired)
            {
                _listBox.Invoke(new Action<LogLevel, string>(Log), level, message);
            }
            else
            {
                var logItem = new LogItem(level, message);
                AddLogItem(logItem);
            }
        }

        public void Info(string message,bool iShow)
        {
            Log(LogLevel.信息, message);
            iLogNet.WriteInfo(message);
            if(iShow)
            {
                MessageBox.Show(message, "信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        

        public void Warning(string message, bool iShow)
        {
            Log(LogLevel.警告, message);
            iLogNet.WriteWarn(message);
            if (iShow)
            {
                MessageBox.Show(message, "警告 Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void Error(string message, bool iShow)
        {
            Log(LogLevel.错误, message);
            iLogNet.WriteError(message);
            if (iShow)
            {
                MessageBox.Show(message, "错误 Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Debug(string message, bool iShow)
        {
            Log(LogLevel.调试, message);
            iLogNet.WriteDebug(message);
            if (iShow)
            {
                MessageBox.Show(message, "调试 Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void Success(string message, bool iShow)
        {
            Log(LogLevel.成功, message);
            iLogNet.WriteInfo(message);
            if (iShow)
            {
                MessageBox.Show(message, "成功 Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddLogItem(LogItem logItem)
        {
            _listBox.Items.Add(logItem);

            // 自动滚动到最后
           

            // 限制日志数量
            while (_listBox.Items.Count > _maxItems)
            {
                _listBox.Items.RemoveAt(0);
            }
            _listBox.TopIndex = _listBox.Items.Count - 1;
        }

        private void ListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _listBox.Items.Count) return;

            // 绘制背景
            e.DrawBackground();

            if (_listBox.Items[e.Index] is LogItem logItem)
            {
                // 设置文本颜色
                using (Brush brush = new SolidBrush(logItem.Color))
                {
                    string displayText = _showTimestamp ?
                        logItem.ToString() :
                        string.Format("[{0}] {1}", logItem.Level, logItem.Message);

                    e.Graphics.DrawString(displayText, e.Font, brush, e.Bounds);
                }

                // 绘制焦点矩形
                if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
                    e.DrawFocusRectangle();
            }
            else
            {
                // 如果不是LogItem，使用默认绘制
                using (Brush brush = new SolidBrush(_listBox.ForeColor))
                {
                    e.Graphics.DrawString(_listBox.Items[e.Index].ToString(),
                        e.Font, brush, e.Bounds);
                }
            }
        }

        public void Clear()
        {
            if (_listBox.InvokeRequired)
            {
                _listBox.Invoke(new Action(Clear));
            }
            else
            {
                _listBox.Items.Clear();
            }
        }

        public void SetMaxItems(int maxItems)
        {
            _maxItems = maxItems;
        }

        public int GetLogCount()
        {
            if (_listBox.InvokeRequired)
            {
                return (int)_listBox.Invoke(new Func<int>(GetLogCount));
            }
            else
            {
                return _listBox.Items.Count;
            }
        }


    }
}