using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;

namespace QuickMotorV2
{
    public enum SharedFemmStator
    {
        Outer = 0,
        Mid,
        Inner
    }

    public class StatorTooth : SymmetricFemmObjectShared<SharedFemmStator>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StatorTooth"/> class.
        /// </summary>
        /// <param name="outerArc">The outer arc.</param>
        /// <param name="innerArc">The inner arc.</param>
        /// <param name="middleArcIn">The middle arc in.</param>
        /// <param name="middleArcOut">The middle arc out.</param>
        /// <param name="centerTheta">The center theta.</param>
        /// <param name="outerRadius">The outer radius.</param>
        /// <param name="innerRadius">The inner radius.</param>
        /// <param name="middleRadius">The middle radius.</param>
        /// <param name="index">The index.</param>
        /// <remarks></remarks>
        public StatorTooth(Angle outerArc, Angle innerArc, Angle middleArcIn, Angle middleArcOut, Angle centerTheta,
                           double outerRadius, double innerRadius, double middleRadius, int index):base(index)
        {
            Index = index;
            CenterTheta = centerTheta;
            Uniform = true;

            leftSharedPoints = initializeSharedPoints();
            rightSharedPoints = initializeSharedPoints();

            LeftPoints = InitializeSide(-(outerArc/2), -(middleArcIn/2), -(middleArcOut/2), -(innerArc/2), outerRadius,
                                        middleRadius,
                                        innerRadius);

            RightPoints = InitializeSide(outerArc/2, middleArcIn/2, middleArcOut/2, innerArc/2, outerRadius,
                                         middleRadius,
                                         innerRadius);

            LeftArcLines = new List<FemmArcLine>();
            RightArcLines = new List<FemmArcLine>();

            LeftArcLines.Add(new FemmArcLine(OutLeft, LeftPoints[1]));
            RightArcLines.Add(new FemmArcLine(RightPoints[1], OutRight));
            LeftArcLines.Add(new FemmArcLine(LeftPoints[1], MidLeft, (middleArcOut - middleArcIn)/2));
            RightArcLines.Add(new FemmArcLine(MidRight, RightPoints[1], (middleArcOut - middleArcIn)/2));
            LeftArcLines.Add(new FemmArcLine(MidLeft, InLeft));
            RightArcLines.Add(new FemmArcLine(InRight, MidRight));
        }

        

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="StatorTooth"/> is uniform in shape with
        /// respect to the other stator teeth.
        /// </summary>
        /// <value>
        /// {D255958A-8513-4226-94B9-080D98F904A1  <c>true</c> if uniform; otherwise, <c>false</c>.
        /// </value>
        public bool Uniform { get; set; }

        /// <summary>
        /// Gets the inner left point
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint InLeft
        {
            get { return LeftSharedPoint(SharedFemmStator.Inner); }
        }

        /// <summary>
        /// Gets inner right point
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint InRight
        {
            get { return RightSharedPoint(SharedFemmStator.Inner); }
        }

        /// <summary>
        /// Gets middle left point of tooth (this point if shared
        /// by the winding area)
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint MidLeft
        {
            get { return LeftSharedPoint(SharedFemmStator.Mid); }
        }

        /// <summary>
        /// Gets middle right point of tooth (this point is shared
        /// by the winding area)
        /// </summary>
        public FemmPoint MidRight
        {
            get { return RightSharedPoint(SharedFemmStator.Mid); }
        }

        /// <summary>
        /// Gets the outer left point (this point is shared with
        /// the winding area)
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint OutLeft
        {
            get { return LeftSharedPoint(SharedFemmStator.Outer); }
        }

        /// <summary>
        /// Gets the outer right point (this point is shared with
        /// the winding area)
        /// </summary>
        /// <remarks></remarks>
        public FemmPoint OutRight
        {
            get { return RightSharedPoint(SharedFemmStator.Outer); }
        }

