using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LjdSampleWrapper
{
    internal static partial class Extensions
    {
        public static bool IsEnable(this double dbl)
        {
            return !double.IsNaN(dbl) && !double.IsInfinity(dbl);
        }
        public static bool IsEnable(this double dbl,double minVal,double maxVal)
        {
            return dbl.IsEnable() && dbl >= minVal && dbl <= maxVal;
        }
        public static bool IsEnableF(this double dbl)
        {
            return dbl.IsEnable(float.MinValue, float.MaxValue);
        }
        public static double Between(this double dbl,double minVal,double maxVal)
        {
            return dbl.IsEnable(minVal, maxVal) ? dbl : dbl > maxVal ? maxVal : minVal;
        }
        public static bool IsEnable(this float flt)
        {
            return !double.IsNaN(flt) && !double.IsInfinity(flt);
        }
        public static bool IsEnable(this float dbl, float minVal, float maxVal)
        {
            return dbl.IsEnable() && dbl >= minVal && dbl <= maxVal;
        }
        public static float Between(this float flt,float minVal,float maxVal)
        {
            return flt.IsEnable(minVal, maxVal) ? flt : flt > maxVal ? maxVal : minVal;
        }
        public static bool IsEnable(this int val, int minVal, int maxVal)
        {
            return val >= minVal && val <= maxVal;
        }
        public static int Between(this int val, int minVal, int maxVal)
        {
            return val.IsEnable(minVal,maxVal) ? val : val > maxVal ? maxVal : minVal;
        }
        public static bool IsEnable(this decimal val, decimal minVal, decimal maxVal)
        {
            return val >= minVal && val <= maxVal;
        }
        public static decimal Between(this decimal val, decimal minVal, decimal maxVal)
        {
            return val.IsEnable(minVal, maxVal) ? val : val > maxVal ? maxVal : minVal;
        }
    }
}
