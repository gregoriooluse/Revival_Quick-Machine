using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace QuickMotorV2
{
    public enum SharedFemmRotor
    {
        Inner = 0,
        Outer
    }

    public class RotorLobe : SymmetricFemmObjectShared<SharedFemmRotor>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RotorLobe"/> class.
        /// </summary>
        /// <param name="outerArc">The top arc.</param>
        /// <param name="innerArc">The bottom arc.</param>
        /// <param name="centerTheta">The center theta.</param>
        /// <param name="outerRadius">The radius.</param>
        /// <param name="innerRadius">The inner radius.</param>
        /// <param name="leftConnectorPoint">The left connector point.</param>
        /// <param name="rightConnectorPoint">The right connector point.</param>
        /// <param name="index">Index </param>
        public RotorLobe(Angle outerArc, Angle innerArc, Angle centerTheta, double outerRadius, double innerRadius,
                         FemmPoint leftConnectorPoint, FemmPoint rightConnectorPoint, int index) : base(index)
        {
            CenterTheta = centerTheta;

            Uniform = true;

            leftSharedPoints = initializeSharedPoints();
            rightSharedPoints = initializeSharedPoints();

            LeftPoints = InitializeSide(-(outerArc/2), -(innerArc/2), outerRadius, innerRadius);
            RightPoints = InitializeSide(outerArc/2, innerArc/2, outerRadius, innerRadius);

            LeftArcLines = new List<FemmArcLine>();
            RightArcLines = new List<FemmArcLine>();

            LeftArcLines.Add(new FemmArcLine(InnerLeft, OuterLeft, Angle.Zero));
            RightArcLines.Add(new FemmArcLine(OuterRight, InnerRight, Angle.Zero));

            LeftConnectorPoint = leftConnectorPoint;
            RightConnectorPoint = rightConnectorPoint;

            LeftConnectorPoint.IsConnect = true;
            RightConnectorPoint.IsConnect = true;

            LeftConnectorArcAngle = Angle.Diff(InnerLeft.PointVector.Direction, LeftConnectorPoint.PointVector.Direction);
            LeftConnectorNegAngle = true;

            RightConnectorArcAngle = Angle.Diff(InnerRight.PointVector.Direction,
                                                RightConnectorPoint.PointVector.Direction);
            RightConnectorNegAngle = true;
        }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="RotorLobe"/> is uniform.
        /// </summary>
        /// <value>
        /// {D255958A-8513-4226-94B9-080D98F904A1  <c>true</c> if uniform; otherwise, <c>false</c>.
        /// </value>
        public bool Uniform { get; set; }

        /// <summary>
        /// Gets or sets the left connector point.
        /// </summary>
        /// <value>
        /// The left connector point.
        /// </value>
        public FemmPoint LeftConnectorPoint { get; set; }

        /// <summary>
        /// Gets or sets the right connector point.
        /// </summary>
        /// <value>
        /// The right connector point.
        /// </value>
        public FemmPoint RightConnectorPoint { get; set; }

        /// <summary>
        /// Gets or sets the right connector arc angle.
        /// </summary>
        /// <value>
        /// The right connector arc angle.
        /// </value>
        public Angle RightConnectorArcAngle { get; set; }

        /// <summary>
        /// Gets or sets the left connector arc angle.
        /// </summary>
        /// <value>
        /// The left connector arc angle.
        /// </value>
        public Angle LeftConnectorArcAngle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether {CC2D43FA-BBC4-448A-9D0B-7B57ADF2655C[left connector neg angle].
        /// </summary>
        /// <value>
        /// 	<c>true</c> if [left connector neg angle]; otherwise, <c>false</c>.
        /// </value>
        public bool LeftConnectorNegAngle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether {CC2D43FA-BBC4-448A-9D0B-7B57ADF2655C[right connector neg angle].
        /// </summary>
        /// <value>
        /// 	<c>true</c> if [right connector neg angle]; otherwise, <c>false</c>.
        /// </value>
        public bool RightConnectorNegAngle { get; set; }


        /// <summary>
        /// Gets the left connector arc line.
        /// </summary>
        public FemmArcLine LeftConnectorArcLine
        {
            get { return new FemmArcLine(LeftConnectorPoint, InnerLeft, LeftConnectorArcAngle, LeftConnectorNegAngle); }
        }

        /// <summary>
        /// Gets the right connector arc line.
        /// </summary>
        public FemmArcLine RightConnectorArcLine
        {
            get { return new FemmArcLine(InnerRight, RightConnectorPoint, RightConnectorArcAngle, RightConnectorNegAngle); }
        }
        
        /// <summary>
        /// Gets the inner left.
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint InnerLeft
        {
            get { return LeftSharedPoint(SharedFemmRotor.Inner); }
        }

        /// <summary>
        /// Gets the inner right.
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint InnerRight
        {
            get { return RightSharedPoint(SharedFemmRotor.Inner); }
        }

        /// <summary>
        /// Gets the outer left.
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint OuterLeft
        {
            get { return LeftSharedPoint(SharedFemmRotor.Outer); }
        }

        /// <summary>
        /// Gets the outer right.
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint OuterRight
        {
            get { return RightSharedPoint(SharedFemmRotor.Outer); }
        }

        /// <summary>
        /// Gets the outer arc.
        /// </summary>
        /// <remarks></remarks>
        public Angle OuterArc
        {
            get { return Angle.Diff(OuterRight.PointVector.Direction, OuterLeft.PointVector.Direction); }
        }

        /// <summary>
        /// Moves the point.
        /// </summary>
        /// <param name="pointArc"> </param>
        /// <param name="newPoint">The new point.</param>
        /// <param name="motor"> </param>
        public override void MovePoint(FemmData pointArc, PointVector newPoint, Motor motor)
        {
            if (pointArc.IsConnect)
            {
                var point = (FemmPoint) pointArc;
                
                if (!Uniform)
                {
                    int indexLobe  = 0;
                    
                    for (int i = 0; i < motor.Rotor.Lobes.Length; i++)
                    {
                        if(motor.Rotor.Lobes[i] == this)
                            indexLobe = i;
                    }

                    var newPointVector = new PointVector(newPoint.Magnitude, point.PointVector.Direction);

                    if (RightConnectorPoint == point)
                        motor.Rotor.Lobes[(indexLobe + 1) % motor.Rotor.NumLobes].LeftConnectorPoint.PointVector =
                            newPointVector;
                        
                    else if(LeftConnectorPoint == point)
                    {
                        var index = indexLobe - 1;
                        if (index < 0)
                            index = motor.Rotor.NumLobes -1;

                        motor.Rotor.Lobes[index].RightConnectorPoint.PointVector = newPointVector;
                    }

                    point.PointVector = newPointVector;
                    return;
                }

                if (RightConnectorPoint == point || LeftConnectorPoint == point)
                {
                    RightConnectorPoint.PointVector = new PointVector(newPoint.Magnitude,
                                                                          RightConnectorPoint.PointVector.Direction);

                    LeftConnectorPoint.PointVector = new PointVector(newPoint.Magnitude,
                                                                         LeftConnectorPoint.PointVector.Direction);
                    return;
                }
            }
            
            pointArc.MovePoint(newPoint);

            var arc = pointArc as FemmArcLine;
            if (arc == null) return;

            UpdateArc(arc);
        }

        public override void UpdateArc(FemmArcLine arc)
        {
            if (arc.StartPoint == RightConnectorArcLine.StartPoint)
            {
                RightConnectorArcAngle = arc.ArcAngle;
                RightConnectorNegAngle = arc.NegAngle;
            }
            else if (arc.StartPoint == LeftConnectorArcLine.StartPoint)
            {
                LeftConnectorArcAngle = arc.ArcAngle;
                LeftConnectorNegAngle = arc.NegAngle;
            }
        }

        /// <summary>
        /// Sets the center theta.
        /// </summary>
        /// <param name="angle">The angle.</param>
        public void SetCenterTheta(Angle angle)
        {
            CenterTheta = angle;
        }

        /// <summary>
        /// Gets the left connector arch lines.
        /// </summary>
        public override sealed List<FemmArcLine> LeftConnectorArchLines
        {
            get { return new List<FemmArcLine> {LeftConnectorArcLine}; }
        }

        /// <summary>
        /// Gets the right connector arch lines.
        /// </summary>
        public override sealed List<FemmArcLine> RightConnectorArchLines
        {
            get { return new List<FemmArcLine>{RightConnectorArcLine}; }
        }

        /// <summary>
        /// Gets the left connector points.
        /// </summary>
        public override sealed List<FemmPoint> LeftConnectorPoints
        {
            get { return new List<FemmPoint> {LeftConnectorPoint}; }
        }

        /// <summary>
        /// Gets the right connector points.
        /// </summary>
        public override sealed List<FemmPoint> RightConnectorPoints
        {
            get { return new List<FemmPoint> {RightConnectorPoint}; }
        }

        /// <summary>
        /// Gets the connected path.
        /// </summary>
        public override GraphicsPath ConnectedPath
        {
            get
            {
                var path = new GraphicsPath();
                path.AddPath(LeftConnectorArcLine.Path, true);
                path.AddPath(GetOutLinePath(), true);
                path.AddPath(RightConnectorArcLine.Path, true);

                return path;
            }
        }

        /// <summary>
        /// Gets the mid arc line.
        /// </summary>
        public override FemmArcLine MidArcLine
        {
            get
            {
                return new FemmArcLine(OuterLeft, OuterRight,
                                       OuterRight.PointVector.Direction - OuterLeft.PointVector.Direction, true);
            }
        }

        /// <summary>
        /// Gets the mid arc line hidden.
        /// </summary>
        public override FemmArcLine MidArcLineHidden
        {
            get { return new FemmArcLine(InnerRight, InnerLeft); }
        }

        /// <summary>
        /// Makes the symmetric left connector.
        /// </summary>
        public override void MakeSymmetricRightConnector()
        {
            LeftConnectorPoint.MovePoint(new PointVector(RightConnectorPoint.PointVector.Magnitude,
                                                         LeftConnectorPoint.PointVector.Direction));

            LeftConnectorArcAngle = RightConnectorArcAngle;
            LeftConnectorNegAngle = RightConnectorNegAngle;
            
        }

        /// <summary>
        /// Makes the symmetric right connector.
        /// </summary>
        public override void MakeSymmetricLeftConnector()
        {
            RightConnectorPoint.MovePoint(new PointVector(LeftConnectorPoint.PointVector.Magnitude,
                                                         RightConnectorPoint.PointVector.Direction));

            RightConnectorNegAngle = LeftConnectorNegAngle;
            RightConnectorArcAngle = LeftConnectorArcAngle;
        }

        public override bool IsPointValid(FemmArcLine arcLine)
        {
            return true;
        }

        /// <summary>
        /// Copies the right connector data.
        /// </summary>
        /// <param name="other">The other.</param>
        public override void CopyRightConnectorData(SymmetricFemmObjectShared<SharedFemmRotor> other)
        {
            var otherLobe = (RotorLobe) other;

            otherLobe.RightConnectorPoint.MovePoint(new PointVector(RightConnectorPoint.PointVector.Magnitude,
                                                         otherLobe.RightConnectorPoint.PointVector.Direction));

            otherLobe.RightConnectorArcAngle = RightConnectorArcLine.ArcAngle;
            otherLobe.RightConnectorNegAngle = RightConnectorArcLine.NegAngle;
        }

        /// <summary>
        /// Copies the left connector data.
        /// </summary>
        /// <param name="other">The other.</param>
        public override void CopyLeftConnectorData(SymmetricFemmObjectShared<SharedFemmRotor> other)
        {
            var otherLobe = (RotorLobe) other;

            otherLobe.LeftConnectorPoint.MovePoint(new PointVector(LeftConnectorPoint.PointVector.Magnitude,
                                                         otherLobe.LeftConnectorPoint.PointVector.Direction));

            otherLobe.LeftConnectorArcAngle = LeftConnectorArcLine.ArcAngle;
            otherLobe.LeftConnectorNegAngle = LeftConnectorArcLine.NegAngle;
        }

        public override void CopyRightConnectorDataInvert(SymmetricFemmObjectShared<SharedFemmRotor> other)
        {
            CopyRightConnectorData(other);
        }

        public override void CopyLeftConnectorDataInvert(SymmetricFemmObjectShared<SharedFemmRotor> other)
        {
            CopyLeftConnectorData(other);
        }

        public override void DeletePoint(FemmPoint point)
        {
            if(RightPoints.Contains(point))
            {
                if(point == OuterRight || point == InnerRight)
                    return;

                var outPoint = OuterRight;
                var inPoint = InnerRight;
                
                RightPoints.Remove(point);
                rightSharedPoints[(int) SharedFemmRotor.Inner] = RightPoints.IndexOf(inPoint);
                rightSharedPoints[(int) SharedFemmRotor.Outer] = RightPoints.IndexOf(outPoint);
                
                foreach (var femmPoint in RightPoints)
                    femmPoint.IndexLocal = RightPoints.IndexOf(femmPoint);
                
                int start = -1;
                int end = -1;

                FemmPoint newStart = null;
                FemmPoint newEnd = null;

                int arcIndex = -1;

                for (int index = 0; index < RightArcLines.Count; index++)
                {
                    var arcLine = RightArcLines[index];
                    if (arcLine.StartPoint == point)
                    {
                        start = index;
                        newEnd = arcLine.EndPoint;

                        arcIndex = index;
                    }

                    if (arcLine.EndPoint == point)
                    {
                        end = index;
                        newStart = arcLine.StartPoint;
                    }
                }
                             
                RightArcLines.RemoveAt(end);
                RightArcLines.RemoveAt(start);

                RightArcLines.Insert(arcIndex, new FemmArcLine(newStart, newEnd));
            }

            if(LeftPoints.Contains(point))
            {
                if(point == OuterLeft || point == InnerLeft)
                    return;

                var outPoint = OuterLeft;
                var inPoint = InnerLeft;
                
                LeftPoints.Remove(point);
                leftSharedPoints[(int) SharedFemmRotor.Inner] = LeftPoints.IndexOf(inPoint);
                leftSharedPoints[(int) SharedFemmRotor.Outer] = LeftPoints.IndexOf(outPoint);
                
                foreach (var femmPoint in LeftPoints)
                    femmPoint.IndexLocal = LeftPoints.IndexOf(femmPoint);

                int start = -1;
                int end = -1;

                FemmPoint newStart = null;
                FemmPoint newEnd = null;

                int arcIndex = -1;

                for (int index = 0; index < LeftArcLines.Count; index++)
                {
                    var arcLine = LeftArcLines[index];
                    if (arcLine.StartPoint == point)
                    {
                        start = index;
                        newEnd = arcLine.EndPoint;
                    }

                    if (arcLine.EndPoint == point)
                    {
                        end = index;
                        newStart = arcLine.StartPoint;
                        arcIndex = index;
                    }
                }

                LeftArcLines.RemoveAt(start);
                LeftArcLines.RemoveAt(end);

                LeftArcLines.Insert(arcIndex, new FemmArcLine(newStart, newEnd));
            }
        }

        /// <summary>
        /// returns true if the angle is in between the tooth.
        /// </summary>
        /// <param name="angle">The angle.</param>
        /// <returns></returns>
        public bool ContainsAngle(Angle angle)
        {
            return (angle > OuterLeft.PointVector.Direction && angle < OuterRight.PointVector.Direction) ||
                   angle == OuterLeft.PointVector.Direction || angle == OuterRight.PointVector.Direction;
        }

        /// <summary>
        /// Initialize the shared points.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        private int[] initializeSharedPoints()
        {
            var side = new int[2];

            side[(int) SharedFemmRotor.Inner] = 0;
            side[(int) SharedFemmRotor.Outer] = 1;

            return side;
        }

        /// <summary>
        /// Initializes the side.
        /// </summary>
        /// <param name="outerArc">The outer arc.</param>
        /// <param name="innerArc">The inner arc.</param>
        /// <param name="outerRadius">The outer radius.</param>
        /// <param name="innerRadius">The inner radius.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        private List<FemmPoint> InitializeSide(Angle outerArc, Angle innerArc, double outerRadius, double innerRadius)
        {
            return new List<FemmPoint>
                {
                    new FemmPoint(new PointVector(innerRadius, CenterTheta + innerArc), 0),
                    new FemmPoint(new PointVector(outerRadius, CenterTheta + outerArc), 1)
                };
        }

        public override string Save()
        {
            var lobe = new StringBuilder();
            lobe.AppendLine(Uniform.ToString());
            lobe.Append(base.Save());
            lobe.AppendLine(LeftConnectorPoint.Save());
            lobe.AppendLine(LeftConnectorArcAngle.ToString());
            lobe.AppendLine(LeftConnectorNegAngle.ToString());
            lobe.AppendLine(RightConnectorPoint.Save());
            lobe.AppendLine(RightConnectorArcAngle.ToString());
            lobe.AppendLine(RightConnectorNegAngle.ToString());

            return lobe.ToString();
        }

        public override void Load(string[] motor, ref int index)
        {
            Uniform = bool.Parse(motor[index++]);
            base.Load(motor, ref index);

            LeftConnectorPoint = new FemmPoint(motor[index++]);
            LeftConnectorArcAngle = new Angle {AngleInDegrees = float.Parse(motor[index++])};
            LeftConnectorNegAngle = bool.Parse(motor[index++]);


            RightConnectorPoint = new FemmPoint(motor[index++]);
            RightConnectorArcAngle = new Angle {AngleInDegrees = float.Parse(motor[index++])};
            RightConnectorNegAngle = bool.Parse(motor[index++]);
        }
    }
}