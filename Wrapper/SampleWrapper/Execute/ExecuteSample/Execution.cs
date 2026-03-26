using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Keyence.LjDevCommon;
using LjDevExt;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>测量设定</summary>
        public readonly LjdMeasureInstance MeasureInstance = null;
        /// <summary>使用图像执行检测</summary>
        public bool Execute(LHeightImage heightImage, LGrayImage grayImage, bool exportData, bool saveImage)
        {
            if (MeasureInstance == null || !MeasureInstance.IsEnable) { return false; }
            if (!heightImage.IsEnable()) { return false; }
            bool executed = false;
            try
            {
                DateTime start = DateTime.Now;
                LjdExecuteResult tmpResult = MeasureInstance.Execute(heightImage, grayImage);
                if(tmpResult != null && tmpResult.IsEnable)
                {
                    string curExtStr = GetNextExternalString(out string text, true) ? text : "";
                    if (scriptTool != null && scriptTool.IsEnable)
                    {
                        scriptTool.Execute(tmpResult.DstHeightImage, tmpResult.DstGrayImage, tmpResult.Results);
                        tmpResult.Results.Add(scriptTool.ResultInfo);
                    }
                    tmpResult.RawHeightImages = new LHeightImage[] { heightImage };
                    tmpResult.RawGrayImages = new LGrayImage[] { grayImage };
                    tmpResult.ExternalString = curExtStr;
                    UpdateJudgement(tmpResult.Results);
                    tmpResult.IsJudgeOK = Judgements == null || Judgements.Length == 0 || Judgements.All(t => t.Judgement == LJudgementStatus.OK);
                    if (exportData) {ExportJudgementDetail(tmpResult.ExternalString); ExportData(tmpResult); }
                    AppendDataLog();
                    if (saveImage)
                    {
                        SaveRawImages(new LHeightImage[] { heightImage }, new LGrayImage[] { grayImage },
                            tmpResult.DstHeightImage, tmpResult.DstGrayImage);
                    }
                    TimeSpan timeCost = DateTime.Now - start;
                    tmpResult.ExecuteTimeCost = timeCost;
                    executed = resultBuffer.AppendResult(tmpResult);
                    return tmpResult.IsEnable;
                }
                return false;
              
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (executed)
                {
                    OnImageExecuted();
                }
            }
        }
        /// <summary>使用图像执行检测</summary>
        public bool Execute(LHeightImage[] heightImages, LGrayImage[] grayImages, bool exportData, bool saveImage)
        {
            if (MeasureInstance == null || !MeasureInstance.IsEnable) { return false; }
            if (heightImages == null || !grayImages.Any()) { return false; }
            if (MeasureType == LMeasureTypeEx.Normal)
            {
                return Execute(heightImages[0], grayImages != null && grayImages.Any() ? grayImages[0] : new LGrayImage(), exportData, saveImage);
            }
            bool executed = false;
            try
            {
                DateTime start = DateTime.Now;
                LjdExecuteResult tmpResult = MeasureInstance.Execute(heightImages, grayImages);
                if(tmpResult != null && tmpResult.IsEnable)
                {
                    string curExtStr = GetNextExternalString(out string text, true) ? text : "";
                    if (scriptTool != null && scriptTool.IsEnable)
                    {
                        scriptTool.Execute(tmpResult.DstHeightImage, tmpResult.DstGrayImage, tmpResult.Results);
                        tmpResult.Results.Add(scriptTool.ResultInfo);
                    }
                    tmpResult.RawHeightImages = heightImages;
                    tmpResult.RawGrayImages = grayImages;
                    tmpResult.ExternalString = curExtStr;
                    UpdateJudgement(tmpResult.Results);
                    tmpResult.IsJudgeOK = Judgements == null || Judgements.Length == 0 || Judgements.All(t => t.Judgement == LJudgementStatus.OK);
                    if (exportData) { ExportJudgementDetail(tmpResult.ExternalString); ExportData(tmpResult); }
                    AppendDataLog();
                    if (saveImage) { SaveRawImages(heightImages, grayImages, tmpResult.DstHeightImage, tmpResult.DstGrayImage); }
                    TimeSpan timeCost = DateTime.Now - start;
                    tmpResult.ExecuteTimeCost = timeCost;
                    executed = resultBuffer.AppendResult(tmpResult);
                    return tmpResult.IsEnable;
                }
                return false;
               
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (executed)
                {
                    OnImageExecuted();
                }
            }
        }
        /// <summary>使用图像执行检测</summary>
        private bool UpdateReferenceResult()
        {
            if (MeasureInstance == null || !MeasureInstance.IsEnable) { return false; }
            try
            {
                DateTime start = DateTime.Now;
                LjdExecuteResult tmpResult = MeasureInstance.IsMultiCombineEnable ?
                    MeasureInstance.Execute(MeasureInstance.ReferenceHeightImageList,MeasureInstance.ReferenceGrayImageList):
                    MeasureInstance.Execute(MeasureInstance.ReferenceHeightImage,MeasureInstance.ReferenceGrayImage);
                if (tmpResult != null && tmpResult.IsEnable)
                {
                    if (scriptTool != null && scriptTool.IsEnable)
                    {
                        scriptTool.Execute(tmpResult.DstHeightImage, tmpResult.DstGrayImage, tmpResult.Results);
                        tmpResult.Results.Add(scriptTool.ResultInfo);
                    }
                    tmpResult.RawHeightImages = MeasureInstance.IsMultiCombineEnable ?
                        MeasureInstance.ReferenceHeightImageList : new LHeightImage[] { MeasureInstance.ReferenceHeightImage };
                    tmpResult.RawGrayImages = MeasureInstance.IsMultiCombineEnable ?
                         MeasureInstance.ReferenceGrayImageList : new LGrayImage[] { MeasureInstance.ReferenceGrayImage };
                    tmpResult.IsJudgeOK = true;
                    TimeSpan timeCost = DateTime.Now - start;
                    tmpResult.ExecuteTimeCost = timeCost;
                    ReferenceResult = tmpResult.IsEnable ? tmpResult : new LjdExecuteResult();
                }
                return ReferenceResult != null;

            }
            catch (Exception ex)
            {
            }
            ReferenceResult = null;
            return false;
        }
    }
}
