using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        private ReusltLoopBuffer resultBuffer = null;
        public bool GetResults(out LjdExecuteResult[] results)
        {
            results = null;
            return resultBuffer != null && resultBuffer.GetResults(out results);
        }
    }
}
