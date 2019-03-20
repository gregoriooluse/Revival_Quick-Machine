using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;

namespace QuickMotorV2
{
    public class StaticFunctions
    {
        /// <summary>
        /// Euclid's algorithm to find
        /// the gcd of a and b
        /// </summary>
        /// <param name="a">A.</param>
        /// <param name="b">The b.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static int EuclidAlgorithm(int a, int b)
        {
            if (a == 0)
                return 0;

            if (b == 0)
                return a;

            return EuclidAlgorithm(b, a%b);
        }

        /// <summary>
        /// Gets the string path -- the string for each winding area.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="scaleX">The scale X.</param>
        /// <param name="scaleY">The scale Y.</param>
        /// <param name="outerRadiusStator">The outer radius stator.</param>
        /// <param name="graphics">The graphics.</param>
        /// <param name="center">The center.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static GraphicsPath GetStringPath(string value, float scaleX, float scaleY, double outerRadiusStator,
                                                 Graphics graphics, PointVector center)
        {
            var stringPath = new GraphicsPath();

            var font = new Font(new FontFamily("Times New Roman"), 16, FontStyle.Regular);

            // Add the string to the path.
            stringPath.AddString(value, new FontFamily("Times New Roman"),
                                 (int) FontStyle.Bold, 16, new Point(0, 0), StringFormat.GenericDefault);

            SizeF size = graphics.MeasureString(value, font);

            var transformMatrix = new Matrix();

            transformMatrix.Translate(-size.Width/2.53f, -size.Height/2.53f);

            if (center.Direction.AngleInDegrees < 270 && center.Direction.AngleInDegrees >= 90)
                transformMatrix.Rotate(180 + center.Direction.AngleInDegrees, MatrixOrder.Append);

            else
                transformMatrix.Rotate(center.Direction.AngleInDegrees, MatrixOrder.Append);

            transformMatrix.Translate((float) (center.Point.X*scaleX/(2*outerRadiusStator) + scaleX/2),
                                      (float) (center.Point.Y*scaleY/(2*outerRadiusStator) + scaleY/2),
                                      MatrixOrder.Append);

            stringPath.Transform(transformMatrix);

            return stringPath;
        }

        /// <summary>
        /// Gets the color.
        /// </summary>
        /// <param name="rangeStart">The range start - Complete Red.</param>
        /// <param name="rangeEnd">The range end - Complete Blue.</param>
        /// <param name="actualValue">The actual value.</param>
        /// <returns></returns>
        public static Color GetColor(int rangeStart, int rangeEnd, int actualValue)
        {
            if (rangeStart >= rangeEnd) return Color.Black;

            if (actualValue >= rangeEnd)
                rangeEnd = actualValue + 1;

            int max = rangeEnd - rangeStart; // make the scale start from 0
            int value = actualValue - rangeStart; // adjust the value accordingly

            int red = (255*value)/max;
            int blue = 255 - red;

            return Color.FromArgb(red, 0, blue);
        }

        /// <summary>
        /// Waits for the number of processes with name equal to the input name to be
        /// less then input count
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="count">The count.</param>
        /// <param name="waitTime">The wait time.</param>
        public static void WaitForProcess(string name, int count, int waitTime)
        {
            int numPorc;

            do
            {
                Process[] processlist = Process.GetProcesses();

                numPorc = processlist.Count(process => process.ProcessName == name);

                if (numPorc > count)
                    Thread.Sleep(waitTime);
            } while (numPorc >= count);
        }

        /// <summary>
        /// Sets the angle list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="angles">The angles.</param>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static bool SetAngleList(string value, List<double> angles, Angle start, Angle end)
        {
            int temp;

            if (!int.TryParse(value, out temp))
                return false;

            if (temp < 1)
                return false;

            angles.Add(start.AngleInDegrees);

            for (int i = 1; i < temp; i++)
                angles.Add(new Angle
                    {AngleInDegrees = (i*(end.AngleInDegrees - start.AngleInDegrees)/temp) + start.AngleInDegrees}.AngleInDegrees);

            return true;
        }

        /// <summary>
        /// Sets the angle list2.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="angles">The angles.</param>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static bool SetAngleList2(string value, List<double> angles, Angle start, Angle end)
        {
            int temp;

            if (!int.TryParse(value, out temp))
                return false;

            if (temp < 1)
                return false;

            angles.Add(start.AngleInDegrees);

            for (int i = 1; i < temp; i++)
                angles.Add(new Angle
                    {AngleInDegrees = (i*Angle.Diff(start, end).AngleInDegrees/(temp - 1)) + start.AngleInDegrees}.AngleInDegrees);

            return true;
        }

        public static double Max(double [][] arr)
        {
            double max = double.MinValue;

            for(int i = 0; i < arr.Count(); i++)
            {
                for(int j = 0; j < arr[i].Count(); j++)
                {
                    if (max < arr[i][j])
                        max = arr[i][j];
                }
            }

            return max;
        }

        public static double Min(double [][] arr)
        {
            double min = double.MaxValue;

            for(int i = 0; i < arr.Count(); i++)
            {
                for(int j = 0; j < arr[i].Count(); j++)
                {
                    if (min > arr[i][j])
                        min = arr[i][j];
                }
            }

            return min;
        }
    }
}