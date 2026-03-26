using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    internal static class LjdParameterTitles
    {
        private static List<(Type, List<(string, string)>)> paraTitles = new List<(Type, List<(string, string)>)>()
        {
            (typeof(LPatternMatchParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","搜索范围"),
                ("SearchMaskRegions","屏蔽范围"),
                ("PatternSetting","模板设定"),
                ("DetectCount","最大检出个数"),
                ("FitDeformation","变形匹配"),
                ("StartAngle","搜索起始角/°"),
                ("EndAngle","搜索结束角/°"),
                ("ScoreThreshold","相似度下限"),
                ("Timeout","超时时间/秒"),
                ("PatternRegion","模板范围"),
                ("PatternMaskRegions","模板屏蔽范围"),
                ("EnableMaskMap","是否使用屏蔽图像"),
            }),
            (typeof(LMultiProfileParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Regions","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("ExtractProfileSetting","截面提取参数"),
                ("ProfileFilterParams","截面滤波器")
            }),
            (typeof(LLineParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("DetectDirection","检测方向"),
                ("EdgeDirection","边缘方向"),
                ("RemoveNoise","移除异常点"),
            }),
            (typeof(LHeightParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Regions","检测范围"),
                ("MaskRegions","屏蔽范围"),
            }),
            (typeof(LLineMedianParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("DetectDirection","检测方向"),
                ("DetectOrientation","计算方向"),
            }),
            (typeof(LDistanceLinePointParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("MeasuredValue","计算方向")
            }),
            (typeof(LAngleLineLineParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("MeasurementPattern","测量目标")
            }),
            (typeof(LDistanceLineCircleParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("MeasuredValue","计算方向"),
                ("MeasurementPattern","测量目标")
            }),
            (typeof(LDistanceLineLineParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("MeasuredValue","计算方向")
            }),
            (typeof(LDistancePointCircleParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("MeasuredValue","计算方向"),
                ("MeasurementPattern","测量目标")
            }),
            (typeof(LDistanceCircleCircleParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("MeasuredValue","计算方向"),
                ("MeasurementPattern","测量目标")
            }),
            (typeof(LDistancePointPointParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("MeasuredValue","计算方向"),
            }),
            (typeof(LFlatnessParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Regions","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("AverageEachRegion","使用各范围均值"),
            }),
            (typeof(LFineDefectParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("DetectionDirection","检测方向"),
                ("SegmentSizeX","瑕疵大小-X"),
                ("SegmentSizeY","瑕疵大小-Y"),
                ("MinimumDefectLevel","瑕疵等级下限"),
                ("MinimumDefectArea","瑕疵量下限"),
                ("Sensitivity","检测灵敏度"),
                ("DetectCount","最大检出个数"),
                ("FillHoles","孔洞填充"),
            }),
            (typeof(LDefectParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("Target","边缘方向"),
                ("DetectThreshold","检测阈值"),
                ("DetectCount","最大检出个数"),
                ("Filters","瑕疵过滤器"),
            }),
            (typeof(LAlignedMultiProfileParamEx),new List<(string, string)>()
            {
                 ("Name","工具名"),
                ("Region","提取范围"),
                ("MaskRegions","屏蔽范围"),
                ("StartAngle","起始角/°"),
                ("EndAngle","结束角/°"),
                ("Pitch","截面间距"),
                ("ExtractProfileSetting","截面提取参数"),
                ("ProfileFilterParams","截面滤波器"),
            }),
            (typeof(LShapeRegionParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
            }),
            (typeof(LBeadInspectionParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Range","高度检测范围"),
                ("LeftEdgeParam","边缘检测条件-左"),
                ("RightEdgeParam","边缘检测条件-右"),
                ("HeightThreshold","高度判定阈值"),
                ("WidthThreshold","宽度判定阈值"),
                ("UseInterpolation","截面无效数据补间"),
                ("UseLuminanceWidth","使用亮度检测宽度"),
            }),
            (typeof(LCircleParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("DetectDirection","检测方向"),
                ("EdgeDirection","边缘方向"),
                ("RemoveNoise","移除异常点"),
            }),
            (typeof(LProfileParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("ExtractProfileSetting","截面提取参数"),
                ("ProfileFilterParams","截面滤波器")
            }),
            (typeof(LProfilePositionParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("TargetParam","位置测量对象"),
                ("UseReferenceLine","使用基准线"),
                ("ReferenceLineParam","基准线检测参数"),
                ("DetectEdgeType","拟合元素类型"),
                ("RemoveNoise","拟合时去除异常点")
            }),
            (typeof(LProfileHeightParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("TargetParam","高度测量对象"),
                ("UseReferenceLine","使用基准线"),
                ("ReferenceLineParam","基准线检测参数"),
                ("DetectEdgeType","拟合元素类型"),
                ("RemoveNoise","拟合时去除异常点")
            }),
            (typeof(LProfileWidthParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("TargetParam1","宽度对象1"),
                ("TargetParam2","宽度对象2"),
                ("UseReferenceLine","使用基准线"),
                ("ReferenceLineParam","基准线检测参数"),
            }),
            (typeof(LProfileStepParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("BaseTargetParam","段差基准对象"),
                ("MeasureTargetParam","段差测量对象"),
                ("UseReferenceLine","使用基准线"),
                ("ReferenceLineParam","基准线检测参数"),
            }),
            (typeof(LPointParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("EdgeDirection","边缘方向"),
            }),
            (typeof(LPlaneParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Regions","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("Method","计算方法"),
                ("OffsetZ","平面Z偏移/mm"),
                ("TargetData","数据计算方法")
            }),
            (typeof(LPinParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Regions","检测范围"),
                ("PinHeightLower","Pin高度下限/mm"),
                ("PinHeightUpper","Pin高度上限/mm"),
                ("MinimumPinSize","最小Pin针尺寸/像素")
            }),
            (typeof(LDPoint2D),new List<(string, string)>()
            {
                ("X","X/mm"),
                ("Y","X/mm"),
            }),
            (typeof(LReferableRegion),new List<(string, string)>()
            {
                ("Region","生成的范围"),
            }),
            (typeof(LRectangle),new List<(string, string)>()
            {
                ("Center","中心"),
                ("Width","宽度/mm"),
                ("Height","高度/mm"),
            }),
            (typeof(LRotatedRectangle),new List<(string, string)>()
            {
                ("Center","中心"),
                ("Width","宽度/mm"),
                ("Height","高度/mm"),
                ("Angle","旋转角度/°")
            }),
            (typeof(LCircle),new List<(string, string)>()
            {
                ("Center","中心"),
                ("Radius","半径/mm"),
            }),
            (typeof(LOval),new List<(string, string)>()
            {
                ("Center","中心"),
                ("RadiusX","半径X"),
                ("RadiusY","半径Y"),
                ("Angle","旋转角度")
            }),
            (typeof(LRing),new List<(string, string)>()
            {
                ("Center","中心"),
                ("Radius","中径/mm"),
                ("Width","环厚/mm"),
            }),
            (typeof(LArc),new List<(string, string)>()
            {
                ("Center","中心"),
                ("Radius","中径/mm"),
                ("Width","环厚/mm"),
                ("StartAngle","起始角度/°"),
                ("EndAngle","结束角度/°"),
            }),
            (typeof(LLine),new List<(string, string)>()
            {
                ("Start","起点"),
                ("End","终点"),
            }),
            (typeof(LShapeRegion),new List<(string, string)>()
            {
                ("SourceImageXSize","源图像宽度/Pix"),
                ("SourceImageXSize","源图像高度/Pix"),
                ("SourceImageCoefficientX","源图像比例系数X mm/pix"),
                ("SourceImageCoefficientY","源图像比例系数Y mm/pix"),
            }),
            (typeof(LPatternSetting),new List<(string, string)>()
            {
                ("PatternRegion","模板范围"),
                ("PatternMaskRegions","模板屏蔽范围"),
                ("MaskMapImage","模板边缘屏蔽图"),
                ("EnableMaskMap","是否使用屏蔽图像"),
            }),
            (typeof(LPatternMatchFitDeformation),new List<(string, string)>()
            {
                ("None","不使用"),
                ("Low","弱"),
                ("Medium","中"),
                ("High","强"),
            }),
            (typeof(LPlaneMethod),new List<(string, string)>()
            {
                ("LeastSquare","最小二乘法")
            }),
            (typeof(LPlaneTargetData),new List<(string, string)>()
            {
                ("SampledDataInAllRegions","全范围内采样"),
                ("AllDataInAllRegions","全范围内全部数据"),
                ("AverageInEachRegion","各范围的均值")
            }),
            (typeof(LExtractProfileSetting),new List<(string, string)>()
            {
                ("Width","提取处理宽度"),
                ("Method","提取处理方法"),
            }),
            (typeof(LExtractProfileMethod),new List<(string, string)>()
            {
                ("Average","平均"),
                ("Max","最大"),
                ("Min","最小"),
            }),
            (typeof(LProfileMedianFilterParam),new List<(string, string)>()
            {
                ("MedianSize","中位值-大小"),
            }),
            (typeof(LProfileSmoothingFilterParam),new List<(string, string)>()
            {
                ("SmoothingSize","平滑化-大小"),
                ("ShapeRetention","保持截面形状"),
            }),
            (typeof(LProfileRange),new List<(string, string)>()
            {
                ("Start","左端"),
                ("End","右端"),
            }),
            (typeof(LBeadInspectionEdgeParam),new List<(string, string)>()
            {
                ("Width","边缘检测范围"),
                ("DetectionLevel","边缘检测阈值"),
            }),
            (typeof(LBeadInspectionThreshold),new List<(string, string)>()
            {
                ("Upper","上限"),
                ("Lower","下限"),
            }),
            (typeof(LCircleDetectDirection),new List<(string, string)>()
            {
                ("ToOut","中心到外圆"),
                ("ToIn","外圆到中心"),
            }),
            (typeof(LEdgeDirection),new List<(string, string)>()
            {
                ("Both","双方向"),
                ("ToLow","高到低"),
                ("ToHigh","低到高"),
            }),
            (typeof(LDetectDirection),new List<(string, string)>()
            {
                ("Forward","正向"),
                ("Reverse","反向"),
            }),
            (typeof(LDefectTarget),new List<(string, string)>()
            {
                ("Concave","凹陷"),
                ("Convex","凸起"),
                ("Both","两者"),
            }),
            (typeof(LDefectFilter),new List<(string, string)>()
            {
                ("Feature","目标特征"),
                ("LowerLimit","下限"),
                ("UpperLimit","上限"),
            }),
            (typeof(LDefectFeature),new List<(string, string)>()
            {
                ("Area","面积"),
                ("LongSideLength","主轴长度"),
                ("Height","高度"),
                ("AveHeight","平均高度"),
                ("AxisRatio","针状度"),
                ("Circularity","圆度"),
            }),
            (typeof(LFineDefectDirection),new List<(string, string)>()
            {
                ("Horizontal","水平/X"),
                ("Vertical","垂直/Y"),
                ("Both","两者/XY"),
            }),
            (typeof(LMeasuredValue),new List<(string, string)>()
            {
                ("Direct","正向"),
                ("Inversion","反向"),
                ("Absolute","绝对值"),
            }),
            (typeof(LMeasurementPattern),new List<(string, string)>()
            {
                ("Center","中心距"),
                ("Max","最大"),
                ("Min","最小"),
            }),
            (typeof(LAngleMeasurementPattern),new List<(string, string)>()
            {
                ("Angle1","角度1"),
                ("Angle2","角度2"),
                ("SupplementaryAngle1","补角1"),
                ("SupplementaryAngle2","补角2")
            }),
            (typeof(LDetectOrientation),new List<(string, string)>()
            {
                ("Horizontal","水平"),
                ("Vertical","垂直"),
            }),
            (typeof(LProfileMeasurementTargetAverageParam),new List<(string, string)>()
            {
                ("Range","均值检测范围")
            }),
            (typeof(LProfileMeasurementTargetBottomParam),new List<(string, string)>()
            {
                ("Range","谷值检测范围")
            }),
            (typeof(LProfileMeasurementTargetPeakParam),new List<(string, string)>()
            {
                ("Range","峰值检测范围")
            }),
            (typeof(LProfileMeasurementTargetChangePointParam),new List<(string, string)>()
            {
                ("Range","拐点检测范围"),
                ("DetectionLevel","检测阈值/mm"),
                ("EdgeDirection","边缘方向"),
                ("DetectDirection","检测方向"),
                ("FilterSize","过滤器点数"),
                ("ReferenceType","基准类型"),
                ("ReferenceLineCircleParam","基准检测参数")
            }),
            (typeof(LProfileMeasurementTargetCrossPointParam),new List<(string, string)>()
            {
                ("ReferenceLineCircleParam1","交点直线1参数"),
                ("ReferenceLineCircleParam2","交点直线2参数")
            }),
            (typeof(LProfileMeasurementTargetEdgeParam),new List<(string, string)>()
            {
                ("Range","检测范围"),
                ("DetectionLevel","检测阈值"),
                ("EdgeDirection","边缘方向"),
                ("DetectDirection","检测方向")
            }),
            (typeof(LProfileEdgeDirection),new List<(string, string)>()
            {
                ("Up","上升"),
                ("Down","下降"),
                ("Both","双方向"),
                ("None","无")
            }),
            (typeof(LProfileDetectDirection),new List<(string, string)>()
            {
                ("Plus","正向→"),
                ("Minus","反向←"),
            }),
            (typeof(LProfileDetectLineCircleType),new List<(string, string)>()
            {
                ("Line","直线"),
                ("CircleUpper","圆-凸起"),
                ("CircleLower","圆-凹陷"),
            }),
            (typeof(LProfileDetectLineCircleParam),new List<(string, string)>()
            {
                ("Range","范围1"),
                ("Range2","范围2"),
                ("SpecifyMultipleRanges","使用复数范围"),
                ("ReduceNoizeInfluence","去除异常点")
            }),
            (typeof(LDetectEdgeType),new List<(string, string)>()
            {
                ("None","不拟合"),
                ("Line","直线"),
                ("Circle","圆"),
            }),
            (typeof(LjdMeasureEx),new List<(string, string)>()
            {
                ("ExternalString","外部字符串"),
                ("ExecuteResult","最后一次执行的结果"),
                ("ExecuteTimeCost","最后一次执行耗时/ms"),
                ("IsJudgeAllOK","综合判定"),
                ("CsvFile","CSV输出目标文件"),
                ("RawImageFolder","原始图像保存文件夹"),
                ("FilteredImageFolder","处理后图像保存文件夹"),
                ("ExecuteCount","累计执行次数"),
                ("MeasureInstance","LJD检测设定实例"),
                ("IsEnable","检测设定是否有效"),
                ("Server","TCP服务器"),
            }),
            (typeof(LjdExecuteResult),new List<(string, string)>()
            {
                ("ExecuteDateTime","执行日期和时间"),
                ("Results","工具详细结果"),
                ("DstHeightImage","处理后高度图像"),
                ("DstGrayImage","处理后亮度图像"),
                ("IsEnable","当前结果是否有效"),
                ("IsPreFilterEnable","使用图像预处理"),
                ("IsCombineEnable","使用图像图像合成"),
            }),
            (typeof(LjDevExt.TCP.TCPServer),new List<(string, string)>()
            {
                ("State","服务器状态"),
                ("Port","服务器端口"),
                ("Encoding","文本编码")
            }),
            (typeof(LjDevExt.TCP.ServerState),new List<(string, string)>()
            {
                ("NotInitialized","未初始化"),
                ("Initializing","初始化中"),
                ("NotStarted","未启动"),
                ("Starting","启动中"),
                ("Running","运行中"),
                ("Stopping","正停止运行"),
                ("NullServer","无效服务器"),
            }),
            //Ver1.2新增
            (typeof(LLine3DParamEx),new List<(string, string)>()
            {
                ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("TargetData","检测对象"),
                ("ChangePointParam","拐点检测参数"),
                ("RemoveNoise","排除干扰点")
            }),
            (typeof(LPoint3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("TargetData","检测对象"),
                ("ChangePointParam","拐点检测参数")
            }),
            (typeof(LPointHeight3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("Regions","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("TargetData","检测对象"),
            }),
            (typeof(LCircle3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("TargetData","检测对象"),
                ("ChangePointParam","拐点检测参数"),
                ("RemoveNoise","排除干扰点")
            }),
            (typeof(LLineMedian3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("DetectDirection","检测方向"),
            }),
            (typeof(LLineMedian3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("DetectDirection","检测方向"),
            }),
            (typeof(LLineParallel3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("DetectPattern","参照对象"),
                ("Offset","偏移"),
            }),
            (typeof(LPlaneParallel3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("DetectPattern","参照对象"),
                ("Offset","偏移"),
            }),
            (typeof(LDistancePlaneLine3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
            }),
            (typeof(LDistancePlanePlane3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
            }),
            (typeof(LDistancePlanePoint3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
            }),
            (typeof(LAngleLineLine3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasurementPattern","测量对象"),
            }),
            (typeof(LAnglePlaneLine3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasurementPattern","测量对象"),
            }),
            (typeof(LAnglePlanePlane3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasurementPattern","测量对象"),
            }),
            (typeof(LProfile3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("ExtractY","提取位置"),
            }),
            (typeof(LAlignedMultiProfile3DParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("ExtractStartY","提取起始位置"),
                ("Width","提取宽度"),
                ("Pitch","提取节距"),
            }),
            (typeof(LProfilePointParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("Target","检测对象"),
            }),
            (typeof(LProfileLineParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("OutputShapePoints","输出形状点云"),
            }),
            (typeof(LProfileCircleParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("Region","检测范围"),
                ("MaskRegions","屏蔽范围"),
                ("DetectShapeType","结果二次计算"),
                ("OutputShapePoints","输出形状点云"),
            }),
            (typeof(LProfileLineMedianParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("DetectDirection","计算方向"),
                ("DetectOrientation","计算基准"),
            }),
            (typeof(LProfileLineParallelParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("DetectPattern","参照对象"),
                ("Offset","偏移"),
            }),
            (typeof(LProfileDistanceLineLineParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
            }),
            (typeof(LProfileDistanceLinePointParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
            }),
            (typeof(LProfileDistanceLineCircleParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
                ("MeasurementPattern","测量对象"),
            }),
            (typeof(LProfileDistancePointPointParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
            }),
            (typeof(LProfileDistanceLineCircleParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
                ("MeasurementPattern","测量对象"),
            }),
            (typeof(LProfileDistanceCircleCircleParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasuredValue","﹢/﹣方向"),
                ("MeasurementPattern","测量对象"),
            }),
            (typeof(LProfileAngleLineLineParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("MeasurementPattern","测量对象"),
            }),
            (typeof(LProfileCrossSectionalAreaParamEx),new List<(string, string)>()
            {
                  ("Name","工具名"),
                ("CalculateVolumeMode","体积插值"),
            }),
        };
        public static bool GetParamterTitle(Type objType, string propertyName, out string title)
        {
            title = null;
            if (objType == null || string.IsNullOrEmpty(propertyName)) { return false; }
            int typeIdx = paraTitles.FindIndex(t => t.Item1 == objType);
            if (typeIdx < 0) { return false; }
            int nidx = paraTitles[typeIdx].Item2.FindIndex(t => t.Item1 == propertyName);
            title = nidx < 0 ? null : paraTitles[typeIdx].Item2[nidx].Item2;
            return !string.IsNullOrEmpty(title);
        }
        public static bool TryEnumTextToDispText(string enumText,Type enumType,out string dispText)
        {
            dispText = null;
            if (string.IsNullOrEmpty(enumText)) { return false; }
            if (!enumType.IsEnum) { return false; }
            if(!GetParamterTitle(enumType, enumText, out string title)) { return false; }
            dispText = title;
            return true;
        }
        public static bool TryDispTextToEnumText(string dispText,Type enumType, out string enumText)
        {
            enumText = null;
            if (enumType == null || !enumType.IsEnum || string.IsNullOrEmpty(dispText)) { return false; }
            int typeIdx = paraTitles.FindIndex(t => t.Item1 == enumType);
            if(typeIdx < 0) { return false; }
            int itemIdx = paraTitles[typeIdx].Item2.FindIndex(t => t.Item2 == dispText);
            if(itemIdx < 0) { return false; }
            enumText = paraTitles[typeIdx].Item2[itemIdx].Item1;
            return !string.IsNullOrEmpty(enumText);
        }
    }
}
