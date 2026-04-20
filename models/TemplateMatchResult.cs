using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionApp.models
{
    /// <summary>
    /// 模板匹配结果（Model 层数据结构）
    /// </summary>
    public class TemplateMatchResult
    {
        /// <summary>
        /// 匹配结果矩阵中的最小值
        /// 在使用方差法（SqDiff / SqDiffNormed）时，最小值表示最佳匹配位置
        /// </summary>
        public double MinValue { get; set; }

        /// <summary>
        /// 匹配结果矩阵中的最大值
        /// 在使用相关系数法（CCorr / CCorrNormed / CCoeff / CCoeffNormed）时，最大值表示最佳匹配位置
        /// </summary>
        public double MaxValue { get; set; }

        /// <summary>
        /// 最小值所在的位置坐标（X, Y）
        /// 当使用方差法时，这个点就是模板匹配的最佳位置左上角
        /// </summary>
        public Point MinLocation { get; set; }

        /// <summary>
        /// 最大值所在的位置坐标（X, Y）
        /// 当使用相关系数法时，这个点就是模板匹配的最佳位置左上角
        /// </summary>
        public Point MaxLocation { get; set; }

        /// <summary>
        /// 匹配到的矩形区域（基于最佳位置 + 模板宽高计算得出）
        /// 可以直接用于在原图上绘制框
        /// </summary>
        public Rect? BoundingBox { get; set; }

        /// <summary>
        /// 匹配是否成功
        /// true：匹配正常完成（不一定代表找到了有效目标）
        /// false：输入图像或模板无效
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 可视化的匹配结果矩阵（Mat 格式）
        /// 可用于调试、显示匹配热力图
        /// </summary>
        public Mat? VisualResult { get; set; }
    }
}
