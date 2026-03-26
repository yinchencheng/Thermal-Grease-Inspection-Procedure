using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using LjDevExt;

namespace LjdSampleWrapper
{
    internal abstract class LLoopBuffer<T> :IDisposable
    {
        public readonly int BufferSize;
        private readonly int TimeoutMs;
        protected readonly T[] Objects;
        private readonly object[] Locker;
        private int NextBufferIdx;
        public int OldestIndex => NextBufferIdx > 0 ? Math.Max(0, NextBufferIdx - BufferSize) : -1;
        public int NewestIndex => NextBufferIdx - 1;
        private bool TryGetBufferIndex(int objIdx,out int bufIdx)
        {
            bufIdx = objIdx.IsEnable(OldestIndex, NextBufferIdx) ? objIdx % BufferSize : -1;
            return bufIdx > -1;
        }
        protected bool TryLock(int objIdx,out int bufIdx)
        {
            if(!TryGetBufferIndex(objIdx,out bufIdx)) { return false; }
            return Monitor.TryEnter(Locker[bufIdx], TimeoutMs);
        }
        protected void Unlock(int objIdx)
        {
            if(!TryGetBufferIndex(objIdx,out int bufIdx)) { return; }
            if(Monitor.IsEntered(Locker[bufIdx]))
            {
                Monitor.Exit(Locker[bufIdx]);
            }
        }
        public virtual bool AppendValue(T value)
        {
            bool locked = false;
            int targetIdx = -1;
            try
            {
                if (Monitor.TryEnter(Objects,TimeoutMs))
                {
                    locked = TryLock(NextBufferIdx, out int bufIdx);
                    if (locked)
                    {
                        targetIdx = NextBufferIdx;
                        Objects[bufIdx] = value;
                        NextBufferIdx++;
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (Monitor.IsEntered(Objects))
                {
                    Monitor.Exit(Objects);
                }
                if (locked && targetIdx > -1)
                {
                    Unlock(targetIdx);
                }
            }          
        }
        public virtual bool TryGetValue(int objIdx,out T value)
        {
            if(TryLock(objIdx,out int BufIdx))
            {
                value = Objects[BufIdx];
                Unlock(objIdx);
                return true;
            }
            else
            {
                value = default(T);
                return false;
            }
        }
        public virtual bool Last(out int objIdx,out T value)
        {
            int maxIdx = NewestIndex;
            if(TryGetValue(maxIdx, out T tmpValue))
            {
                objIdx = maxIdx;
                value = tmpValue;
                return true;
            }
            objIdx = -1;
            value = default(T);
            return false;
        }
        public virtual bool TryGetValues(int endIdx,int count,out T[] value)
        {
            List<T> tmpValues = new List<T>();
            int startIdx = Math.Max(OldestIndex, endIdx - count + 1);
            while(startIdx <= endIdx)
            {
                if(TryGetValue(startIdx, out T tmpValue))
                {
                    tmpValues.Add(tmpValue);
                }
                startIdx++;
            }
            value = tmpValues.ToArray();
            return tmpValues.Any();
        }
        protected virtual void DisposeObj(T obj)
        {
            return;
        }
        public void Dispose()
        {
            if(Objects != null)
            {
                for(int i = 0;i < Objects.Length;i++)
                {
                    DisposeObj(Objects[i]);
                    Objects[i] = default(T);
                }
            }
            NextBufferIdx = 0;
        }

        public LLoopBuffer(int bufSize,int timeoutMs)
        {
            BufferSize = Math.Max(3, bufSize);
            TimeoutMs = timeoutMs.Between(50, 5000);
            Objects = new T[BufferSize];
            Locker = new object[BufferSize];
            for(int i = 0;i < BufferSize;i++)
            {
                Locker[i] = new object();
            }
            NextBufferIdx = 0;
        }
    }
    internal class ReusltLoopBuffer : LLoopBuffer<LjdExecuteResult>
    {
        public LjdExecuteResult this[int Index] => TryGetValue(Index,out LjdExecuteResult value) ? value : null;
        public int Length => NewestIndex + 1;
        public bool AppendResult(LjdExecuteResult result)
        {
            if(AppendValue(result))
            {
                result.Index = Length - 1;
                return true;
            }
            return false;
        }
        public bool GetOldest(out LjdExecuteResult result)
        {
            return GetResult(OldestIndex, out result);
        }
        public bool GetNewest(out LjdExecuteResult result)
        {
            return Last(out int idx, out result);
        }
        public bool GetResult(int index,out LjdExecuteResult result)
        {
            return TryGetValue(index, out result);
        }
        public bool GetResults(out LjdExecuteResult[] results)
        {
            return GetResults(NewestIndex, BufferSize, out results);
        }
        public bool GetResults(int endIndex,int count,out LjdExecuteResult[] results)
        {
            return TryGetValues(endIndex, count, out results);
        }
        public bool GetNewestResults(int count,out LjdExecuteResult[] results)
        {
            return GetResults(NewestIndex, count, out results);
        }
        public ReusltLoopBuffer(int LoopLength):base(LoopLength,250)
        {

        }
    }
}
