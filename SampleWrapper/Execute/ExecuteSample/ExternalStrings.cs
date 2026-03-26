using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Collections;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        private ConcurrentQueue<string> _externalStringQueue = new ConcurrentQueue<string>();
        public bool AppendExternalString(string[] texts)
        {
            if(texts == null || texts.Length == 0) { return false; }
            int appendCount = 0;
            for(int i = 0;i < texts.Length;i++)
            {
                if (texts[i] != null) { _externalStringQueue.Enqueue(texts[i]);appendCount++; }
            }
            return appendCount > 0;
        }
        public bool GetNextExternalString(out string text,bool dequeue)
        {
            text = (dequeue ? 
                _externalStringQueue.TryDequeue(out string tmpText) 
                : _externalStringQueue.TryPeek(out tmpText)) ? tmpText : null;
            return tmpText != null;
        }
        public bool GetExternalStrings(out string[] texts)
        {
            texts = _externalStringQueue.ToArray();
            return texts != null && texts.Any();
        }
        public void ClearExternalString()
        {
            while(_externalStringQueue.TryDequeue(out string tmpText))
            {

            }
        }
    }
}
