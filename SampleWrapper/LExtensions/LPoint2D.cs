using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;
using System.Drawing;

namespace LjdSampleWrapper
{
    internal static partial class Extensions
    {
        public static bool IsEnableF(this LDPoint2D point)
        {
            return point.X.IsEnableF() && point.Y.IsEnableF();
        }

        public static bool ToPointF(this LDPoint2D point,out PointF pointF)
        {
            pointF = point.IsEnableF() ? new PointF(((float)point.X), ((float)point.Y)) : new PointF(float.NaN, float.NaN);
            return pointF.X.IsEnable();
        }
    }
}
