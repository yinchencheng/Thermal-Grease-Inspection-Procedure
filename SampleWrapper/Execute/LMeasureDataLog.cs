using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using System.Threading;

namespace LjdSampleWrapper
{
    internal interface ILDataLog
    {
        bool GetTitles(out string[] titles);
        bool TryAppendData(object[] datas);
        bool TryGetDatas(int index, int maxReadCount,out int nextReadIdx,out object[][] datas);
    }
    internal abstract class LDataLogBase:ILDataLog
    {
        private string[] _titles = null;
        private readonly int _bufferLength = 0;
        private int _nextIndex = 0;
        private readonly object[][] _datas = null;
        protected void SetTitles(string[] titles)
        {
            _titles = titles;
        }
        public bool GetTitles(out string[] titles)
        {
            titles = _titles == null || _titles.Length == 0 ? null : _titles;
            return titles != null;
        }
        private int GetBufferIdx(int idx)
        {
            return idx < 0 ? -1 : idx % _bufferLength;
        }
        protected bool TryLock()
        {
            return  Monitor.TryEnter(_datas,100);
        }
        protected void Unlock()
        {
            if (Monitor.IsEntered(_datas))
            {
                Monitor.Exit(_datas);
            }
        }
        private bool TryGetData(int idx,out object[] data)
        {
            int bufferIdx = GetBufferIdx(idx);
            data = bufferIdx < 0 ? null : _datas[GetBufferIdx(idx)];
            return data != null;
        }
        private bool TryGetColData<T>(int idx,int colIdx,out T data)
        {
            if(colIdx > -1 && TryGetData(idx,out object[] rowData) && colIdx < rowData.Length &&
                rowData[colIdx] != null && typeof(T).IsAssignableFrom(rowData[colIdx].GetType()))
            {
                data = (T)rowData[colIdx];
                return true;
            }
            else
            {
                data = default(T);
                return false;
            }
        }
        public bool TryGetDatas(int index, int maxReadCount,out int nextReadIdx, out object[][] datas)
        {
            nextReadIdx = -1;
            datas = null;
            int maxIdx = Math.Min(index + maxReadCount - 1, _nextIndex - 1);
            int readIdx = Math.Max(index < 0 ? 0 : index ,_nextIndex - _bufferLength);
            int readCount = Math.Min(maxIdx - readIdx + 1, maxReadCount);
            if(readCount <= 0 || !TryLock()) { return false; }
            datas = new object[readCount][];
            for(int i = 0;i < readCount; i++)
            {
                datas[i] = TryGetData(readIdx + i, out object[] data) ? data : new object[0];
            }
            nextReadIdx = readIdx + readCount + 1;
            Unlock();
            return true;
        }
        public bool TryGetColDatas<T>(int index,int colIdx, int maxReadCount, out int nextReadIdx, out T[] datas)
        {
            nextReadIdx = -1;
            datas = null;
            int maxIdx = Math.Min(index + maxReadCount - 1, _nextIndex - 1);
            int readIdx = Math.Max(index < 0 ? 0 : index, _nextIndex - _bufferLength);
            int readCount = Math.Min(maxIdx - readIdx + 1, maxReadCount);
            if (readCount <= 0 || !TryLock()) { return false; }
            datas = new T[readCount];
            for (int i = 0; i < readCount; i++)
            {
                if(!TryGetColData(readIdx + i, colIdx, out datas[i]))
                {
                    return false;
                }
            }
            nextReadIdx = readIdx + readCount + 1;
            Unlock();
            return true;
        }
        public bool TryGetDatas(int maxReadCount, out object[][] datas)
        {
            return TryGetDatas(_nextIndex - maxReadCount, maxReadCount, out int nextReadIdx, out datas);
        }
        public bool TryGetColDatas<T>(int maxReadCount,int colIdx,out T[] datas)
        {
            return TryGetColDatas(_nextIndex - maxReadCount,colIdx, maxReadCount, out int nextReadIdx, out datas);
        }
        public virtual bool TryAppendData(object[] datas)
        {
            if (TryLock())
            {
                int bufferIdx = GetBufferIdx(_nextIndex);
                bool result = false;
                if (bufferIdx > -1 && datas != null && datas.Length == _titles.Length)
                {
                    _datas[bufferIdx] = datas;
                    _nextIndex++;
                    result = true;
                }
                Unlock();
                return result;
            }
            return false;
        }
        public LDataLogBase(int bufferLength)
        {
            _bufferLength = bufferLength;
            _datas = new object[_bufferLength][];
        }
    }
    internal class LJudgeDataLog : LDataLogBase
    {
        private readonly int _judgeCount = 0;
        public int JudgeCount => _judgeCount;
        public int NGCount { get; private set; } = 0;
        public bool TryAppend(int executeIdx,bool isAllJudgeOK,LResultJudge[] judges)
        {
            if((judges == null ? 0 : judges.Length) != _judgeCount) { return false; }
            object[] values = new object[2 + _judgeCount * 2];
            values[0] = executeIdx;
            values[1] = isAllJudgeOK ? "OK" : "NG";
            for (int i = 0;i < _judgeCount; i++)
            {
                int tmpIdx = i * 2;
                values[tmpIdx + 2] = judges[i].Value;
                values[tmpIdx + 3] = judges[i].Judgement;
            }
            NGCount = isAllJudgeOK ? NGCount : NGCount + 1;
            return TryAppendData(values);
        }
        public LJudgeDataLog(LResultJudge[] judges) : base(1024)
        {
            _judgeCount = Math.Max(0, judges == null ? 0 : judges.Length);
            string[] titles = new string[2 + _judgeCount * 2];
            titles[0] = "编号";
            titles[1] = "综合判定";
            for (int i = 0;i < _judgeCount; i++)
            {
                titles[i * 2 + 2] = string.Format("{0:D} {1:S}",i + 1,judges[i].ResultName);
                titles[i * 2 + 3] = string.Format("{0:D} {1:S}", i + 1, "判定");
            }
            SetTitles(titles);
        }
    }
    internal class LOutputDataLog : LDataLogBase
    {
        private readonly int _dataCount = 0;
        public int DataCount => _dataCount;
        public bool TryAppend(int executeIdx, LOutputTarget[] targets)
        {
            if (targets == null || targets.Length != _dataCount) { return false; }
            object[] values = new object[1 + _dataCount];
            values[0] = executeIdx;
            for (int i = 0; i < _dataCount; i++)
            {
                values[i + 1] = targets[i].Value;
            }
            return TryAppendData(values);
        }
        public LOutputDataLog(LOutputTarget[] outputTargets) : base(1024)
        {
            _dataCount = Math.Max(0, outputTargets == null ? 0 : outputTargets.Length);
            string[] titles = new string[1 + _dataCount];
            titles[0] = "编号";
            for (int i = 0; i < _dataCount; i++)
            {
                titles[i + 1] = string.Format("{0:D} {1:S}", i + 1, outputTargets[i].Title); 
            }
            SetTitles(titles);
        }
    }

}
