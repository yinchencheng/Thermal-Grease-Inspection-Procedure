using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LjDevExt.OpenSource;

namespace LjdSampleWrapper
{
    internal partial class OpenSourceLicense : AntdUI.Window
    {
        public OpenSourceLicense()
        {
            InitializeComponent();
        }
        private List<(LibraryInfomation, AntdUI.MenuItem)> libInfos = new List<(LibraryInfomation, AntdUI.MenuItem)>();
        private void OpenSourceLicense_Shown(object sender, EventArgs e)
        {
            List<LibraryInfomation> libs = new List<LibraryInfomation>();
            libs.AddRange(LjDevExt.OpenSource.Licenses.OpenSourceLicenses);
            libs.Add(Licenses.ANTDUI);
            foreach(LibraryInfomation lib in libs)
            {
                AntdUI.MenuItem tmpItem = new AntdUI.MenuItem()
                {
                    Text = string.Format("{0:S} v{1:S}\r\n{2:S}", lib.Name, lib.Version, lib.LicenseType)
                };
                _menuLibrarys.Items.Add(tmpItem);
                libInfos.Add((lib, tmpItem));
            }
            _menuLibrarys.Select(libInfos.First().Item2, true);
        }

        private void _menuLibrarys_SelectChanged(object sender, AntdUI.MenuSelectEventArgs e)
        {
            int idx = e.Value == null ? -1: libInfos.FindIndex(t => t.Item2 == e.Value);
            if (idx < 0) { _menuLibrarys.Select(libInfos.First().Item2, true); return; }
            tbx_LicenseText.Text =
                string.Format("{0:S} v{1:S}\r\n{5:S}\r\n{2:S}\r\n{3:S}\r\n{4:S}",
                libInfos[idx].Item1.Name, libInfos[idx].Item1.Version,
                libInfos[idx].Item1.CopyRight, libInfos[idx].Item1.Description, libInfos[idx].Item1.LicenseText,libInfos[idx].Item1.ProjectUrl);
        }
    }
}
