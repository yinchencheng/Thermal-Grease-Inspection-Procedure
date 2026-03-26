using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LjDevExt;

namespace LjdSampleWrapper
{
    partial class LjdMeasureEx
    {
        /// <summary>参数修改指令</summary>
        private LParaEditCommand[] ExternalParameters = null;

        /// <summary>
        /// 编辑工具检测参数，并将相应内容保存到项目文件夹内（下次启动时将继续使用）
        /// </summary>
        /// <returns></returns>
        public bool SetToolParameter()
        {
            if (MeasureInstance == null) { return false; }
            if (System.Threading.Thread.CurrentThread.GetApartmentState() != System.Threading.ApartmentState.STA)
            {
                System.Threading.Thread setParaThread = new System.Threading.Thread(
                    () => { SetToolParameter(); });
                setParaThread.SetApartmentState(System.Threading.ApartmentState.STA);
                setParaThread.Start();
                return false;
            }
            using (LjdMeasureParamterEditForm ljdpe = new LjdMeasureParamterEditForm(MeasureInstance, ExternalParameters))
            {
                ljdpe.TopMost = true;
                ljdpe.ShowDialog();
                MeasureInstance.UpdatePattern();
                MeasureInstance.UpdateReference();
                ExternalParameters = ljdpe.Commands;
                return ValueEditHelper.SaveParaEditCommands(ExternalParameters, ProjectFolder);
            }
        }
    }
}
