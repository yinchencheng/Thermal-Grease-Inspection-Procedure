using System.Collections.Generic;
using System.IO;
using System.Linq;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;

// LJ Developer 1.4.0.25983
// LjDevCommon 1.4.0.25983
// LjDevMeasure 1.4.0.25983

// 曼赫-导热膏检测一次拍照
namespace 曼赫导热膏厚度检测
{
    namespace __曼赫导热膏厚度检测{
 public class __曼赫导热膏厚度检测
    {
        #region 参数初始化

        private void Initialize(string contentsFolderPath)
        {
            // [000]产品定位
            var patternMatch000Param = new LPatternMatchParam();
            patternMatch000Param.Name = "[000]产品定位";
            patternMatch000Param.SearchRegion = new LRotatedRectangle(39.553, 61.571, 80.01, 114.209, 0);
            patternMatch000Param.PatternSetting.PatternRegion = new LRotatedRectangle(39.745, 58.827, 54.361, 72.737, 0);
            patternMatch000Param.StartAngle = -30;
            patternMatch000Param.EndAngle = 30;
            patternMatch000Param.ScoreThreshold = 60;
            patternMatch000Param.Timeout = 5;
            patternMatch000Param.DetectCount = 1;
            patternMatch000Param.FitDeformation = LPatternMatchFitDeformation.None;
            patternMatch000Param.PatternSetting.EnableMaskMap = false;
            patternMatch000Param.PatternSetting.ExtractionSetting  = LPatternMatchEdgeExtractionSetting.Auto;
            _patternMatch000.Param = patternMatch000Param;
            
            // [001]基准平面
            var plane001Param = new LPlaneParam();
            plane001Param.Name = "[001]基准平面";
            plane001Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(13.585, 25.011, 0.16, 0.16, 0),
                new LRotatedRectangle(13.457, 42.366, 0.16, 0.16, 0),
                new LRotatedRectangle(14.096, 59.338, 0.16, 0.16, 0),
                new LRotatedRectangle(13.202, 75.799, 0.16, 0.16, 0),
                new LRotatedRectangle(13.33, 95.579, 0.16, 0.16, 0),
                new LRotatedRectangle(30.174, 95.834, 0.16, 0.16, 0),
                new LRotatedRectangle(45.998, 96.344, 0.16, 0.16, 0),
                new LRotatedRectangle(64.118, 95.961, 0.16, 0.16, 0),
                new LRotatedRectangle(66.925, 82.18, 0.16, 0.16, 0),
                new LRotatedRectangle(65.522, 69.036, 0.16, 0.16, 0),
                new LRotatedRectangle(65.139, 55.637, 0.16, 0.16, 0),
                new LRotatedRectangle(66.16, 45.301, 0.16, 0.16, 0),
                new LRotatedRectangle(67.181, 35.73, 0.16, 0.16, 0),
                new LRotatedRectangle(66.67, 24.246, 0.16, 0.16, 0),
                new LRotatedRectangle(55.823, 22.587, 0.16, 0.16, 0),
                new LRotatedRectangle(41.148, 22.842, 0.16, 0.16, 0),
                new LRotatedRectangle(29.919, 22.97, 0.16, 0.16, 0),
            };
            plane001Param.OffsetZ = 0;
            plane001Param.TargetData = LPlaneTargetData.AverageInEachRegion;
            _plane001.Param = plane001Param;
            
            // [002]直线(3D)
            var line3D002Param = new LLine3DParam();
            line3D002Param.Name = "[002]直线(3D)";
            line3D002Param.Region = new LRotatedRectangle(new LDPoint2D(10.778, 27.946), new LDPoint2D(10.522, 90.347), 2);
            line3D002Param.TargetData = LPoint3DTargetData.Bottom;
            line3D002Param.RemoveNoise = true;
            var line3D002ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D002ParamChangePointParam.DetectionLevel = 0;
            line3D002ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Both;
            line3D002ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D002ParamChangePointParam.FilterSize = 1;
            line3D002ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D002ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 0.5,
                End = 0.6,
            };
            line3D002ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D002ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D002Param.ChangePointParam = line3D002ParamChangePointParam;
            _line3D002.Param = line3D002Param;
            
            // [003]直线(3D)
            var line3D003Param = new LLine3DParam();
            line3D003Param.Name = "[003]直线(3D)";
            line3D003Param.Region = new LRotatedRectangle(new LDPoint2D(18.562, 19.652), new LDPoint2D(59.141, 20.417), 2);
            line3D003Param.TargetData = LPoint3DTargetData.Bottom;
            line3D003Param.RemoveNoise = true;
            var line3D003ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D003ParamChangePointParam.DetectionLevel = 0;
            line3D003ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Both;
            line3D003ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D003ParamChangePointParam.FilterSize = 1;
            line3D003ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D003ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 0.5,
                End = 0.6,
            };
            line3D003ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D003ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D003Param.ChangePointParam = line3D003ParamChangePointParam;
            _line3D003.Param = line3D003Param;
            
