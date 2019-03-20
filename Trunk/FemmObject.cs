using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;

namespace QuickMotorV2
{
    public abstract class FemmObject
    {
         public int NewlyUniformIndex { get; set; }
        
        /// <summary>
        /// Gets the femm points.
        /// </summary>
        /// <value>The femm points.</value>
        /// <remarks></remarks>
        public abstract List<FemmPoint> FemmPoints { get; }

        /// <summary>
        /// Gets / Sets the femm arc lines.
        /// </summary>
        /// <value>The femm arc lines.</value>
        /// <remarks></remarks>
        public virtual List<FemmArcLine> FemmArcLines { get; protected set; }

        /// <summary>
        /// Gets the center vector.
        /// </summary>
        /// <remarks></remarks>
        public virtual PointVector CenterVector
        {
            get
            {
                var sum = new PointVector(0, 0);
                sum = FemmPoints.Aggregate(sum, (current, femmPoint) => current + femmPoint.PointVector);

                return sum/FemmPoints.Count;
            }
        }

        /// <summary>
        /// Gets the femm data -- this includes the points, lines and arcs
        /// </summary>
        /// <remarks></remarks>
        public virtual List<FemmData> FemmData
        {
            get
            {
                var data = new List<FemmData>();

                data.AddRange(FemmPoints);
                data.AddRange(FemmArcLines);

                return data;
            }
        }

        /// <summary>
        /// Adds the angle to all FemmData, and the center angle
        /// </summary>
        /// <param name="angle">The angle.</param>
        public virtual void AddAngle(Angle angle)
        {
            foreach (FemmPoint item in FemmPoints)
                item.AddAngle(angle);
        }

        /// <summary>
        /// Gets the objects outline -- not including the hidden middle arc
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public virtual GraphicsPath GetOutLinePath()
        {
            var path = new GraphicsPath();

            foreach (FemmArcLine item in FemmArcLines)
                path.AddPath(item.Path, true);

            return path;
        }
    }
}