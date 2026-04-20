using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Models/ImageLoader.cs
using OpenCvSharp;

namespace VisionApp.models
{
    /// <summary>
    /// 加载图片
    /// </summary>
        public class ImageLoader
        {
            public Mat LoadImage(string filePath)
            {
                if (string.IsNullOrEmpty(filePath))
                    return null;

                Mat mat = Cv2.ImRead(filePath);
                if (mat.Empty())
                    return null;

                return mat;
            }
        }
    
}
