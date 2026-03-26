using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Keyence.LjDevCommon;
using Keyence.LjDevMeasure;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        private static string[] rawFolderNames = new string[] { "A", "B", "C", "D", "E", "F" };
        private int nextSaveIndex = 0;
        /// <summary>保存历史图像</summary>
        private bool SaveRawImages(LHeightImage[] heightImg, LGrayImage[] grayImg, LHeightImage filteredHegiht, LGrayImage filterGray)
        {
            try
            {
                if (heightImg == null || heightImg.Length == 0) { return false; }
                grayImg = grayImg == null ? new LGrayImage[0] : grayImg;
                if (RawImageFolder == null || string.IsNullOrEmpty(RawImageFolder)) { return false; }
                if (!Directory.Exists(RawImageFolder)) { Directory.CreateDirectory(RawImageFolder); }
                int count = Math.Min(rawFolderNames.Length, heightImg.Length);
                int saveCount = 0;
                bool isAlreadyExist = true;
                DirectoryInfo aFolder = new DirectoryInfo(Path.Combine(RawImageFolder, rawFolderNames[0]));
                while (isAlreadyExist)
                {
                    nextSaveIndex++;
                    isAlreadyExist = aFolder.Exists && File.Exists(Path.Combine(aFolder.FullName, string.Format("height_{0:D}.png", nextSaveIndex)));
                }
                if (FilteredImageFolder != null && !string.IsNullOrEmpty(FilteredImageFolder) && filteredHegiht.IsEnable())
                {
                    if (!Directory.Exists(FilteredImageFolder)) { Directory.CreateDirectory(FilteredImageFolder); }
                    filteredHegiht.Write(Path.Combine(FilteredImageFolder, string.Format("height_{0:D}.png", nextSaveIndex)));
                    filterGray.Write(Path.Combine(FilteredImageFolder, string.Format("gray_{0:D}.png", nextSaveIndex)));
                }
                for (int i = 0; i < count; i++)
                {
                    DirectoryInfo curFolder = new DirectoryInfo(Path.Combine(RawImageFolder, rawFolderNames[i]));
                    if (!curFolder.Exists) { Directory.CreateDirectory(curFolder.FullName); }
                    LFileIOErrorCode FC = heightImg[i].Write(Path.Combine(curFolder.FullName,
                        string.Format("height_{0:D}.png", nextSaveIndex)));
                    saveCount = FC == LFileIOErrorCode.Success ? saveCount + 1 : saveCount;
                    if (grayImg.Length > i && grayImg[i].IsEnable())
                    {
                        grayImg[i].Write(Path.Combine(curFolder.FullName,
                        string.Format("gray_{0:D}.png", nextSaveIndex)));
                    }
                }
                return saveCount > 0;
            }
            catch
            {

            }
            return false;
        }
    }
}
