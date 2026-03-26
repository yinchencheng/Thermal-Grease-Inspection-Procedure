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
        public static bool IsEnableF(this LRectangle rect)
        {
            return rect.Center.IsEnableF() && rect.Width.IsEnableF() &&
                rect.Width > 0 && rect.Height.IsEnableF() && rect.Height > 0;
        }

        public static bool ToRectangleF(this LRectangle rect,out RectangleF rectF)
        {
            rectF = rect.IsEnableF() ? new RectangleF((float)(rect.Center.X - rect.Width / 2),
                (float)(rect.Center.Y - rect.Height / 2), 
                ((float)rect.Width), ((float)rect.Height))
                : new RectangleF(0, 0, 0, 0);
            return rectF.Width > 0;
        }
    }
}