            // [004]直线(3D)
            var line3D004Param = new LLine3DParam();
            line3D004Param.Name = "[004]直线(3D)";
            line3D004Param.Region = new LRotatedRectangle(new LDPoint2D(69.35, 30.116), new LDPoint2D(68.712, 90.985), 2);
            line3D004Param.TargetData = LPoint3DTargetData.Bottom;
            line3D004Param.RemoveNoise = true;
            var line3D004ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D004ParamChangePointParam.DetectionLevel = 0;
            line3D004ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Both;
            line3D004ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D004ParamChangePointParam.FilterSize = 1;
            line3D004ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D004ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 0.5,
                End = 0.6,
            };
            line3D004ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D004ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D004Param.ChangePointParam = line3D004ParamChangePointParam;
            _line3D004.Param = line3D004Param;
            
            // [005]直线(3D)
            var line3D005Param = new LLine3DParam();
            line3D005Param.Name = "[005]直线(3D)";
            line3D005Param.Region = new LRotatedRectangle(new LDPoint2D(18.051, 98.641), new LDPoint2D(62.97, 99.279), 2);
            line3D005Param.TargetData = LPoint3DTargetData.Bottom;
            line3D005Param.RemoveNoise = true;
            var line3D005ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D005ParamChangePointParam.DetectionLevel = 0;
            line3D005ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Both;
            line3D005ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D005ParamChangePointParam.FilterSize = 1;
            line3D005ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D005ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 0.5,
                End = 0.6,
            };
            line3D005ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D005ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D005Param.ChangePointParam = line3D005ParamChangePointParam;
            _line3D005.Param = line3D005Param;
            
            // [006]直线(3D)
            var line3D006Param = new LLine3DParam();
            line3D006Param.Name = "[006]直线(3D)";
            line3D006Param.Region = new LRotatedRectangle(new LDPoint2D(15.636, 28.882), new LDPoint2D(15.174, 89.757), 2);
            line3D006Param.TargetData = LPoint3DTargetData.ChangePoint;
            line3D006Param.RemoveNoise = true;
            var line3D006ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D006ParamChangePointParam.DetectionLevel = 0;
            line3D006ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Up;
            line3D006ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D006ParamChangePointParam.FilterSize = 1;
            line3D006ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D006ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 1.13,
                End = 1.321,
            };
            line3D006ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D006ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D006Param.ChangePointParam = line3D006ParamChangePointParam;
            _line3D006.Param = line3D006Param;
            
            // [007]直线(3D)
            var line3D007Param = new LLine3DParam();
            line3D007Param.Name = "[007]直线(3D)";
            line3D007Param.Region = new LRotatedRectangle(new LDPoint2D(58.772, 25.418), new LDPoint2D(18.775, 25.072), 2);
            line3D007Param.TargetData = LPoint3DTargetData.ChangePoint;
            line3D007Param.RemoveNoise = true;
            var line3D007ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D007ParamChangePointParam.DetectionLevel = 0;
            line3D007ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Up;
            line3D007ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D007ParamChangePointParam.FilterSize = 1;
            line3D007ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D007ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 0.753,
                End = 1.246,
            };
            line3D007ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D007ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D007Param.ChangePointParam = line3D007ParamChangePointParam;
            _line3D007.Param = line3D007Param;
            
            // [008]直线(3D)
            var line3D008Param = new LLine3DParam();
            line3D008Param.Name = "[008]直线(3D)";
            line3D008Param.Region = new LRotatedRectangle(new LDPoint2D(64.281, 88.594), new LDPoint2D(64.655, 29.813), 2);
            line3D008Param.TargetData = LPoint3DTargetData.ChangePoint;
            line3D008Param.RemoveNoise = true;
            var line3D008ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D008ParamChangePointParam.DetectionLevel = 0;
            line3D008ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Up;
            line3D008ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D008ParamChangePointParam.FilterSize = 1;
            line3D008ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D008ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 0.5,
                End = 0.755,
            };
            line3D008ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D008ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D008Param.ChangePointParam = line3D008ParamChangePointParam;
            _line3D008.Param = line3D008Param;
            
            // [009]直线(3D)
            var line3D009Param = new LLine3DParam();
            line3D009Param.Name = "[009]直线(3D)";
            line3D009Param.Region = new LRotatedRectangle(new LDPoint2D(23.539, 93.282), new LDPoint2D(59.014, 93.537), 2);
            line3D009Param.TargetData = LPoint3DTargetData.ChangePoint;
            line3D009Param.RemoveNoise = true;
            var line3D009ParamChangePointParam = new LProfileMeasurementTargetChangePointParam();
            line3D009ParamChangePointParam.DetectionLevel = 0;
            line3D009ParamChangePointParam.EdgeDirection = LProfileEdgeDirection.Up;
            line3D009ParamChangePointParam.DetectDirection = LProfileDetectDirection.Plus;
            line3D009ParamChangePointParam.FilterSize = 1;
            line3D009ParamChangePointParam.ReferenceType = LProfileDetectLineCircleType.Line;
            line3D009ParamChangePointParam.ReferenceLineCircleParam.Range = new LProfileRange
            {
                Start = 0.672,
                End = 1.013,
            };
            line3D009ParamChangePointParam.ReferenceLineCircleParam.Range2 = new LProfileRange
            {
                Start = 0.9,
                End = 1,
            };
            line3D009ParamChangePointParam.ReferenceLineCircleParam.SpecifyMultipleRanges = false;
            line3D009Param.ChangePointParam = line3D009ParamChangePointParam;
            _line3D009.Param = line3D009Param;
            
            // [010]P1交点(3D)
            var intersectionPoint3D010Param = new LPointIntersection3DParam();
            intersectionPoint3D010Param.Name = "[010]P1交点(3D)";
            _intersectionPoint3D010.Param = intersectionPoint3D010Param;
            
            // [011]P2交点(3D)
            var intersectionPoint3D011Param = new LPointIntersection3DParam();
            intersectionPoint3D011Param.Name = "[011]P2交点(3D)";
            _intersectionPoint3D011.Param = intersectionPoint3D011Param;
            
            // [012]P3交点(3D)
            var intersectionPoint3D012Param = new LPointIntersection3DParam();
            intersectionPoint3D012Param.Name = "[012]P3交点(3D)";
            _intersectionPoint3D012.Param = intersectionPoint3D012Param;
            
            // [013]P4交点(3D)
            var intersectionPoint3D013Param = new LPointIntersection3DParam();
            intersectionPoint3D013Param.Name = "[013]P4交点(3D)";
            _intersectionPoint3D013.Param = intersectionPoint3D013Param;
            
            // [014]X1(3D)
            var lineToPointDistance3D014Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D014Param.Name = "[014]X1(3D)";
            _lineToPointDistance3D014.Param = lineToPointDistance3D014Param;
            
            // [015]Y1(3D)
            var lineToPointDistance3D015Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D015Param.Name = "[015]Y1(3D)";
            _lineToPointDistance3D015.Param = lineToPointDistance3D015Param;
            
            // [016]X2(3D)
            var lineToPointDistance3D016Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D016Param.Name = "[016]X2(3D)";
            _lineToPointDistance3D016.Param = lineToPointDistance3D016Param;
            
            // [017]Y2(3D)
            var lineToPointDistance3D017Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D017Param.Name = "[017]Y2(3D)";
            _lineToPointDistance3D017.Param = lineToPointDistance3D017Param;
            
            // [018]X3(3D)
            var lineToPointDistance3D018Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D018Param.Name = "[018]X3(3D)";
            _lineToPointDistance3D018.Param = lineToPointDistance3D018Param;
            
            // [019]Y3(3D)
            var lineToPointDistance3D019Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D019Param.Name = "[019]Y3(3D)";
            _lineToPointDistance3D019.Param = lineToPointDistance3D019Param;
            
            // [020]X4(3D)
            var lineToPointDistance3D020Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D020Param.Name = "[020]X4(3D)";
            _lineToPointDistance3D020.Param = lineToPointDistance3D020Param;
            
            // [021]Y1(3D)
            var lineToPointDistance3D021Param = new LDistanceLinePoint3DParam();
            lineToPointDistance3D021Param.Name = "[021]Y1(3D)";
            _lineToPointDistance3D021.Param = lineToPointDistance3D021Param;
            
            // [022]高度
            var height022Param = new LHeightParam();
            height022Param.Name = "[022]高度";
            height022Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(24.879, 33.716, 15.101, 13.354, 0.839),
                new LRotatedRectangle(40.066, 33.938, 15.101, 13.354, 0.839),
                new LRotatedRectangle(55.253, 34.16, 15.101, 13.354, 0.839),
            };
            _height022.Param = height022Param;
            
            // [023]高度
            var height023Param = new LHeightParam();
            height023Param.Name = "[023]高度";
            height023Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(27.75, 59.082, 10.975, 28.08, 0.581),
                new LRotatedRectangle(40.319, 59.209, 10.975, 28.08, 0.581),
                new LRotatedRectangle(52.888, 59.337, 10.975, 28.08, 0.581),
            };
            _height023.Param = height023Param;
            
            // [024]高度
            var height024Param = new LHeightParam();
            height024Param.Name = "[024]高度";
            height024Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(25.007, 84.377, 15.101, 13.354, 0.839),
                new LRotatedRectangle(40.194, 84.599, 15.101, 13.354, 0.839),
                new LRotatedRectangle(55.381, 84.821, 15.101, 13.354, 0.839),
            };
            _height024.Param = height024Param;
            
            // [026]平面
            var plane026Param = new LPlaneParam();
            plane026Param.Name = "[026]平面";
            plane026Param.Region = new LRotatedRectangle(40.447, 59.466, 35.348, 63.804, 0);
            plane026Param.OffsetZ = 0;
            plane026Param.TargetData = LPlaneTargetData.SampledDataInAllRegions;
            _plane026.Param = plane026Param;
            
            // [025]平面度
            var flatness025Param = new LFlatnessParam();
            flatness025Param.Name = "[025]平面度";
            flatness025Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(24.559, 29.605, 15.344, 4.888, 0.512),
                new LRotatedRectangle(40.099, 29.744, 15.344, 4.888, 0.512),
                new LRotatedRectangle(55.639, 29.883, 15.344, 4.888, 0.512),
                new LRotatedRectangle(24.518, 34.197, 15.344, 4.888, 0.512),
                new LRotatedRectangle(40.058, 34.336, 15.344, 4.888, 0.512),
                new LRotatedRectangle(55.598, 34.475, 15.344, 4.888, 0.512),
                new LRotatedRectangle(24.477, 38.789, 15.344, 4.888, 0.512),
                new LRotatedRectangle(40.017, 38.928, 15.344, 4.888, 0.512),
                new LRotatedRectangle(55.557, 39.067, 15.344, 4.888, 0.512),
            };
            flatness025Param.AverageEachRegion = true;
            _flatness025.Param = flatness025Param;
            
            // [027]平面度
            var flatness027Param = new LFlatnessParam();
            flatness027Param.Name = "[027]平面度";
            flatness027Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(28.252, 48.601, 12.079, 10.195, 0.512),
                new LRotatedRectangle(40.127, 48.707, 12.079, 10.195, 0.512),
                new LRotatedRectangle(52.001, 48.814, 12.079, 10.195, 0.512),
                new LRotatedRectangle(28.158, 59.065, 12.079, 10.195, 0.512),
                new LRotatedRectangle(40.033, 59.171, 12.079, 10.195, 0.512),
                new LRotatedRectangle(51.908, 59.277, 12.079, 10.195, 0.512),
                new LRotatedRectangle(28.065, 69.528, 12.079, 10.195, 0.512),
                new LRotatedRectangle(39.939, 69.635, 12.079, 10.195, 0.512),
                new LRotatedRectangle(51.814, 69.741, 12.079, 10.195, 0.512),
            };
            flatness027Param.AverageEachRegion = true;
            _flatness027.Param = flatness027Param;
            
            // [028]平面度
            var flatness028Param = new LFlatnessParam();
            flatness028Param.Name = "[028]平面度";
            flatness028Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(24.304, 80.393, 15.344, 4.888, 0.512),
                new LRotatedRectangle(39.844, 80.532, 15.344, 4.888, 0.512),
                new LRotatedRectangle(55.384, 80.671, 15.344, 4.888, 0.512),
                new LRotatedRectangle(24.263, 84.985, 15.344, 4.888, 0.512),
                new LRotatedRectangle(39.803, 85.124, 15.344, 4.888, 0.512),
                new LRotatedRectangle(55.343, 85.263, 15.344, 4.888, 0.512),
                new LRotatedRectangle(24.222, 89.577, 15.344, 4.888, 0.512),
                new LRotatedRectangle(39.762, 89.716, 15.344, 4.888, 0.512),
                new LRotatedRectangle(55.302, 89.855, 15.344, 4.888, 0.512),
            };
            flatness028Param.AverageEachRegion = true;
            _flatness028.Param = flatness028Param;
            
            // [029]平面度
            var flatness029Param = new LFlatnessParam();
            flatness029Param.Name = "[029]平面度";
            flatness029Param.Regions = new ILRegion[]
            {
                new LRotatedRectangle(27.816, 37.552, 10.849, 20.91, 0.512),
                new LRotatedRectangle(40.321, 37.663, 10.849, 20.91, 0.512),
                new LRotatedRectangle(52.825, 37.775, 10.849, 20.91, 0.512),
                new LRotatedRectangle(27.625, 58.918, 10.849, 20.91, 0.512),
                new LRotatedRectangle(40.13, 59.03, 10.849, 20.91, 0.512),
                new LRotatedRectangle(52.635, 59.142, 10.849, 20.91, 0.512),
                new LRotatedRectangle(27.435, 80.285, 10.849, 20.91, 0.512),
                new LRotatedRectangle(39.939, 80.397, 10.849, 20.91, 0.512),
                new LRotatedRectangle(52.444, 80.508, 10.849, 20.91, 0.512),
            };
            flatness029Param.AverageEachRegion = true;
            _flatness029.Param = flatness029Param;
            
        }

        #endregion

        #region 设置/更新图形信息

        public void UpdatePattern(LHeightImage referenceHeightImage, LGrayImage referenceGrayImage)
        {
            // [000]产品定位
            {
                var tmpImage = referenceHeightImage;
                _patternMatch000.UpdatePattern(tmpImage);
            }
            
        }

        #endregion

        #region 设置/更新参考值

        public void UpdateReference(LHeightImage referenceHeightImage, LGrayImage referenceGrayImage)
        {
            // [000]产品定位
            {
                var tmpImage = referenceHeightImage;
                _patternMatch000.UpdateReference(tmpImage);
            }
            
            // [001]基准平面
            {
                var tmpImage = referenceHeightImage;
                _plane001.UpdateReference(tmpImage);
            }
            
            // [002]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D002.UpdateReference(tmpImage);
            }
            
            // [003]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D003.UpdateReference(tmpImage);
            }
            
            // [004]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D004.UpdateReference(tmpImage);
            }
            
            // [005]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D005.UpdateReference(tmpImage);
            }
            
            // [006]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D006.UpdateReference(tmpImage);
            }
            
            // [007]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D007.UpdateReference(tmpImage);
            }
            
            // [008]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D008.UpdateReference(tmpImage);
            }
            
            // [009]直线(3D)
            {
                var tmpImage = referenceHeightImage;
                _line3D009.UpdateReference(tmpImage);
            }
            
            // [010]P1交点(3D)
            {
                _intersectionPoint3D010.UpdateReference(_line3D006.ReferenceResult.GlobalDetectLine, _line3D007.ReferenceResult.GlobalDetectLine);
            }
            
            // [011]P2交点(3D)
            {
                _intersectionPoint3D011.UpdateReference(_line3D007.ReferenceResult.GlobalDetectLine, _line3D008.ReferenceResult.GlobalDetectLine);
            }
            
            // [012]P3交点(3D)
            {
                _intersectionPoint3D012.UpdateReference(_line3D008.ReferenceResult.GlobalDetectLine, _line3D009.ReferenceResult.GlobalDetectLine);
            }
            
            // [013]P4交点(3D)
            {
                _intersectionPoint3D013.UpdateReference(_line3D006.ReferenceResult.GlobalDetectLine, _line3D009.ReferenceResult.GlobalDetectLine);
            }
            
            // [014]X1(3D)
            {
                _lineToPointDistance3D014.UpdateReference(_line3D002.ReferenceResult.GlobalDetectLine, _intersectionPoint3D010.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [015]Y1(3D)
            {
                _lineToPointDistance3D015.UpdateReference(_line3D003.ReferenceResult.GlobalDetectLine, _intersectionPoint3D010.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [016]X2(3D)
            {
                _lineToPointDistance3D016.UpdateReference(_line3D004.ReferenceResult.GlobalDetectLine, _intersectionPoint3D011.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [017]Y2(3D)
            {
                _lineToPointDistance3D017.UpdateReference(_line3D003.ReferenceResult.GlobalDetectLine, _intersectionPoint3D011.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [018]X3(3D)
            {
                _lineToPointDistance3D018.UpdateReference(_line3D004.ReferenceResult.GlobalDetectLine, _intersectionPoint3D012.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [019]Y3(3D)
            {
                _lineToPointDistance3D019.UpdateReference(_line3D005.ReferenceResult.GlobalDetectLine, _intersectionPoint3D012.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [020]X4(3D)
            {
                _lineToPointDistance3D020.UpdateReference(_line3D002.ReferenceResult.GlobalDetectLine, _intersectionPoint3D013.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [021]Y1(3D)
            {
                _lineToPointDistance3D021.UpdateReference(_line3D005.ReferenceResult.GlobalDetectLine, _intersectionPoint3D013.ReferenceResult.GlobalDetectPoint, _plane001.ReferenceResult.GlobalDetectPlane);
            }
            
            // [022]高度
            {
                var tmpImage = referenceHeightImage;
                _height022.UpdateReference(tmpImage, _plane001.ReferenceResult.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition));
            }
            
            // [023]高度
            {
                var tmpImage = referenceHeightImage;
                _height023.UpdateReference(tmpImage, _plane001.ReferenceResult.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition));
            }
            
            // [024]高度
            {
                var tmpImage = referenceHeightImage;
                _height024.UpdateReference(tmpImage, _plane001.ReferenceResult.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition));
            }
            
            // [026]平面
            {
                var tmpImage = referenceHeightImage;
                _plane026.UpdateReference(tmpImage);
            }
            
            // [025]平面度
            {
                var tmpImage = referenceHeightImage;
                _flatness025.UpdateReference(tmpImage, _plane026.ReferenceResult.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition));
            }
            
            // [027]平面度
            {
                var tmpImage = referenceHeightImage;
                _flatness027.UpdateReference(tmpImage, _plane026.ReferenceResult.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition));
            }
            
            // [028]平面度
            {
                var tmpImage = referenceHeightImage;
                _flatness028.UpdateReference(tmpImage, _plane026.ReferenceResult.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition));
            }
            
            // [029]平面度
            {
                var tmpImage = referenceHeightImage;
                _flatness029.UpdateReference(tmpImage, _plane026.ReferenceResult.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition));
            }
            
        }

        #endregion

        #region 执行

        public IList<ILToolInfo> Execute(LHeightImage inputHeightImage, LGrayImage inputGrayImage)
        {
            var heightImage = inputHeightImage;
            var grayImage = inputGrayImage;

            var results = new List<ILToolInfo>();
            var unitDic = new Dictionary<LUnitType, string>()
            {
                {LUnitType.None, ""},
                {LUnitType.Mm, "mm"},
                {LUnitType.Degree, "°"},
                {LUnitType.Mm2, "mm²"},
                {LUnitType.Mm3, "mm³"},
                {LUnitType.Number, "个"},
                {LUnitType.Percent, "%"},
            };


            // [000]产品定位
            {
                var tmpImage = heightImage;
                _patternMatch000.Execute(tmpImage);
            }
            var resultTypeList000 = new Dictionary<LPatternMatchResultType, string>();
            var eachResultTypeList000 = new Dictionary<LEachPatternMatchResultType, string>
            {
                {LEachPatternMatchResultType.EachPatternMatchResultScore, "相似度"},
            };
            var patternMatchToolInfo000 = new LPatternMatchToolInfo(_patternMatch000, resultTypeList000, eachResultTypeList000, unitDic, 0);
            results.Add(patternMatchToolInfo000);
            
            // [001]基准平面
            {
                var tmpImage = heightImage;
                _plane001.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList001 = new Dictionary<LPlaneResultType, string>();
            var planeToolInfo001 = new LPlaneToolInfo(_plane001, resultTypeList001, unitDic, 1);
            results.Add(planeToolInfo001);
            
            // [002]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D002.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList002 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo002 = new LLine3DToolInfo(_line3D002, resultTypeList002, unitDic, 2);
            results.Add(line3DToolInfo002);
            
            // [003]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D003.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList003 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo003 = new LLine3DToolInfo(_line3D003, resultTypeList003, unitDic, 3);
            results.Add(line3DToolInfo003);
            
            // [004]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D004.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList004 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo004 = new LLine3DToolInfo(_line3D004, resultTypeList004, unitDic, 4);
            results.Add(line3DToolInfo004);
            
            // [005]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D005.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList005 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo005 = new LLine3DToolInfo(_line3D005, resultTypeList005, unitDic, 5);
            results.Add(line3DToolInfo005);
            
            // [006]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D006.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList006 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo006 = new LLine3DToolInfo(_line3D006, resultTypeList006, unitDic, 6);
            results.Add(line3DToolInfo006);
            
            // [007]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D007.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList007 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo007 = new LLine3DToolInfo(_line3D007, resultTypeList007, unitDic, 7);
            results.Add(line3DToolInfo007);
            
            // [008]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D008.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList008 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo008 = new LLine3DToolInfo(_line3D008, resultTypeList008, unitDic, 8);
            results.Add(line3DToolInfo008);
            
            // [009]直线(3D)
            {
                var tmpImage = heightImage;
                _line3D009.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList009 = new Dictionary<LLine3DResultType, string>();
            var line3DToolInfo009 = new LLine3DToolInfo(_line3D009, resultTypeList009, unitDic, 9);
            results.Add(line3DToolInfo009);
            
            // [010]P1交点(3D)
            {
                _intersectionPoint3D010.Execute(_line3D006.Result.GlobalDetectLine, _line3D007.Result.GlobalDetectLine);
            }
            var resultTypeList010 = new Dictionary<LPointIntersection3DResultType, string>();
            var intersectionPoint3DToolInfo010 = new LPointIntersection3DToolInfo(_intersectionPoint3D010, resultTypeList010, unitDic, 10);
            intersectionPoint3DToolInfo010.AddReferenceLToolInfo(line3DToolInfo006);
            intersectionPoint3DToolInfo010.AddReferenceLToolInfo(line3DToolInfo007);
            results.Add(intersectionPoint3DToolInfo010);
            
            // [011]P2交点(3D)
            {
                _intersectionPoint3D011.Execute(_line3D007.Result.GlobalDetectLine, _line3D008.Result.GlobalDetectLine);
            }
            var resultTypeList011 = new Dictionary<LPointIntersection3DResultType, string>();
            var intersectionPoint3DToolInfo011 = new LPointIntersection3DToolInfo(_intersectionPoint3D011, resultTypeList011, unitDic, 11);
            intersectionPoint3DToolInfo011.AddReferenceLToolInfo(line3DToolInfo007);
            intersectionPoint3DToolInfo011.AddReferenceLToolInfo(line3DToolInfo008);
            results.Add(intersectionPoint3DToolInfo011);
            
            // [012]P3交点(3D)
            {
                _intersectionPoint3D012.Execute(_line3D008.Result.GlobalDetectLine, _line3D009.Result.GlobalDetectLine);
            }
            var resultTypeList012 = new Dictionary<LPointIntersection3DResultType, string>();
            var intersectionPoint3DToolInfo012 = new LPointIntersection3DToolInfo(_intersectionPoint3D012, resultTypeList012, unitDic, 12);
            intersectionPoint3DToolInfo012.AddReferenceLToolInfo(line3DToolInfo008);
            intersectionPoint3DToolInfo012.AddReferenceLToolInfo(line3DToolInfo009);
            results.Add(intersectionPoint3DToolInfo012);
            
            // [013]P4交点(3D)
            {
                _intersectionPoint3D013.Execute(_line3D006.Result.GlobalDetectLine, _line3D009.Result.GlobalDetectLine);
            }
            var resultTypeList013 = new Dictionary<LPointIntersection3DResultType, string>();
            var intersectionPoint3DToolInfo013 = new LPointIntersection3DToolInfo(_intersectionPoint3D013, resultTypeList013, unitDic, 13);
            intersectionPoint3DToolInfo013.AddReferenceLToolInfo(line3DToolInfo006);
            intersectionPoint3DToolInfo013.AddReferenceLToolInfo(line3DToolInfo009);
            results.Add(intersectionPoint3DToolInfo013);
            
            // [014]X1(3D)
            {
                _lineToPointDistance3D014.Execute(_line3D002.Result.GlobalDetectLine, _intersectionPoint3D010.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList014 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo014 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D014, resultTypeList014, unitDic, 14);
            lineToPointDistance3DToolInfo014.AddReferenceLToolInfo(line3DToolInfo002);
            lineToPointDistance3DToolInfo014.AddReferenceLToolInfo(intersectionPoint3DToolInfo010);
            lineToPointDistance3DToolInfo014.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo014);
            
            // [015]Y1(3D)
            {
                _lineToPointDistance3D015.Execute(_line3D003.Result.GlobalDetectLine, _intersectionPoint3D010.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList015 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo015 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D015, resultTypeList015, unitDic, 15);
            lineToPointDistance3DToolInfo015.AddReferenceLToolInfo(line3DToolInfo003);
            lineToPointDistance3DToolInfo015.AddReferenceLToolInfo(intersectionPoint3DToolInfo010);
            lineToPointDistance3DToolInfo015.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo015);
            
            // [016]X2(3D)
            {
                _lineToPointDistance3D016.Execute(_line3D004.Result.GlobalDetectLine, _intersectionPoint3D011.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList016 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo016 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D016, resultTypeList016, unitDic, 16);
            lineToPointDistance3DToolInfo016.AddReferenceLToolInfo(line3DToolInfo004);
            lineToPointDistance3DToolInfo016.AddReferenceLToolInfo(intersectionPoint3DToolInfo011);
            lineToPointDistance3DToolInfo016.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo016);
            
            // [017]Y2(3D)
            {
                _lineToPointDistance3D017.Execute(_line3D003.Result.GlobalDetectLine, _intersectionPoint3D011.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList017 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo017 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D017, resultTypeList017, unitDic, 17);
            lineToPointDistance3DToolInfo017.AddReferenceLToolInfo(line3DToolInfo003);
            lineToPointDistance3DToolInfo017.AddReferenceLToolInfo(intersectionPoint3DToolInfo011);
            lineToPointDistance3DToolInfo017.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo017);
            
            // [018]X3(3D)
            {
                _lineToPointDistance3D018.Execute(_line3D004.Result.GlobalDetectLine, _intersectionPoint3D012.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList018 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo018 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D018, resultTypeList018, unitDic, 18);
            lineToPointDistance3DToolInfo018.AddReferenceLToolInfo(line3DToolInfo004);
            lineToPointDistance3DToolInfo018.AddReferenceLToolInfo(intersectionPoint3DToolInfo012);
            lineToPointDistance3DToolInfo018.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo018);
            
            // [019]Y3(3D)
            {
                _lineToPointDistance3D019.Execute(_line3D005.Result.GlobalDetectLine, _intersectionPoint3D012.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList019 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo019 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D019, resultTypeList019, unitDic, 19);
            lineToPointDistance3DToolInfo019.AddReferenceLToolInfo(line3DToolInfo005);
            lineToPointDistance3DToolInfo019.AddReferenceLToolInfo(intersectionPoint3DToolInfo012);
            lineToPointDistance3DToolInfo019.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo019);
            
            // [020]X4(3D)
            {
                _lineToPointDistance3D020.Execute(_line3D002.Result.GlobalDetectLine, _intersectionPoint3D013.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList020 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo020 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D020, resultTypeList020, unitDic, 20);
            lineToPointDistance3DToolInfo020.AddReferenceLToolInfo(line3DToolInfo002);
            lineToPointDistance3DToolInfo020.AddReferenceLToolInfo(intersectionPoint3DToolInfo013);
            lineToPointDistance3DToolInfo020.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo020);
            
            // [021]Y1(3D)
            {
                _lineToPointDistance3D021.Execute(_line3D005.Result.GlobalDetectLine, _intersectionPoint3D013.Result.GlobalDetectPoint, _plane001.Result.GlobalDetectPlane);
            }
            var resultTypeList021 = new Dictionary<LDistanceLinePoint3DResultType, string>
            {
                {LDistanceLinePoint3DResultType.BaseHorizontalDistanceDistance, "基准平行距离"},
                {LDistanceLinePoint3DResultType.BaseVerticalDistanceDistance, "基准垂直距离"},
            };
            var lineToPointDistance3DToolInfo021 = new LDistanceLinePoint3DToolInfo(_lineToPointDistance3D021, resultTypeList021, unitDic, 21);
            lineToPointDistance3DToolInfo021.AddReferenceLToolInfo(line3DToolInfo005);
            lineToPointDistance3DToolInfo021.AddReferenceLToolInfo(intersectionPoint3DToolInfo013);
            lineToPointDistance3DToolInfo021.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(lineToPointDistance3DToolInfo021);
            
            // [022]高度
            {
                var tmpImage = heightImage;
                _height022.Execute(tmpImage, _plane001.Result.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition), _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList022 = new Dictionary<LHeightResultType, string>();
            var eachResultTypeList022 = new Dictionary<LEachHeightResultType, string>
            {
                {LEachHeightResultType.EachHeightResultAverageHeightHeight, "平均高度"},
            };
            var heightToolInfo022 = new LHeightToolInfo(_height022, resultTypeList022, eachResultTypeList022, unitDic, 22);
            heightToolInfo022.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(heightToolInfo022);
            
            // [023]高度
            {
                var tmpImage = heightImage;
                _height023.Execute(tmpImage, _plane001.Result.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition), _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList023 = new Dictionary<LHeightResultType, string>();
            var eachResultTypeList023 = new Dictionary<LEachHeightResultType, string>
            {
                {LEachHeightResultType.EachHeightResultAverageHeightHeight, "平均高度"},
            };
            var heightToolInfo023 = new LHeightToolInfo(_height023, resultTypeList023, eachResultTypeList023, unitDic, 23);
            heightToolInfo023.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(heightToolInfo023);
            
            // [024]高度
            {
                var tmpImage = heightImage;
                _height024.Execute(tmpImage, _plane001.Result.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition), _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList024 = new Dictionary<LHeightResultType, string>();
            var eachResultTypeList024 = new Dictionary<LEachHeightResultType, string>
            {
                {LEachHeightResultType.EachHeightResultAverageHeightHeight, "平均高度"},
            };
            var heightToolInfo024 = new LHeightToolInfo(_height024, resultTypeList024, eachResultTypeList024, unitDic, 24);
            heightToolInfo024.AddReferenceLToolInfo(planeToolInfo001);
            results.Add(heightToolInfo024);
            
            // [026]平面
            {
                var tmpImage = heightImage;
                _plane026.Execute(tmpImage, _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList026 = new Dictionary<LPlaneResultType, string>();
            var planeToolInfo026 = new LPlaneToolInfo(_plane026, resultTypeList026, unitDic, 26);
            results.Add(planeToolInfo026);
            
            // [025]平面度
            {
                var tmpImage = heightImage;
                _flatness025.Execute(tmpImage, _plane026.Result.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition), _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList025 = new Dictionary<LFlatnessResultType, string>
            {
                {LFlatnessResultType.Flatness, "平面度"},
            };
            var flatnessToolInfo025 = new LFlatnessToolInfo(_flatness025, resultTypeList025, unitDic, 25);
            flatnessToolInfo025.AddReferenceLToolInfo(planeToolInfo026);
            results.Add(flatnessToolInfo025);
            
            // [027]平面度
            {
                var tmpImage = heightImage;
                _flatness027.Execute(tmpImage, _plane026.Result.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition), _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList027 = new Dictionary<LFlatnessResultType, string>
            {
                {LFlatnessResultType.Flatness, "平面度"},
            };
            var flatnessToolInfo027 = new LFlatnessToolInfo(_flatness027, resultTypeList027, unitDic, 27);
            flatnessToolInfo027.AddReferenceLToolInfo(planeToolInfo026);
            results.Add(flatnessToolInfo027);
            
            // [028]平面度
            {
                var tmpImage = heightImage;
                _flatness028.Execute(tmpImage, _plane026.Result.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition), _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList028 = new Dictionary<LFlatnessResultType, string>
            {
                {LFlatnessResultType.Flatness, "平面度"},
            };
            var flatnessToolInfo028 = new LFlatnessToolInfo(_flatness028, resultTypeList028, unitDic, 28);
            flatnessToolInfo028.AddReferenceLToolInfo(planeToolInfo026);
            results.Add(flatnessToolInfo028);
            
            // [029]平面度
            {
                var tmpImage = heightImage;
                _flatness029.Execute(tmpImage, _plane026.Result.GlobalDetectPlane.ToLocal(tmpImage.ImagePosition), _patternMatch000.Result.DeltaPosition);
            }
            var resultTypeList029 = new Dictionary<LFlatnessResultType, string>
            {
                {LFlatnessResultType.Flatness, "平面度"},
            };
            var flatnessToolInfo029 = new LFlatnessToolInfo(_flatness029, resultTypeList029, unitDic, 29);
            flatnessToolInfo029.AddReferenceLToolInfo(planeToolInfo026);
            results.Add(flatnessToolInfo029);
            
            return results;
        }

        #endregion

        #region Functions

        public string[] GetDisplayText(IList<ILToolInfo> results)
        {
            return results.Select(result => result.DisplayText()).ToArray();
        }

        public ILToolMeasureValues[] GetMeasureValues(IList<ILToolInfo> results)
        {
            return results.Select(result => result.ToolMeasureValues()).ToArray();
        }

        #endregion

        #region 构造函数

        private readonly LHeightImage _referenceHeightImage;
        private readonly LGrayImage _referenceGrayImage;

        public __曼赫导热膏厚度检测(string contentsFolderPath)
        {
            var heightImage = new LHeightImage();
            heightImage.Read(Path.Combine(contentsFolderPath, "ref_height.png"));
            _referenceHeightImage = heightImage;
            var grayImage = new LGrayImage();
            grayImage.Read(Path.Combine(contentsFolderPath, "ref_gray.png"));
            _referenceGrayImage = grayImage;

            // 参数初始化
            Initialize(contentsFolderPath);

            // 设置/更新图形信息
            UpdatePattern(_referenceHeightImage, _referenceGrayImage);

            // 设置/更新参考值
            UpdateReference(_referenceHeightImage, _referenceGrayImage);
        }

        #endregion

        #region 实例

        private readonly LPatternMatchTool _patternMatch000 = new LPatternMatchTool();
        private readonly LPlaneTool _plane001 = new LPlaneTool();
        private readonly LLine3DTool _line3D002 = new LLine3DTool();
        private readonly LLine3DTool _line3D003 = new LLine3DTool();
        private readonly LLine3DTool _line3D004 = new LLine3DTool();
        private readonly LLine3DTool _line3D005 = new LLine3DTool();
        private readonly LLine3DTool _line3D006 = new LLine3DTool();
        private readonly LLine3DTool _line3D007 = new LLine3DTool();
        private readonly LLine3DTool _line3D008 = new LLine3DTool();
        private readonly LLine3DTool _line3D009 = new LLine3DTool();
        private readonly LPointIntersection3DTool _intersectionPoint3D010 = new LPointIntersection3DTool();
        private readonly LPointIntersection3DTool _intersectionPoint3D011 = new LPointIntersection3DTool();
        private readonly LPointIntersection3DTool _intersectionPoint3D012 = new LPointIntersection3DTool();
        private readonly LPointIntersection3DTool _intersectionPoint3D013 = new LPointIntersection3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D014 = new LDistanceLinePoint3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D015 = new LDistanceLinePoint3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D016 = new LDistanceLinePoint3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D017 = new LDistanceLinePoint3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D018 = new LDistanceLinePoint3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D019 = new LDistanceLinePoint3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D020 = new LDistanceLinePoint3DTool();
        private readonly LDistanceLinePoint3DTool _lineToPointDistance3D021 = new LDistanceLinePoint3DTool();
        private readonly LHeightTool _height022 = new LHeightTool();
        private readonly LHeightTool _height023 = new LHeightTool();
        private readonly LHeightTool _height024 = new LHeightTool();
        private readonly LPlaneTool _plane026 = new LPlaneTool();
        private readonly LFlatnessTool _flatness025 = new LFlatnessTool();
        private readonly LFlatnessTool _flatness027 = new LFlatnessTool();
        private readonly LFlatnessTool _flatness028 = new LFlatnessTool();
        private readonly LFlatnessTool _flatness029 = new LFlatnessTool();

        #endregion

    }
}
}