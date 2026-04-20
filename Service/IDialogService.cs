using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace VisionApp.Services
    {
        public interface IDialogService
        {
            /// <summary>
            /// 打开文件选择对话框
            /// </summary>
            /// <returns>选中的文件路径，如果取消则返回 null</returns>
            string? OpenFileDialog(string filter = "所有文件|*.*");
        }
    }

