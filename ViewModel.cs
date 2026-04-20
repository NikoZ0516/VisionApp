using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OpenCvSharp.WpfExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using VisionApp.models;
using VisionApp.Service;
using VisionApp.Services;

namespace VisionApp
{
    public partial class ViewModel : ObservableObject
    {
        [ObservableProperty]
        private BitmapSource? _displayImage;
        [ObservableProperty]
        private string _filePath = string.Empty;
        
        //原图
        public ICommand ToOriginCommand { get; }
        //灰度图
        public ICommand ToGrayCommand { get; }
        public ICommand SelectFileCommand { get; }


        private readonly IDialogService _dialogService;
        private readonly ImageLoader _imageLoader;
        

        
        public ViewModel(IDialogService dialogService)
        {

            // 初始化命令，指定点击时要执行的方法
            ToOriginCommand = new RelayCommand(ToOrigin);
            ToGrayCommand = new RelayCommand(ToGray);
             SelectFileCommand = new RelayCommand(SelectFile);

            _dialogService = dialogService;
            _imageLoader = new ImageLoader();


        }

        private void ToOrigin() {
            try
            {
                if (_filePath != null)
                {
                    DisplayImage = _imageLoader.LoadImage(_filePath).ToBitmapSource();
                }
            }
            catch (Exception e) {
                MessageBox.Show(e.Message);
            }
        }


        /// <summary>
        /// 转换为灰度图
        /// </summary>
        private void ToGray() {
            try {
                if (_displayImage != null) {

                }
            
            }
            catch(Exception e) {
                MessageBox.Show(e.Message);
            }
        }

        private void SelectFile()
        {
            // 调用 Service，获取用户选择的路径
            string? path = _dialogService.OpenFileDialog("图像文件|*.bmp;*.png;*.jpg");
            BitmapSource? bitmapSource;

            if (path != null)
            {
               
                FilePath = path;
                DisplayImage = _imageLoader.LoadImage(path).ToBitmapSource();
            }
        }
    }
}
