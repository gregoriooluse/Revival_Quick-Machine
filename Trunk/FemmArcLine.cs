using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public class FemmArcLine : FemmData, ICloneable, IEquatable<FemmArcLine>
    {
        /// <summary>
        /// Center of the circle defining the arc
        /// </summary>
        private PointVector _center;

        /// <summary>
        /// Radius of the circle defining the arc
        /// </summary>
        private double _radius;

        /// <summary>
        /// Unit vector from the center of the circle to the midpoint
        /// of the arc
        /// </summary>
        private PointVector _unitFromCenterToMid;

        /// <summary>
        /// Unit vector from the end point to the start point
        /// or form the start point to the end point is negAngle
        /// is true
        /// </summary>
        private PointVector _unitFromEndToStart;

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmArcLine"/> class.
        /// Creates an Arc with negAngle = false;
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <param name="arc">The arc.</param>
        public FemmArcLine(FemmPoint start, FemmPoint end, Angle arc)
        {
            StartPoint = start;
            EndPoint = end;
            MaxSegmentAngle = new Angle {AngleInDegrees = 2.5f};
            ElementSize = -1;
            ArcAngle = arc;
            Group = 0;
            NodeBoundry = 0;
            HideInPost = false;
            NegAngle = false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmArcLine"/> class.
        /// Creates an Arc
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <param name="arc">The arc.</param>
        /// <param name="negAngle">if set to <c>true</c> [neg angle].</param>
        /// <remarks></remarks>
        public FemmArcLine(FemmPoint start, FemmPoint end, Angle arc, bool negAngle)
        {
            StartPoint = start;
            EndPoint = end;
            MaxSegmentAngle = new Angle {AngleInDegrees = 2.5f};
            ElementSize = -1;
            ArcAngle = arc;
            Group = 0;
            NodeBoundry = 0;
            HideInPost = false;
            NegAngle = negAngle;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmArcLine"/> class.
        /// Creates a line
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <remarks></remarks>
        public FemmArcLine(FemmPoint start, FemmPoint end)
        {
            StartPoint = start;
            EndPoint = end;
            MaxSegmentAngle = new Angle {AngleInDegrees = 2.5f};
            ElementSize = -1;
            ArcAngle = Angle.Zero;
            Group = 0;
            NodeBoundry = 0;
            HideInPost = false;
            NegAngle = false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmArcLine"/> class.
        /// Creates an arc with an arc angle =
        /// Angle.Diff(start.PointVector.Direction, end.PointVector.Direction);
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <param name="negAngle">if set to <c>true</c> [neg angle].</param>
        /// <remarks></remarks>
        public FemmArcLine(FemmPoint start, FemmPoint end, bool negAngle)
        {
            StartPoint = start;
            EndPoint = end;
            MaxSegmentAngle = new Angle {AngleInDegrees = 2.5f};
            ElementSize = -1;
            ArcAngle = Angle.Diff(start.PointVector.Direction, end.PointVector.Direction);
            Group = 0;
            NodeBoundry = 0;
            HideInPost = false;
            NegAngle = negAngle;
        }

        /// <summary>
        /// If the arc angle is less than one degree then the arc
        /// is a lined
        /// </summary>
        /// <remarks></remarks>
        public bool IsLine
        {
            get { return ArcAngle.AngleInDegrees < 1; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [show in post].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show in post]; otherwise, <c>false</c>.
        /// </value>
        public bool HideInPost { get; set; }

        /// <summary>
        /// Gets or sets the start point.
        /// </summary>
        /// <value>The start point.</value>
        /// <remarks></remarks>
        public FemmPoint StartPoint { get; set; }

        /// <summary>
        /// Gets or sets the end point.
        /// </summary>
        /// <value>The end point.</value>
        /// <remarks></remarks>
        public FemmPoint EndPoint { get; set; }

        /// <summary>
        /// Gets or sets the max segment angle.
        /// </summary>
        /// <value>The max segment angle.</value>
        /// <remarks></remarks>
        public Angle MaxSegmentAngle { get; set; }

        /// <summary>
        /// Gets or sets the arc angle.
        /// </summary>
        /// <value>The arc angle.</value>
        /// <remarks></remarks>
        public Angle ArcAngle { get; set; }

        /// <summary>
        /// Gets or sets the angle double.
        /// </summary>
        /// <value>
        /// The angle double.
        /// </value>
        public double AngleDouble
        {
            get
            {
                if (NegAngle)
                    return -ArcAngle.AngleInDegrees;

                return ArcAngle.AngleInDegrees;
            }

            set
            {
                NegAngle = value < 0;
                ArcAngle = new Angle {AngleInDegrees = (float) (Math.Abs(value))};
            }
        }

        /// <summary>
        /// Size of the local elements, -1 means
        /// the size is automatic
        /// </summary>
        /// <value>The size of the element.</value>
        /// <remarks></remarks>
        public double ElementSize { get; set; }

        /// <summary>
        /// Gets the DataGridViewRow row
        /// </summary>
        /// <remarks></remarks>
        public override DataGridViewRow DataRow
        {
            get
            {
                var row = new DataGridViewRow();
                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells[0].Value = "PointVector" + StartPoint.Index;

                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells[1].Value = "PointVector" + EndPoint.Index;

                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells[2].Value = ArcAngle.AngleInDegrees;

                return row;
            }
        }


        /// <summary>
        /// Gets the path.
        /// </summary>
        /// <remarks></remarks>
        public GraphicsPath Path
        {
            get
            {
                SetCenter();

                var path = new GraphicsPath();

                if (IsLine)
                {
                    path.AddLine(StartPoint.PointVector.Point, EndPoint.PointVector.Point);
                    return path;
                }

                PointVector start = StartPoint.PointVector - _center;
                var rec = new RectangleF((float) (_center.X - _radius), (float) (_center.Y - _radius),
                                         (float) (_radius*2),
                                         (float) (_radius*2));

                if (NegAngle)
                    path.AddArc(rec, start.Direction.AngleInDegrees, ArcAngle.AngleInDegrees);
                else
                    path.AddArc(rec, start.Direction.AngleInDegrees, -ArcAngle.AngleInDegrees);

                return path;
            }
        }

        /// <summary>
        /// Determines the direction of the center from the arc
        /// if _negAngle is false then the start point is clockwise
        /// of the end point, if true then the start point is counter-clockwise
        /// of end
        /// </summary>
        public bool NegAngle { get; set; }

        /// <summary>
        /// Gets the mid point of the arc/line
        /// </summary>
        public PointVector MidPoint
        {
            get
            {
                PointVector mid;

                if (IsLine)
                    mid = (StartPoint.PointVector + EndPoint.PointVector)/2;

                else
                {
                    SetCenter();

                    PointVector start = StartPoint.PointVector - _center;

                    mid = new PointVector(_radius, start.Direction - (ArcAngle/2));

                    if (NegAngle)
                        mid = mid + ArcAngle;

                    mid += _center;
                }

                return mid;
            }
        }

        #region ICloneable Members

        /// <summary>
        /// Creates a new object that is a copy of the current instance.
        /// Does a shallow copy, and sets the start and end points to null
        /// </summary>
        /// <returns>A new object that is a copy of this instance.</returns>
        /// <remarks></remarks>
        public override object Clone()
        {
            var arcLine = (FemmArcLine) MemberwiseClone();

            arcLine.StartPoint = null;
            arcLine.EndPoint = null;

            return arcLine;
        }

        #endregion

        #region IEquatable<FemmArcLine> Members

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// Checks if the starting and ending points are the same, and if the arc angles and negAngle
        /// are the same.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        public bool Equals(FemmArcLine other)
        {
            if (StartPoint == other.StartPoint && EndPoint == other.EndPoint)
            {
                if (IsLine && other.IsLine)
                    return true;

                if (ArcAngle == other.ArcAngle && NegAngle == other.NegAngle)
                    return true;
            }

            if (EndPoint == other.StartPoint && StartPoint == other.EndPoint)
            {
                if (IsLine && other.IsLine)
                    return true;

                if (ArcAngle == other.ArcAngle && NegAngle != other.NegAngle)
                    return true;
            }

            return false;
        }

        #endregion

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var pointString = new StringBuilder();

            if (!NegAngle)
            {
                pointString.Append(StartPoint.Index);
                pointString.Append('\t');
                pointString.Append(EndPoint.Index);
                pointString.Append('\t');
            }
            else
            {
                pointString.Append(EndPoint.Index);
                pointString.Append('\t');
                pointString.Append(StartPoint.Index);
                pointString.Append('\t');
            }

            if (IsLine)
            {
                pointString.Append(ElementSize);
                pointString.Append('\t');
            }
            else
            {
                pointString.Append(ArcAngle.AngleInDegrees);
                pointString.Append('\t');
                pointString.Append(MaxSegmentAngle.AngleInDegrees);
                pointString.Append('\t');
            }
            pointString.Append(NodeBoundry);
            pointString.Append('\t');
            pointString.Append(Convert.ToInt32(HideInPost));
            pointString.Append('\t');
            pointString.Append(Group);

            return pointString.ToString();
        }

        /// <summary>
        /// Sets the center point, the radius, the unit vector pointing from end to start
        /// and the unit vector pointing from the center to the midpoint.
        /// </summary>
        /// <remarks></remarks>
        private void SetCenter()
        {
            // if this is a line then there is no center
            if (IsLine)
                return;

            PointVector start = StartPoint.PointVector;
            PointVector end = EndPoint.PointVector;

            // if we have a negative arc we swap the start and end points. 
            if (NegAngle)
            {
                start = EndPoint.PointVector;
                end = StartPoint.PointVector;
            }

            // find the distance from start to finish
            double dis = PointVector.Distance(start, end);

            // gives the unit vector pointing from end to start
            // by subtracting by end I am making end be my new origin.
            _unitFromEndToStart = (start - end)/dis;

            // gives the radius of the circle in which our arc lies on.  
            _radius = dis/(2.0*Math.Sin(ArcAngle.AngleInRadians/2.0));

            // gives the length of the perpendicular bisector to the line connecting start and end
            double bisec = Math.Sqrt(_radius*_radius - (dis/2)*(dis/2));

            // calculates the center by traveling (dis/2) units toward start (from end)
            // then traveling bisec units along the perpendicular bisector.  
            _center = end + PointVector.ToSpace(_unitFromEndToStart, new PointVector((float) dis/2, (float) bisec));

            // now we set the mid point to the arc
            // calculate the midpoint of the arc by travelling (dis/2) units toward start
            // from end, then travel (_radius - bisec) along the perpendicular bisector,
            // but away from the center
            PointVector midPoint = end +
                                   PointVector.ToSpace(_unitFromEndToStart,
                                                       new PointVector((float) dis/2, (float) -(_radius - bisec)));

            // Find the unit vector that in the direction of the midpoint (from the center
            // of the circle).  
            _unitFromCenterToMid = (midPoint - _center)/_radius;
        }

        /// <summary>
        /// Returns the select path for the FemmItem -- for a point this
        /// will be a circle, and for a line/arc this will be a square.
        /// </summary>
        /// <param name="transposeMatrix">The transpose matrix.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public override GraphicsPath SelectPath(Matrix transposeMatrix)
        {
            var path = new GraphicsPath();
            var pMids = new[] {MidPoint.Point};

            transposeMatrix.TransformPoints(pMids);

            path.AddRectangle(new RectangleF(pMids[0].X - 5, pMids[0].Y - 5, 10, 10));

            return path;
        }

        /// <summary>
        /// Adds the angle to the femm object
        /// </summary>
        /// <param name="angle">The angle.</param>
        public override void AddAngle(Angle angle)
        {
            // don't need to do anything
        }

        /// <summary>
        /// Moves the select point. Changes the arc.
        /// First determine if the arc is negative
        /// then project to point onto the perpendicular bisector
        /// and update the arc.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <remarks></remarks>
        public override bool MovePoint(PointVector point)
        {
            PointVector start = StartPoint.PointVector;
            PointVector end = EndPoint.PointVector;

            PointVector toPoint = point - start;
            PointVector toEnd = end - start;

            bool prevNegAngle = NegAngle;

            // find out which side of the toEnd vector the point
            // is located.  
            NegAngle = PointVector.CrossProduct(toPoint, toEnd) > 0;

            if (IsLine)
            {
                ArcAngle = new Angle {AngleInDegrees = 1.1f};
                return true;
            }

            if (prevNegAngle ^ NegAngle)
            {
                ArcAngle = Angle.Zero;
                return false;
            }

            if (NegAngle)
            {
                start = EndPoint.PointVector;
                end = StartPoint.PointVector;

                toEnd = end - start;
            }

            toPoint = point - _center;

            // find the point projected onto the unitFromCenterToMid vector
            PointVector projected = _center +
                                    PointVector.ToSpace(_unitFromCenterToMid,
                                                        new PointVector((float) toPoint.Magnitude, 0));

            PointVector toProjected = projected - start;

            double angle = Math.Acos((toEnd.Magnitude/2)/toProjected.Magnitude);
            double newArc = 4*angle*180/Math.PI;

            if (newArc > 180)
                return true;

            if (newArc < 1)
            {
                ArcAngle = Angle.Zero;
                return false;
            }

            if (double.IsNaN(newArc))
            {
                ArcAngle = Angle.Zero;
                return false;
            }

            ArcAngle = new Angle {AngleInDegrees = (float) newArc};

            return true;
        }

        /// <summary>
        /// Transforms the arc line -- doesn't need to do anything
        /// </summary>
        /// <param name="transform">The transform.</param>
        public override void Transform(Matrix transform)
        {
        }

        public override string Save()
        {
            return base.Save() + " " + ElementSize + " " + HideInPost + " " + MaxSegmentAngle + " " + ArcAngle + " " +
                   NegAngle + " " + StartPoint.IndexLocal + " " + EndPoint.IndexLocal;
        }

        public FemmArcLine(string arcLine, out int start, out int end)
        {
            string[] data = arcLine.Split(new[] {' '});

            Group = int.Parse(data[0]);
            IsConnect = bool.Parse(data[1]);
            NodeBoundry = int.Parse(data[2]);
            ElementSize = double.Parse(data[3]);
            HideInPost = bool.Parse(data[4]);
            MaxSegmentAngle = new Angle{AngleInDegrees = float.Parse(data[5])};
            ArcAngle = new Angle { AngleInDegrees = float.Parse(data[6])};
            NegAngle = bool.Parse(data[7]);

            start = int.Parse(data[8]);
            end = int.Parse(data[9]);
        }
    }
}