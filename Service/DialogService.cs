using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisionApp.Services;

namespace VisionApp.Service
{
    public class DialogService : IDialogService
    {
        public string? OpenFileDialog(string filter = "所有文件|*.*")
        {
            var dialog = new OpenFileDialog
            {
                Filter = filter
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }
    }
}
