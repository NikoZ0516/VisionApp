using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;

namespace VisionApp.models
{

    namespace VisionApp.Models
    {
        /// <summary>
        /// 模板匹配器
        /// </summary>
        public class TemplateMatcher
        {
            public TemplateMatchResult Match(Mat source, Mat template, TemplateMatchModes method = TemplateMatchModes.CCoeffNormed)
            {
                if (source == null || template == null)
                    return new TemplateMatchResult { IsSuccess = false };

                if (source.Width < template.Width || source.Height < template.Height)
                    return new TemplateMatchResult { IsSuccess = false };

                //OpenCV 模板匹配核心
                Mat result = new Mat();
                Cv2.MatchTemplate(source, template, result, method);
                Cv2.MinMaxLoc(result, out double minVal, out double maxVal, out Point minLoc, out Point maxLoc);

                Rect boundingBox = method == TemplateMatchModes.SqDiff || method == TemplateMatchModes.SqDiffNormed
                    ? new Rect(minLoc.X, minLoc.Y, template.Width, template.Height)
                    : new Rect(maxLoc.X, maxLoc.Y, template.Width, template.Height);

                return new TemplateMatchResult
                {
                    MinValue = minVal,
                    MaxValue = maxVal,
                    MinLocation = minLoc,
                    MaxLocation = maxLoc,
                    BoundingBox = boundingBox,
                    IsSuccess = true
                };
            }
            /// <summary>
            /// 从 Mat 中提取模板（截取 ROI）
            /// </summary>
            public Mat ExtractTemplate(Mat source, Rect region)
            {
                if (source == null || source.Empty())
                    return null;

                if (region.X < 0 || region.Y < 0 ||
                    region.Width <= 0 || region.Height <= 0 ||
                    region.X + region.Width > source.Width ||
                    region.Y + region.Height > source.Height)
                    return null;

                // 截取指定区域
                return new Mat(source, new OpenCvSharp.Rect(region.X, region.Y, region.Width, region.Height));
            }
        }
    }

        
}
