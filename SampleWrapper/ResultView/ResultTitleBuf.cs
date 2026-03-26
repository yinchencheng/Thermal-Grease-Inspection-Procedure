using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Keyence.LjDevMeasure;
using Keyence.LjDevCommon;
using System.Collections;
internal static class ResultTitleBuf
{
    //记录对应类型的成员显示名称
    private struct TitleBuf
    {
        public readonly Type ObjType;
        public readonly List<(string, string)> MemberTitles;
        public bool IsMatchType(Type otherType)
        {
            return otherType != null && ObjType != null && ObjType.IsAssignableFrom(otherType);
        }
        public bool IsMemberExist(string member)
        {
            return string.IsNullOrEmpty(member) ? false : MemberTitles.FindIndex(t => t.Item1 == member) > -1;
        }
        public bool GetMemberTitle(string member,out string title)
        {
            title = null;
            if (string.IsNullOrEmpty(member)) { return false; }
            int idx = MemberTitles.FindIndex(t => t.Item1 == member);
            title = idx > -1 ? MemberTitles[idx].Item2 : null;
            return idx > -1;
        }
        public TitleBuf(Type type,(string,string)[] memberTitles)
        {
            ObjType = type;
            MemberTitles = memberTitles.ToList();
        }
    }
    //成员名称缓存列表
    private static List<TitleBuf> TypeTitleBufs = new List<TitleBuf>()
    {
        new TitleBuf(typeof(ILToolInfo),new (string, string)[]
        {
            ("Id","工具编号"),
            ("Result","工具结果"),
            ("Name","工具名"),
            ("ReferenceLToolInfos","关联结果")
        }),
        new TitleBuf(typeof(LPlane),new (string,string)[]
        {
            ("A","平面参数A"),
            ("B","平面参数B"),
            ("C","平面参数C"),
        }),
        new TitleBuf(typeof(LReferableRegion),new (string, string)[]
        {
            ("Region","生成的区域"),
        }),
        new TitleBuf(typeof(LRectangle),new (string, string)[]
        {
            ("Center","中心"),
            ("Width","宽度"),
            ("Height","高度"),
        }),
        new TitleBuf(typeof(LRotatedRectangle),new (string, string)[]
        {
            ("Center","中心"),
            ("Width","宽度"),
            ("Height","高度"),
            ("Angle","旋转角度")
        }),
        new TitleBuf(typeof(LCircle),new (string, string)[]
        {
            ("Center","中心"),
            ("Radius","半径"),
        }),
        new TitleBuf(typeof(LOval),new (string, string)[]
        {
            ("Center","中心"),
            ("RadiusX","半径X"),
            ("RadiusY","半径Y"),
            ("Angle","旋转角度")
        }),
        new TitleBuf(typeof(LRing),new (string, string)[]
        {
            ("Center","中心"),
            ("Radius","中径"),
            ("Width","环厚"),
        }),
        new TitleBuf(typeof(LArc),new (string, string)[]
        {
            ("Center","中心"),
            ("Radius","中径"),
            ("Width","环厚"),
            ("StartAngle","起始角度"),
            ("EndAngle","结束角度"),
        }),
        new TitleBuf(typeof(LLine),new (string, string)[]
        {
            ("Start","起点"),
            ("End","终点"),
        }),
        new TitleBuf(typeof(LShapeRegion),new (string, string)[]
        {
            ("SourceImageXSize","源图像宽度"),
            ("SourceImageXSize","源图像高度"),
            ("SourceImageCoefficientX","源图像比例系数X"),
            ("SourceImageCoefficientY","源图像比例系数Y"),
        }),
        new TitleBuf(typeof(LPositionAngle),new (string, string)[]
        {
            ("CenterPosition","中心位置"),
            ("GravityPosition","重心位置"),
            ("Angle","旋转角度"),
        }),
        new TitleBuf(typeof(LDeltaPosition),new (string, string)[]
        {
            ("Center","旋转中心"),
            ("X","X偏移量"),
            ("Y","Y偏移量"),
            ("Theta","旋转角度"),
        }),
        new TitleBuf(typeof(LDetectLine2D),new (string, string)[]
        {
            ("Line","检出的直线"),
        }),
        new TitleBuf(typeof(LDetectPoint2D),new (string, string)[]
        {
            ("Point","检出的点"),
        }),
        new TitleBuf(typeof(LDetectCircle2D),new (string, string)[]
        {
            ("Point","检出的圆"),
        }),
        new TitleBuf(typeof(LMeasuredDistance2D),new (string, string)[]
        {
            ("Distance","测量出的距离"),
            ("StartPoint","测量时的起点"),
            ("EndPoint","测量时的终点"),
        }),
        new TitleBuf(typeof(LMeasuredAngle2D),new (string, string)[]
        {
            ("Angle","测量出的角度"),
            ("Center","测量时的中心点"),
            ("StartAngle","测量时的起始角"),
            ("EndAngle","测量时的结束角"),
        }),
        new TitleBuf(typeof(LProfile),new (string, string)[]
        {
            ("Count","截面轮廓点数"),
            ("Height","高度数据数组"),
            ("Luminance","亮度数据数据"),
            ("Pitch","数据点间隔"),
            ("Origin","截面原点"),
            ("Angle","截面延伸方向"),
            ("Plane","提取截面时的参考平面"),
        }),
        new TitleBuf(typeof(LProfileRange),new (string, string)[]
        {
            ("Start","起始位置"),
            ("End","起始位置")
        }),
        new TitleBuf(typeof(LProfileLine),new (string, string)[]
        {
            ("A","直线参数A"),
            ("B","直线参数B")
        }),
        new TitleBuf(typeof(LDetectProfileLine),new (string, string)[]
        {
            ("A","直线参数A"),
            ("B","直线参数B")
        }),
        new TitleBuf(typeof(LDetectProfileCircle),new (string, string)[]
        {
            ("Center","圆心"),
            ("Radius","半径")
        }),
        new TitleBuf(typeof(LHeight),new (string, string)[]
        {
            ("Height","相对高度"),
            ("AbsoluteZ","绝对高度")
        }),
        new TitleBuf(typeof(LHeightPosition),new (string, string)[]
        {
            ("Height","相对基准面的高度"),
            ("AbsolutePosition","绝对坐标"),
            ("RegionRelatedPosition","相对位置"),
        }),
        new TitleBuf(typeof(LEdgeImage),new (string, string)[]{
            ("XSize","图像宽度"),
            ("YSize","图像高度"),
            ("Source","像素数据")
        }),
        new TitleBuf(typeof(LPatternMatchResult),new (string, string)[]
        {
            ("SearchRegion","搜索范围"),
            ("SearchMaskRegions","搜索屏蔽区域"),
            ("DetectCount","检到的个数"),
            ("EachResults","搜索到的各结果"),
            ("Score","相似度"),
            ("AbsolutePosition","绝对位置"),
            ("RegionRelatedPosition","相对位置"),
            ("PatternEdgeFine","精细模板边缘"),
            ("PatternEdgeCoarse","粗略模板边缘"),
            ("DetectedEdgeFine","精细检测边缘"),
            ("DetectedEdgeCoarse","粗略检测边缘"),
        }),
        new TitleBuf(typeof(LEachPatternMatchResult),new (string,string)[]{ 
            ("Score","相似度"),
            ("AbsolutePosition","绝对位置"),
            ("RegionRelatedPosition","相对位置")
        }),
        new TitleBuf(typeof(LHeightResult),new (string, string)[]
        {
            ("BottomHeight","谷值高度[0]"),
            ("PeakHeight","峰值高度[0]"),
            ("AverageHeight","平均高度[0]"),
            ("Region","实际检测区域[0]"),
            ("ConvexVolume","凸体积[0]"),
            ("ConcaveVolume","凹体积[0]"),
            ("EachResults","各区域结果"),
            ("MinimumConcaveVolume","最小凹体积"),
            ("MaximumConcaveVolume","最大凹体积"),
            ("MinimumConvexVolume","最小凸体积"),
            ("MaximumConvexVolume","最大凸体积"),
            ("MinimumAverageHeight","最小平均高度"),
            ("MaximumAverageHeight","最大平均高度"),
            ("MinimumBottomHeight","最小谷值高度"),
            ("MaximumBottomHeight","最大谷值高度"),
            ("MinimumPeakHeight","最小峰值高度"),
            ("MaximumPeakHeight","最大峰值高度"),
        }),
        new TitleBuf(typeof(LEachHeightResult),new (string, string)[]
        {
            ("BottomHeight","谷值高度"),
            ("PeakHeight","峰值高度"),
            ("AverageHeight","平均高度"),
            ("ConvexVolume","凸体积"),
            ("ConcaveVolume","凹体积"),
        }),
        new TitleBuf(typeof(LPlaneResult),new (string, string)[]{
            ("Region","实际检测区域[0]"),
            ("Plane","检出的平面")
        }),
        new TitleBuf(typeof(LFlatnessResult),new (string, string)[]
        {
            ("Region","实际检测区域[0]"),
            ("Flatness","平面度结果")
        }),
        new TitleBuf(typeof(LProfileResult),new (string, string)[]{
            ("Region","实际检测区域"),
            ("Profiles","提取到的截面轮廓"),
        }),
        new TitleBuf(typeof(LAlignedMultiProfileResult),new(string,string)[]{
            ("Region","实际检测区域"),
            ("Profiles","提取到的截面轮廓"),
            ("EachRegion","各截面线的实际提取区域"),
        }),
        new TitleBuf(typeof(LMultiProfileResult),new(string,string)[]{
            ("Profiles","提取到的截面轮廓"),
        }),
        new TitleBuf(typeof(LProfileHeightResult), new (string, string)[]
        {
            ("AverageHeight","平均高度"),
            ("MaximumHeight","最大高度"),
            ("MinimumHeight","最小高度"),
            ("EachResults","各截面的检出高度"),
            ("Height","截面高度[0]"),
            ("DetectLine","检出的直线"),
            ("DetectCircle","检出的圆"),
            ("DetectPoint","检出圆的圆心"),
        }),
        new TitleBuf(typeof(LEachProfileHeightResult),new (string, string)[]
        {
            ("ProfileHeight","截面检出高度")
        }),
        new TitleBuf(typeof(LProfileHeight),new (string, string)[]
        {
            ("Height","高度值"),
            ("ReferenceLine","基准线"),
            ("Point","截面高度点"),
            ("AbsolutePosition","绝对位置"),
            ("DetectedShapes","检出的形状"),
            ("IsValidReferenceLine","基准线是否有效"),
            ("IsValidHeightPoint","高度点是否有效"),
        }),
        new TitleBuf(typeof(LProfilePositionResult),new (string, string)[]
        {
            ("AveragePosition","平均位置"),
            ("MaximumPosition","最大位置"),
            ("MinimumPosition","最小位置"),
            ("EachResults","各截面的检出位置"),
            ("Position","截面位置[0]"),
            ("DetectLine","检出的直线"),
            ("DetectCircle","检出的圆"),
            ("DetectPoint","检出圆的圆心"),
        }),
        new TitleBuf(typeof(LEachProfilePositionResult),new (string, string)[]
        {
            ("ProfilePosition","截面检出位置")
        }),
        new TitleBuf(typeof(LProfilePosition),new (string, string)[]
        {
            ("Position","位置值"),
            ("ReferenceLine","基准线"),
            ("Point","截面位置点"),
            ("AbsolutePosition","绝对位置"),
            ("DetectedShapes","检出的形状"),
            ("IsValidReferenceLine","基准线是否有效"),
            ("IsValidPositionPoint","位置点是否有效"),
        }),
        new TitleBuf(typeof(LProfileStepResult),new (string, string)[]
        {
            ("AverageStep","平均段差"),
            ("MaximumStep","最大段差"),
            ("MinimumStep","最小段差"),
            ("EachResults","各截面的检出段差"),
            ("Step","截面段差[0]"),
        }),
        new TitleBuf(typeof(LEachProfileStepResult),new (string, string)[]
        {
            ("ProfileStep","截面检出段差")
        }),
        new TitleBuf(typeof(LProfileStep),new (string, string)[]
        {
            ("Step","段差值"),
            ("ReferenceLine","基准线"),
            ("BasePoint","基准点"),
            ("MeasurePoint","测量点"),
            ("AbsoluteBasePosition","基准点绝对位置"),
            ("AbsoluteMeasurePosition","测量点绝对位置"),
            ("DetectedBaseShapes","基准对象的检出形状"),
            ("DetectedMeasureShapes","测量对象的检出形状"),
            ("IsValidReferenceLine","基准线是否有效"),
            ("IsValidBasePoint","基准点是否有效"),
            ("IsValidMeasurePoint","测量点是否有效"),
        }),
        new TitleBuf(typeof(LProfileWidthResult),new (string, string)[]
        {
            ("AverageWidth","平均宽度"),
            ("MaximumWidth","最大宽度"),
            ("MinimumWidth","最小宽度"),
            ("EachResults","各截面的检出宽度"),
            ("Width","截面宽度[0]"),
        }),
        new TitleBuf(typeof(LEachProfileWidthResult),new (string, string)[]
        {
            ("ProfileWidth","截面检出宽度")
        }),
        new TitleBuf(typeof(LProfileWidth),new (string, string)[]
        {
            ("Width","宽度值"),
            ("ReferenceLine","基准线"),
            ("Point1","测量点1"),
            ("Point2","测量点2"),
            ("AbsolutePosition1","测量点1绝对位置"),
            ("AbsolutePosition2","测量点2绝对位置"),
            ("DetectedShapes1","测量对象1的检出形状"),
            ("DetectedShapes2","测量对象2的检出形状"),
            ("IsValidReferenceLine","基准线是否有效"),
            ("IsValidPoint1","测量点1是否有效"),
            ("IsValidPoint2","测量点2是否有效"),
        }),
        new TitleBuf(typeof(LPointResult),new (string, string)[]
        {
            ("Region","检测范围"),
            ("DetectPoint","检出的点"),
        }),
        new TitleBuf(typeof(LLineResult),new (string, string)[]
        {
            ("Region","检测范围"),
            ("DetectLine","检出的直线"),
            ("EdgePoints","边缘点"),
            ("NoisePoints","干扰点")
        }),
        new TitleBuf(typeof(LCircleResult),new (string, string)[]
        {
            ("Region","检测范围"),
            ("DetectCircle","检出的圆"),
            ("DetectPoint","检出圆的圆心"),
            ("EdgePoints","边缘点"),
            ("NoisePoints","干扰点")
        }),
        new TitleBuf(typeof(LLineMedianResult),new (string, string)[]
        {
            ("DetectLine","中线"),
        }),
        new TitleBuf(typeof(LLineThroughPointsResult),new (string, string)[]
        {
            ("DetectLine","两点直线"),
        }),
        new TitleBuf(typeof(LPointMiddleResult),new (string, string)[]
        {
            ("DetectPoint","中点"),
        }),
        new TitleBuf(typeof(LPointIntersectionResult),new (string, string)[]
        {
            ("DetectPoint","交点"),
        }),
        new TitleBuf(typeof(LAngleLineLineResult),new (string, string)[]
        {
            ("Angle","检测角度"),
        }),
        new TitleBuf(typeof(LDistanceLineLineResult),new (string, string)[]
        {
            ("Distance","线线距离"),
            ("MinimumDistance","最小距离"),
            ("MaximumDistance","最大距离"),
        }),
        new TitleBuf(typeof(LDistanceLinePointResult),new (string, string)[]
        {
            ("Distance","点线距离"),
        }),
        new TitleBuf(typeof(LDistanceLineCircleResult),new (string, string)[]
        {
            ("Distance","线圆距离"),
        }),
        new TitleBuf(typeof(LDistancePointCircleResult),new (string, string)[]
        {
            ("Distance","点圆距离"),
            ("BaseHorizontalDistance","水平距离"),
            ("BaseVerticalDistance","垂直距离")
        }),
        new TitleBuf(typeof(LDistanceCircleCircleResult),new (string, string)[]
        {
            ("Distance","圆圆距离"),
            ("BaseHorizontalDistance","水平距离"),
            ("BaseVerticalDistance","垂直距离")
        }),
        new TitleBuf(typeof(LDistancePointPointResult),new (string, string)[]
        {
            ("Distance","点点距离"),
            ("BaseHorizontalDistance","水平距离"),
            ("BaseVerticalDistance","垂直距离")
        }),
        new TitleBuf(typeof(LDefectResult),new (string, string)[]
        {
            ("Region","实际检测区域"),
            ("EachResults","各瑕疵的检测结果"),
            ("DetectCount","检出的个数"),
            ("TotalArea","瑕疵总面积"),
            ("MaximumConvexAbsoluteHeight","凸瑕疵最大高度"),
            ("MaximumConcaveAbsoluteHeight","凹瑕疵最大深度")
        }),
        new TitleBuf(typeof(LEachDefectResult),new (string, string)[]
        {
            ("Position","重心绝对位置"),
            ("RegionRelatedPosition","相对位置"),
            ("MaximumHeight","高度最大位置"),
            ("MinimumHeight","高度最小位置"),
            ("AverageHeight","平均高度"),
            ("Area","瑕疵面积"),
            ("BoundingBox","外接矩形 绝对"),
            ("RegionRelatedBoundingBox","外接矩形 相对"),
            ("AxisRatio","针状度"),
            ("Roundness","圆形度")
        }),
        new TitleBuf(typeof(LDefectHeightPosition),new (string, string)[]
        {
            ("Height","瑕疵高度"),
            ("AbsolutePosition","绝对位置"),
            ("RegionRelatedPosition","相对位置")
        }),
        new TitleBuf(typeof(LFineDefectResult),new (string, string)[]
        {
            ("Region","实际检测区域[0]"),
            ("EachResults","各瑕疵的检测结果"),
            ("DetectCount","检出的个数"),
            ("TotalDefectArea","瑕疵总面积"),
            ("MaximumDefectLevel","最大瑕疵等级"),
        }),
        new TitleBuf(typeof(LEachFineDefectResult),new (string, string)[]
        {
            ("Position","重心绝对位置"),
            ("RegionRelatedPosition","相对位置"),
            ("DefectArea","瑕疵面积"),
            ("MaximumDefectLevel","瑕疵等级最大位置"),
            ("MinimumDefectLevel","瑕疵等级最小位置"),
            ("AverageDefectLevel","平均瑕疵等级"),
            ("BoundingBox","外接矩形 绝对"),
            ("RegionRelatedBoundingBox","外接矩形 相对"),
        }),
        new TitleBuf(typeof(LDefectLevelPosition),new (string, string)[]
        {
            ("DefectLevel","瑕疵等级"),
            ("AbsolutePosition","绝对位置"),
            ("RegionRelatedPosition","相对位置")
        }),
        new TitleBuf(typeof(LShapeRegionResult),new (string, string)[]
        {
            ("Region","实际检测区域"),
            ("ReferableRegion","检出的形状区域")
        }),
        new TitleBuf(typeof(LShapeRegionToolInfo),new (string, string)[]
        {
            ("EnableUpperThreshold","使用上限值"),
            ("LowerThreshold","下限值"),
            ("UpperThreshold","上限值")
        }),
        new TitleBuf(typeof(LBeadInspectionResult),new (string, string)[]
        {
            ("MaximumHeight","最大高度"),
            ("MinimumHeight","最小高度"),
            ("MaximumWidth","最大宽度"),
            ("MinimumWidth","最小宽度"),
            ("EachResults","各截面检测结果"),
            ("LongestAbnormalPartHeightUpper","最长高度过高异常"),
            ("LongestAbnormalPartHeightLower","最长高度过低异常"),
            ("LongestAbnormalPartWidthUpper","最长宽度过大异常"),
            ("LongestAbnormalPartWidthLower","最长宽度过小异常")
        }),
        new TitleBuf(typeof(LEachBeadInspectionResult),new (string, string)[]
        {
            ("HeightStatus","高度状态"),
            ("WidthStatus","宽度状态"),
            ("Height","高度"),
            ("Width","宽度")
        }),
        new TitleBuf(typeof(LBeadInspectionAbnormalPart),new (string, string)[]
        {
            ("Length","长度"),
            ("StartIndex","首个异常判定编号"),
            ("EndIndex","最后异常判定编号")
        }),
        new TitleBuf(typeof(LPinResult),new (string, string)[]
        {
            ("Region","实际检测区域[0]"),
            ("MaximumHeightPin","Pin最大高度"),
            ("MinimumHeightPin","Pin最小高度"),
            ("MaximumXyDeviationPin","Pin最大偏移"),
            ("MinimumXyDeviationPin","Pin最小偏移"),
            ("EachResults","各Pin检测结果")
        }),
        new TitleBuf(typeof(LPinPosition),new (string, string)[]
        {
            ("XyDeviation","偏移量"),
            ("Height","Pin高"),
            ("PinPosition","Pin绝对位置")
        }),
        new TitleBuf(typeof(LEachPinResult),new (string, string)[]
        {
            ("Pin","检出的Pin")
        }),
    };
    private static List<(string, string)> CommonTitleBufs = new List<(string, string)>()
    {
        ("Enable","是否有效"),
        ("ProcessingTime","处理时间"),
        ("ErrorCode","错误代码"),
        ("MaskRegions","屏蔽区域"),
        ("Regions","实际检测区域"),
        ("DeltaPosition","位置偏移信息"),
    };
    public static bool GetMemberTitle(this Type type,string memberName,out string title)
    {
        title = null;
        if (type == null || string.IsNullOrEmpty(memberName)) { return false; }
        int commonIdx = CommonTitleBufs.FindIndex(t => t.Item1 == memberName);
        if(commonIdx > -1) { title = CommonTitleBufs[commonIdx].Item2; return true; }
        int typeIdx = TypeTitleBufs.FindIndex(t => t.IsMatchType(type) && t.IsMemberExist(memberName));
        if(typeIdx > -1)
        {
            return TypeTitleBufs[typeIdx].GetMemberTitle(memberName, out title);
        }
        return false;
    }
}
