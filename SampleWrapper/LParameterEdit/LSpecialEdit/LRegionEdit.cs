using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using AntdUI;
using Keyence.LjDevCommon;
using LjDevExt;
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    internal class LRegionArrayEdit : LBaseValueEdit,ILBaseValueEdit<ILRegion[]>
    {
        private ILRegion[] regions = null;
        private ILRegion[] ValueAmend(ILRegion[] value)
        {
            return value == null ? new ILRegion[0] : value;
        }
        public ILRegion[] Value 
        {
            get => ValueAmend(regions);
            set
            {
                regions = ValueAmend(value);
                OnValueChanged(Value, ValueText);
            } 
        }
        public string ValueText
        {
            get => Value.ToLRegionArrayText();
            set
            {
                if(value.TryParseObject(typeof(ILRegion[]),out object obj))
                {
                    regions = ValueAmend((ILRegion[])obj);
                    OnValueChanged(Value, ValueText);
                }
            }
        }
        public Func<ILRegion[], ILRegion[]> ValueAmendFunc => ValueAmend;
        public LRegionTypeEx[] SupportTypes
        {
            get
            {
                return ParentObj != null && typeof(LBaseParamEx).IsAssignableFrom(ParentObj.GetType()) &&
                    ((LBaseParamEx)ParentObj).GetSupportRegionType(MemberName, out LRegionTypeEx[] types) ?
                    types : new LRegionTypeEx[0];
            }
        }
        public LRegionArrayEdit(object parentObj,string memberName) 
            :base(parentObj,memberName,null)
        {
            ModifyControl = null;
            UpdateImmediately = true;
            regions = TryGetValue(out object value) && value.GetType() == typeof(ILRegion[]) ? (ILRegion[])value : regions;
        }
    }
    internal class LRegionEdit : LBaseValueEdit, ILBaseValueEdit<ILRegion>
    {
        private ILRegion region = null;
        private ILRegion ValueAmend(ILRegion value)
        {
            return value;
        }
        public ILRegion Value
        {
            get => ValueAmend(region);
            set
            {
                region = ValueAmend(value);
                OnValueChanged(Value, ValueText);
            }
        }
        public string ValueText
        {
            get => Value.ToLRegionText();
            set
            {
                if (value.TryParseObject(typeof(ILRegion), out object obj))
                {
                    region = ValueAmend((ILRegion)obj);
                    OnValueChanged(Value, ValueText);
                }
            }
        }
        public Func<ILRegion, ILRegion> ValueAmendFunc => ValueAmend;
        private static bool IsNormalF(float value)
        {
            return float.IsNaN(value) || float.IsInfinity(value) ? false : true;
        }
        public static ILRegion CreateRegion(RectangleF Bound,LRegionTypeEx targetType)
        {
            if(targetType == LRegionTypeEx.None) { return null; }
            Bound.X = IsNormalF(Bound.X) ? Bound.X : 0;
            Bound.Y = IsNormalF(Bound.Y) ? Bound.Y : 0;
            Bound.Width = IsNormalF(Bound.Width)  && Bound.Width > 0 ? Bound.Width : 1;
            Bound.Height = IsNormalF(Bound.Width) && Bound.Height > 0 ? Bound.Height : 1;
            LDPoint2D center = new LDPoint2D(Bound.X + Bound.Width / 2, Bound.Y + Bound.Height / 2);
            float minRectSize = Math.Min(Bound.Width, Bound.Height);
            switch (targetType)
            {
                case LRegionTypeEx.Line:
                    return new LLine(center.X - Bound.Width / 4, center.Y, center.X + Bound.Width / 4, center.Y);
                case LRegionTypeEx.Circle:
                    return new LCircle(center, minRectSize / 4);
                case LRegionTypeEx.Arc:
                    return new LArc(center, minRectSize / 4, minRectSize / 8,45,135);
                case LRegionTypeEx.Ring:
                    return new LRing(center, minRectSize / 4, minRectSize / 8);
                case LRegionTypeEx.RotateRect:
                    return new LRotatedRectangle(center, Bound.Width / 2, Bound.Height / 2, 0);
                case LRegionTypeEx.Rectangle:
                    return new LRectangle(center, Bound.Width / 2, Bound.Height / 2);
                case LRegionTypeEx.Oval:
                    return new LOval(center, Bound.Width / 4, Bound.Height / 4, 0);
            }
            return null;

        }
        public static bool IsRegionEnable(ILRegion region)
        {
            return GetRegionBound(region, out LRegionTypeEx type, out PointF center, out SizeF size) &&
                type != LRegionTypeEx.None && !float.IsNaN(center.X) && !float.IsNaN(center.Y) &&
                size.Width > 0 && size.Height > 0;
        }
        private static bool GetRegionBound(ILRegion region,out LRegionTypeEx srcType, out PointF center,out SizeF size)
        {
            srcType = GetRegionType(region);
            size = new SizeF(0, 0);
            center = new PointF(0, 0);
            switch(srcType)
            {
                case LRegionTypeEx.Arc:
                    LArc arc = (LArc)region;
                    center = new PointF(((float)arc.Center.X), ((float)arc.Center.Y));
                    float outRad = (float)(arc.Radius + arc.Width / 2);
                    size = new SizeF(outRad * 2, outRad * 2);
                    break;
                case LRegionTypeEx.Circle:
                    LCircle circle = (LCircle)region;
                    center = new PointF(((float)circle.Center.X), ((float)circle.Center.Y));
                    size = new SizeF((float)circle.Radius * 2, (float)circle.Radius * 2);
                    break;
                case LRegionTypeEx.Ring:
                    LRing ring = (LRing)region;
                    center = new PointF(((float)ring.Center.X), ((float)ring.Center.Y));
                    float outRRad = (float)(ring.Radius + ring.Width / 2);
                    size = new SizeF(outRRad * 2, outRRad * 2);
                    break;
                case LRegionTypeEx.Rectangle:
                    LRectangle rect = (LRectangle)region;
                    center = new PointF(((float)rect.Center.X), ((float)rect.Center.Y));
                    size = new SizeF((float)rect.Width, (float)rect.Height);
                    break;
                case LRegionTypeEx.RotateRect:
                    LRotatedRectangle rtrect = (LRotatedRectangle)region;
                    center = new PointF(((float)rtrect.Center.X), ((float)rtrect.Center.Y));
                    size = new SizeF((float)rtrect.Width , (float)rtrect.Height);
                    break;
                case LRegionTypeEx.Line:
                    LLine line = (LLine)region;
                    center = new PointF((float)(line.Start.X + line.End.X)/2, (float)(line.Start.Y + line.End.Y) / 2);
                    float lwidth = (float)Math.Abs(line.Start.X - line.End.X);
                    float lheight = (float)Math.Abs(line.Start.Y - line.End.Y);
                    size = new SizeF(Math.Max(0.1f, lwidth), Math.Max(0.1f, lheight));
                    break;
                case LRegionTypeEx.Oval:
                    LOval oval = (LOval)region;
                    center = new PointF(((float)oval.Center.X), ((float)oval.Center.Y));
                    size = new SizeF((float)oval.RadiusX * 2, (float)oval.RadiusX * 2);
                    break;
            }
            return !size.IsEmpty;
        }
        public static bool ConvertRegionType(ILRegion region,LRegionTypeEx targetType,out ILRegion dstRegion)
        {
            dstRegion = null;
            if (!GetRegionBound(region,out LRegionTypeEx srcType,out PointF center,out SizeF size)) { return false; }
            if(srcType == targetType) { dstRegion = region;return dstRegion != null; }
            float maxSize = Math.Max(size.Width, size.Height);
            switch(targetType)
            {
                case LRegionTypeEx.Arc:
                    dstRegion = new LArc(center.X, center.Y, maxSize / 3, maxSize / 3, 45, 135);
                    break;
                case LRegionTypeEx.Circle:
                    dstRegion = new LCircle(center.X, center.Y, maxSize / 2);
                    break;
                case LRegionTypeEx.Line:
                    dstRegion = new LLine(center.X - maxSize / 2, center.Y, center.X + maxSize / 2, center.Y);
                    break;
                case LRegionTypeEx.Oval:
                    dstRegion = new LOval(center.X, center.Y, size.Width / 2, size.Height / 2, 0);
                    break;
                case LRegionTypeEx.Ring:
                    dstRegion = new LRing(center.X, center.Y, maxSize / 3, maxSize / 3);
                    break;
                case LRegionTypeEx.Rectangle:
                    dstRegion = new LRectangle(center.X, center.Y, size.Width,size.Height);
                    break;
                case LRegionTypeEx.RotateRect:
                    dstRegion = new LRotatedRectangle(center.X, center.Y, size.Width, size.Height,0);
                    break;
            }
            return dstRegion != null;
        }
        public static LRegionTypeEx GetRegionType(ILRegion region)
        {
            if(region == null) { return LRegionTypeEx.None; }
            Type type = region.GetType();
            if(type == typeof(LRotatedRectangle)) { return LRegionTypeEx.RotateRect; } 
            if(type == typeof(LRectangle)) { return LRegionTypeEx.Rectangle; }
            if(type == typeof(LRing)) { return LRegionTypeEx.Ring; }
            if (type == typeof(LCircle)) { return LRegionTypeEx.Circle; }
            if (type == typeof(LArc)) { return LRegionTypeEx.Arc; }
            if (type == typeof(LLine)) { return LRegionTypeEx.Line; }
            if (type == typeof(LOval)) { return LRegionTypeEx.Oval; }
            return LRegionTypeEx.None;
        }
        public LRegionTypeEx[] SupportTypes
        {
            get
            {
                return ParentObj != null && typeof(LBaseParamEx).IsAssignableFrom(ParentObj.GetType()) &&
                    ((LBaseParamEx)ParentObj).GetSupportRegionType(MemberName, out LRegionTypeEx[] types) ?
                    types : new LRegionTypeEx[0];
            }
        }
        public LRegionEdit(object parentObj, string memberName)
            : base(parentObj, memberName, null)
        {
            ModifyControl = null;
            UpdateImmediately = true;
            region = TryGetValue(out object value) && typeof(ILRegion).IsAssignableFrom(value.GetType()) ? (ILRegion)value : region;
        }
    }
}