        /// <summary>
        /// Gets the left points path -- this points is shared with the winding.
        /// </summary>
        /// <remarks></remarks>
        public List<FemmArcLine> LeftSide
        {
            get
            {
                var arcLines = new List<FemmArcLine>();

                foreach (FemmArcLine leftArcLine in LeftArcLines)
                {
                    arcLines.Add(leftArcLine);

                    if (leftArcLine.EndPoint == MidLeft)
                        return arcLines;
                }

                throw new FemmDataMissing("Unable to find MidLeft point of statorTooth" + Index);
            }
        }

        /// <summary>
        /// Gets the right side points.
        /// </summary>
        /// <remarks></remarks>
        public List<FemmPoint> LeftSidePoints
        {
            get
            {
                var points = new List<FemmPoint>();

                foreach (FemmPoint leftPoint in LeftPoints)
                {
                    points.Add(leftPoint);

                    if (leftPoint == MidLeft)
                        return points;
                }

                throw new FemmDataMissing("Unable to find MidLeft point of StatorTooth" + Index);
            }
        }


        /// <summary>
        /// Gets the right points -- this points is shared by the winding area
        /// </summary>
        /// <remarks></remarks>
        public List<FemmArcLine> RightSide
        {
            get
            {
                var arcLines = new List<FemmArcLine>();

                for (int index = 0; index < RightArcLines.Count; index++)
                {
                    FemmArcLine rightArcLine = RightArcLines[index];
                    arcLines.Add(rightArcLine);

                    if (rightArcLine.StartPoint == MidRight)
                    {
                        arcLines.Reverse();
                        return arcLines;
                    }
                }

                throw new FemmDataMissing("Unable to find MidRight point of statorTooth" + Index);
            }
        }

        /// <summary>
        /// Gets the right side points.
        /// </summary>
        /// <remarks></remarks>
        public List<FemmPoint> RightSidePoints
        {
            get
            {
                var points = new List<FemmPoint>();

                foreach (FemmPoint rightPoint in RightPoints)
                {
                    points.Add(rightPoint);

                    if (rightPoint == MidRight)
                        return points;
                }

                throw new FemmDataMissing("Unable to find MidRight point of StatorTooth" + Index);
            }
        }

        /// <summary>
        /// Gets or sets the left winding.
        /// </summary>
        /// <value>
        /// The winding left.
        /// </value>
        public Winding WindingLeft { get; set; }

        /// <summary>
        /// Gets or sets the right winding.
        /// </summary>
        /// <value>
        /// The winding right.
        /// </value>
        public Winding WindingRight { get; set; }

        /// <summary>
        /// Gets the center vector.
        /// </summary>
        public override PointVector CenterVector
        {
            get { return (InRight.PointVector + InLeft.PointVector + OutRight.PointVector + OutLeft.PointVector)/4; }
        }

        /// <summary>
        /// Gets the left connector arch lines.
        /// </summary>
        public override List<FemmArcLine> LeftConnectorArchLines
        {
            get { return WindingLeft.FemmArcLines; }
        }

        /// <summary>
        /// Gets the right connector arch lines.
        /// </summary>
        public override List<FemmArcLine> RightConnectorArchLines
        {
            get { return WindingRight.FemmArcLines; }
        }

        /// <summary>
        /// Gets the left connector points.
        /// </summary>
        public override List<FemmPoint> LeftConnectorPoints
        {
            get { return WindingLeft.FemmPoints; }
        }

        /// <summary>
        /// Gets the right connector points.
        /// </summary>
        public override List<FemmPoint> RightConnectorPoints
        {
            get { return WindingRight.FemmPoints; }
        }

        /// <summary>
        /// Gets the connected path -- the path of the tooth and the adjacent winding areas
        /// </summary>
        public override GraphicsPath ConnectedPath
        {
            get
            {
                GraphicsPath path = GetOutLinePath();
                path.AddPath(WindingRight.OuterArcLine.Path, true);
                path.AddPath(WindingLeft.OuterArcLine.Path, true);
                path.AddPath(WindingLeft.InnerArcLine.Path, true);
                path.AddPath(WindingRight.InnerArcLine.Path, true);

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
                return new FemmArcLine(InLeft, InRight, InRight.PointVector.Direction - InLeft.PointVector.Direction,
                                       true);
            }
        }

