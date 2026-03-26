using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LjdSampleWrapper
{
    public static class DotNetFunc
    {
        /// <summary>
        /// 判断对应.Net对象是否为NULL
        /// </summary>
        public static bool IsNullObject(this object obj)
        {
            return obj == null;
        }
    }
}
