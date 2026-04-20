using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionApp.models
{
    public class ImageProcessor
    {
        public Mat ConvertToGray(Mat source)
        {
            if (source == null || source.Empty())
                return null;

            // BGR 彩色图转灰度
            if (source.Channels() == 3)
            {
                Mat grayMat = new Mat();
                Cv2.CvtColor(source, grayMat, ColorConversionCodes.BGR2GRAY);
                return grayMat;
            }

            // 如果已经是灰度图，直接返回克隆
            if (source.Channels() == 1)
            {
                return source.Clone();
            }

            return null;
        }

        /// <summary>
        /// 将图像转换为灰度图（返回新图像，不修改原图）
        /// </summary>
        public bool TryConvertToGray(Mat source, out Mat result)
        {
            result = ConvertToGray(source);
            return result != null;
        }
    }
}