        /// <summary>
        /// Gets the mid arc line hidden.
        /// </summary>
        public override FemmArcLine MidArcLineHidden
        {
            get { return new FemmArcLine(OutRight, OutLeft); }
        }

        /// <summary>
        /// Moves the point.
        /// </summary>
        /// <param name="pointArc">The point.</param>
        /// <param name="newPoint">The new point.</param>
        /// <param name="motor">The motor.</param>
        public override void MovePoint(FemmData pointArc, PointVector newPoint, Motor motor)
        {
            if (pointArc.IsConnect)
            {
                var point = (FemmPoint) pointArc;

                if (!Uniform)
                {
                    var newPointVector = new PointVector(newPoint.Magnitude, point.PointVector.Direction);

                    if (WindingRight.OuterPoint == point)
                        motor.Stator.Teeth[(Index + 1) % motor.Stator.NumTeeth].WindingLeft.OuterPoint.PointVector =
                            newPointVector;

                    else if (WindingRight.InnerPoint == point)
                        motor.Stator.Teeth[(Index + 1)%motor.Stator.NumTeeth].WindingLeft.InnerPoint.PointVector =
                            newPointVector;

                    else if(WindingLeft.OuterPoint == point)
                    {
                        var index = Index - 1;
                        if (index < 0)
                            index = motor.Stator.NumTeeth -1;

                        motor.Stator.Teeth[index].WindingRight.OuterPoint.PointVector = newPointVector;
                    }

                    else if (WindingLeft.InnerPoint == point)
                    {
                        var index = Index - 1;
                        if (index < 0)
                            index = motor.Stator.NumTeeth -1;

                        motor.Stator.Teeth[index].WindingRight.InnerPoint.PointVector = newPointVector;
                    }

                    point.PointVector = newPointVector;
                    return;
                }

                if (WindingRight.OuterPoint == point || WindingLeft.OuterPoint == point)
                {
                    WindingRight.OuterPoint.PointVector = new PointVector(newPoint.Magnitude,
                                                                          WindingRight.OuterPoint.PointVector.Direction);

                    WindingLeft.OuterPoint.PointVector = new PointVector(newPoint.Magnitude,
                                                                         WindingLeft.OuterPoint.PointVector.Direction);
                    return;
                }

                if (WindingRight.InnerPoint == point || WindingLeft.InnerPoint == point)
                {
                    WindingRight.InnerPoint.PointVector = new PointVector(newPoint.Magnitude,
                                                                          WindingRight.InnerPoint.PointVector.Direction);

                    WindingLeft.InnerPoint.PointVector = new PointVector(newPoint.Magnitude,
                                                                         WindingLeft.InnerPoint.PointVector.Direction);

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
            if (arc.StartPoint == WindingRight.OuterArcLine.StartPoint)
            {
                WindingRight.OuterArcLineAngle = arc.ArcAngle;
                WindingRight.OuterArcNegAngle = arc.NegAngle;
            }
            else if (arc.StartPoint == WindingLeft.OuterArcLine.StartPoint)
            {
                WindingLeft.OuterArcLineAngle = arc.ArcAngle;
                WindingLeft.OuterArcNegAngle = arc.NegAngle;
            }

            else if (arc.StartPoint == WindingRight.InnerArcLine.StartPoint)
            {
                WindingRight.InnerArcLineAngle = arc.ArcAngle;
                WindingRight.InnerArcNegAngle = arc.NegAngle;
            }

            else if (arc.StartPoint == WindingLeft.InnerArcLine.StartPoint)
            {
                WindingLeft.InnerArcLineAngle = arc.ArcAngle;
                WindingLeft.InnerArcNegAngle = arc.NegAngle;
            }
        }

        public override string Save()
        {
            var tooth = new StringBuilder();
            
            tooth.AppendLine(Uniform.ToString());
            tooth.Append(base.Save());

            return tooth.ToString();
        }

        public override void Load(string[] motor, ref int index)
        {
            Uniform = bool.Parse(motor[index++]);
            base.Load(motor, ref index);
        }

        /// <summary>
        /// Makes the right winding area arcs symmetric to the left side.
        /// </summary>
        public override void MakeSymmetricLeftConnector()
        {
            WindingRight.OuterPoint.MovePoint(new PointVector(WindingLeft.OuterPoint.PointVector.Magnitude,
                                                              WindingRight.OuterPoint.PointVector.Direction));
            
            WindingRight.OuterArcLineAngle = WindingLeft.OuterArcLineAngle;
            WindingRight.OuterArcNegAngle = WindingLeft.OuterArcNegAngle;
            WindingRight.InnerArcLineAngle = WindingLeft.InnerArcLineAngle;
            WindingRight.InnerArcNegAngle = WindingLeft.InnerArcNegAngle;
        }

        /// <summary>
        /// Makes the left winding area arcs symmetric to the right side.
        /// </summary>
        public override void MakeSymmetricRightConnector()
        {
            WindingLeft.OuterPoint.MovePoint(new PointVector(WindingRight.OuterPoint.PointVector.Magnitude,
                                                              WindingLeft.OuterPoint.PointVector.Direction));

            WindingLeft.OuterArcLineAngle = WindingRight.OuterArcLineAngle;
            WindingLeft.OuterArcNegAngle = WindingRight.OuterArcNegAngle;
            WindingLeft.InnerArcLineAngle = WindingRight.InnerArcLineAngle;
            WindingLeft.InnerArcNegAngle = WindingRight.InnerArcNegAngle;
        }

        public override bool IsPointValid(FemmArcLine arc)
        {
            return arc.StartPoint == WindingRight.OuterArcLine.StartPoint ||
                   arc.StartPoint == WindingLeft.OuterArcLine.StartPoint ||
                   arc.StartPoint == WindingRight.InnerArcLine.StartPoint ||
                   arc.StartPoint == WindingLeft.InnerArcLine.StartPoint;
        }

        /// <summary>
        /// Copies the right connector data from other
        /// </summary>
        /// <param name="other">The other.</param>
        public override void CopyRightConnectorData(SymmetricFemmObjectShared<SharedFemmStator> other)
        {
            ((StatorTooth) other).WindingRight.CopyFemmDataFrom(WindingRight);
        }

        /// <summary>
        /// Copies the left connector data from other
        /// </summary>
        /// <param name="other">The other.</param>
        public override void CopyLeftConnectorData(SymmetricFemmObjectShared<SharedFemmStator> other)
        {
            ((StatorTooth) other).WindingLeft.CopyFemmDataFrom(WindingLeft);
        }

        public override void CopyRightConnectorDataInvert(SymmetricFemmObjectShared<SharedFemmStator> other)
        {
            ((StatorTooth) other).WindingLeft.CopyFemmDataFrom(WindingRight);
        }

        public override void CopyLeftConnectorDataInvert(SymmetricFemmObjectShared<SharedFemmStator> other)
        {
            ((StatorTooth) other).WindingRight.CopyFemmDataFrom(WindingLeft);
        }

        /// <summary>
        /// Deletes the point.
        /// </summary>
        /// <param name="point">The point.</param>
        public override void DeletePoint(FemmPoint point)
        {
            if(RightPoints.Contains(point))
            {
                if(point == OutRight || point == InRight)
                    return;

                var outPoint = OutRight;
                var inPoint = InRight;
                var midPoint = MidRight;
                
                RightPoints.Remove(point);
                rightSharedPoints[(int) SharedFemmStator.Inner] = RightPoints.IndexOf(inPoint);
                rightSharedPoints[(int) SharedFemmStator.Outer] = RightPoints.IndexOf(outPoint);

                if(point == midPoint)
                    rightSharedPoints[(int) SharedFemmStator.Mid] = RightPoints.IndexOf(inPoint);
                else
                    rightSharedPoints[(int) SharedFemmStator.Mid] = RightPoints.IndexOf(midPoint);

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
                if(point == OutLeft || point == InLeft)
                    return;

                var outPoint = OutLeft;
                var inPoint = InLeft;
                var midPoint = MidLeft;
                
                LeftPoints.Remove(point);
                leftSharedPoints[(int) SharedFemmStator.Inner] = LeftPoints.IndexOf(inPoint);
                leftSharedPoints[(int) SharedFemmStator.Outer] = LeftPoints.IndexOf(outPoint);

                if(point == midPoint)
                    leftSharedPoints[(int) SharedFemmStator.Mid] = LeftPoints.IndexOf(inPoint);
                else
                    leftSharedPoints[(int) SharedFemmStator.Mid] = LeftPoints.IndexOf(midPoint);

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
            return (angle > InLeft.PointVector.Direction && angle < InRight.PointVector.Direction) ||
                   angle == InLeft.PointVector.Direction || angle == InRight.PointVector.Direction;
        }

        /// <summary>
        /// Percent of the tooth that is covered.
        /// </summary>
        /// <param name="lobes"></param>
        /// <returns></returns>
        public double PercentCovered(RotorLobe[] lobes)
        {
            return lobes.Sum(rotorLobe => IntersectLobe(rotorLobe));
        }

        /// <summary>
        /// Initialize the shared points.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        private int[] initializeSharedPoints()
        {
            var side = new int[3];

            side[(int) SharedFemmStator.Outer] = 0;
            side[(int) SharedFemmStator.Mid] = 2;
            side[(int) SharedFemmStator.Inner] = 3;

            return side;
        }

        /// <summary>
        /// Initializes the side.
        /// </summary>
        /// <param name="outerArc">The outer arc.</param>
        /// <param name="midInArc">The mid in arc.</param>
        /// <param name="midOutArc">The mid out arc.</param>
        /// <param name="innerArc">The inner arc.</param>
        /// <param name="outerRadius">The outer radius.</param>
        /// <param name="midRadius">The mid radius.</param>
        /// <param name="innerRadius">The inner radius.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        private List<FemmPoint> InitializeSide(Angle outerArc, Angle midInArc, Angle midOutArc, Angle innerArc,
                                               double outerRadius,
                                               double midRadius, double innerRadius)
        {
            return new List<FemmPoint>
                       {
                           new FemmPoint(new PointVector(outerRadius, CenterTheta + outerArc), 0),
                           new FemmPoint(new PointVector(midRadius, CenterTheta + midInArc), 1),
                           new FemmPoint(new PointVector(midRadius, CenterTheta + midOutArc), 2),
                           new FemmPoint(new PointVector(innerRadius, CenterTheta + innerArc), 3)
                       };
        }

        /// <summary>
        /// Determines how much of the tooth intersects the lobe.
        /// </summary>
        /// <param name="lobe">The lobe.</param>
        /// <returns></returns>
        private double IntersectLobe(RotorLobe lobe)
        {
            double sign = 1;

            if (CenterTheta < lobe.CenterTheta)
                sign = -1;

            double innerAngle = MidArcLine.ArcAngle.AngleInRadians;
            Angle leftEdge = InLeft.PointVector.Direction;
            Angle rightEdge = InLeft.PointVector.Direction;

            if (lobe.ContainsAngle(InLeft.PointVector.Direction))
                return Math.Min(Angle.Diff(leftEdge, lobe.OuterRight.PointVector.Direction).AngleInRadians, innerAngle)/
                       innerAngle*sign;

            if (lobe.ContainsAngle(rightEdge))
                return Math.Min(Angle.Diff(rightEdge, lobe.OuterLeft.PointVector.Direction).AngleInRadians, innerAngle)/
                       innerAngle*sign;

            if (lobe.ContainsAngle(CenterTheta))
                return Math.Min(1, lobe.OuterArc.AngleInRadians/innerAngle)*sign;

            if (ContainsAngle(lobe.CenterTheta))
                return lobe.OuterArc.AngleInRadians/innerAngle*sign;

            return 0;
        }
    }
}