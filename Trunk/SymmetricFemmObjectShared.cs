using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;

namespace QuickMotorV2
{
    public abstract class SymmetricFemmObjectShared<T> : FemmObjectShared<T>
    {
        /// <summary>
        /// Gets or sets the index of the tooth
        /// </summary>
        /// <value>
        /// The index.
        /// </value>
        public int Index { get; set; }
        
        /// <summary>
        /// Array of indexes to points that are shared by the left
        /// side of this object and another object
        /// </summary>
        protected int[] leftSharedPoints;

        /// <summary>
        /// Array of indexes to points that are shared by the right
        /// side of this object and another object
        /// </summary>
        protected int[] rightSharedPoints;

        /// <summary>
        /// Initializes a new instance of the <see>
        /// 		<cref>SymmetricFemmObjectSharedShared{T}</cref>
        /// 	</see> class.
        /// </summary>
        protected SymmetricFemmObjectShared(int index)
        {
            if (!typeof (T).IsEnum)
                throw new ArgumentException("Generic type must be an Enum");

            LeftPoints = new List<FemmPoint>();
            LeftArcLines = new List<FemmArcLine>();
            RightArcLines = new List<FemmArcLine>();
            LeftArcLines = new List<FemmArcLine>();
            Index = index;
        }

        /// <summary>
        /// Moves the point.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <param name="newPoint">The new point.</param>
        /// <param name="motor">The motor </param>
        public abstract void MovePoint(FemmData point, PointVector newPoint, Motor motor);

        public abstract void UpdateArc(FemmArcLine arc);

        /// <summary>
        /// Gets or sets the left arc lines.
        /// </summary>
        /// <value>The left arc lines.</value>
        /// <remarks></remarks>
        public List<FemmArcLine> LeftArcLines { get; protected set; }

        /// <summary>
        /// Gets the left connector arch lines.
        /// </summary>
        public abstract List<FemmArcLine> LeftConnectorArchLines { get; }

        /// <summary>
        /// Gets the right connector arch lines.
        /// </summary>
        public abstract List<FemmArcLine> RightConnectorArchLines { get; }

        /// <summary>
        /// Gets the left connector points.
        /// </summary>
        public abstract List<FemmPoint> LeftConnectorPoints { get; }

        /// <summary>
        /// Gets or sets the right connector points.
        /// </summary>
        /// <value>
        /// The right connector points.
        /// </value>
        public abstract List<FemmPoint> RightConnectorPoints { get; }

        /// <summary>
        /// Gets the left connector data.
        /// </summary>
        public List<FemmData> LeftConnectorData
        {
            get
            { 
                var data = new List<FemmData>();
                data.AddRange(LeftConnectorPoints);
                data.AddRange(LeftConnectorArchLines);

                return data;
            }
        }

        /// <summary>
        /// Gets the Right connector data.
        /// </summary>
        public List<FemmData> RightConnectorData
        {
            get
            {
                var data = new List<FemmData>();
                data.AddRange(RightConnectorPoints);
                data.AddRange(RightConnectorArchLines);

                return data;
            }
        }

        /// <summary>
        /// Gets the connected path.
        /// </summary>
        public abstract GraphicsPath ConnectedPath { get; }

        /// <summary>
        /// Gets or sets the left points.
        /// </summary>
        /// <value>The left points.</value>
        /// <remarks></remarks>
        public List<FemmPoint> LeftPoints { get; protected set; }
        
        /// <summary>
        /// Gets or sets the right arc lines.
        /// </summary>
        /// <value>The right arc lines.</value>
        /// <remarks></remarks>
        public List<FemmArcLine> RightArcLines { get; protected set; }

        /// <summary>
        /// Gets or sets the right points.
        /// </summary>
        /// <value>The right points.</value>
        /// <remarks></remarks>
        public List<FemmPoint> RightPoints { get; protected set; }
        
        /// <summary>
        /// Gets or sets the middle arc line -- this connects the
        /// two halves
        /// </summary>
        /// <value>The outer arc line.</value>
        /// <remarks></remarks>
        public abstract FemmArcLine MidArcLine { get; }

        /// <summary>
        /// Gets or sets the center theta.
        /// </summary>
        /// <value>The center theta.</value>
        /// <remarks></remarks>
        public Angle CenterTheta { get; protected set; }

        /// <summary>
        /// Gets or sets the hidden middle arc line-- this
        /// arc line is used to draw the full path of the 
        /// FEMM object, but will be hidden from the outline
        /// </summary>
        /// <value>The inner arc line.</value>
        /// <remarks></remarks>
        public abstract FemmArcLine MidArcLineHidden { get; }
        
        /// <summary>
        /// Gets the femm points.
        /// </summary>
        /// <remarks></remarks>
        public override List<FemmPoint> FemmPoints
        {
            get
            {
                var points = new List<FemmPoint>();

                points.AddRange(LeftPoints);
                points.AddRange(RightPoints);

                return points;
            }
        }

        /// <summary>
        /// Gets the femm arc lines -- the lines/arcs will be in clockwise order
        /// around the object
        /// </summary>
        /// <remarks></remarks>
        public override List<FemmArcLine> FemmArcLines
        {
            get
            {
                var arcLines = new List<FemmArcLine>();

                arcLines.AddRange(LeftArcLines);

                arcLines.Add(MidArcLine);

                RightArcLines.Reverse();
                arcLines.AddRange(RightArcLines);
                RightArcLines.Reverse();

                return arcLines;
            }
        }

        /// <summary>
        /// Gets the specified left shared point
        /// </summary>
        /// <param name="pointEnum">The point enum.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public FemmPoint LeftSharedPoint(T pointEnum)
        {
            int index = leftSharedPoints[Convert.ToInt32(pointEnum)];

            return LeftPoints[index];
        }

        /// <summary>
        /// Gets the specified right shared point.
        /// </summary>
        /// <param name="pointEnum">The point enum.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public FemmPoint RightSharedPoint(T pointEnum)
        {
            int index = rightSharedPoints[Convert.ToInt32(pointEnum)];

            return RightPoints[index];
        }
        
        /// <summary>
        /// Deprecated use LeftSharedPoint or RightSharedPoint
        /// </summary>
        /// <param name="pointFemm">The point femm.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public override FemmPoint SharedPoint(T pointFemm)
        {
            throw new Exception("Deprecated method -- use LeftSharedPoint or RightSharedPoint");
        }

        /// <summary>
        /// Adds the angle to all FemmData, and the center angle
        /// </summary>
        /// <param name="angle">The angle.</param>
        public override void AddAngle(Angle angle)
        {
            foreach (FemmPoint item in FemmPoints)
                item.AddAngle(angle);

            CenterTheta += angle;
        }

        /// <summary>
        /// Gets the full closed path of the object include the hidden middle arc
        /// </summary>
        /// <returns></returns>
        public GraphicsPath GetPath()
        {
            GraphicsPath tooth = GetOutLinePath();
            tooth.AddPath(MidArcLineHidden.Path, true);

            return tooth;
        }

        /// <summary>
        /// Makes the symmetric left connector.
        /// </summary>
        public abstract void MakeSymmetricLeftConnector();

        /// <summary>
        /// Makes the symmetric right connector.
        /// </summary>
        public abstract void MakeSymmetricRightConnector();

        /// <summary>
        /// Makes the right points symmetric with the left.
        /// </summary>
        /// <remarks></remarks>
        public virtual void MakeSymmetricLeft()
        {
            RightPoints.Clear();
            RightArcLines.Clear();

            for (var i = 0; i < LeftPoints.Count; i++)
                RightPoints.Add(new FemmPoint(LeftPoints[i].SymmetricPoint(CenterTheta), i));

            foreach (var arcLine in LeftArcLines)
            {
                RightArcLines.Add(new FemmArcLine(RightPoints[arcLine.EndPoint.IndexLocal],
                                                  RightPoints[arcLine.StartPoint.IndexLocal], arcLine.ArcAngle,
                                                  arcLine.NegAngle));
            }

            for (var index = 0; index < leftSharedPoints.Length; index++)
                rightSharedPoints[index] = leftSharedPoints[index]; 

            MakeSymmetricLeftConnector();
        }

        /// <summary>
        /// Makes the left points symmetric to the right.
        /// </summary>
        /// <remarks></remarks>
        public virtual void MakeSymmetricRight()
        {
            LeftPoints.Clear();
            LeftArcLines.Clear();

            for (int i = 0; i < RightPoints.Count; i++)
                LeftPoints.Add(new FemmPoint(RightPoints[i].SymmetricPoint(CenterTheta), i));

            foreach (FemmArcLine arcLine in RightArcLines)
            {
                LeftArcLines.Add(new FemmArcLine(LeftPoints[arcLine.EndPoint.IndexLocal],
                                                 LeftPoints[arcLine.StartPoint.IndexLocal], arcLine.ArcAngle,
                                                 arcLine.NegAngle));
            }

            for (int index = 0; index < leftSharedPoints.Length; index++)
                leftSharedPoints[index] = rightSharedPoints[index];

            MakeSymmetricRightConnector();
        }

        /// <summary>
        /// Copies the femm data -- also copies the center theta
        /// </summary>
        /// <param name="other">The other.</param>
        public virtual void CopyFemmData(SymmetricFemmObjectShared<T> other)
        {
            other.LeftPoints.Clear();
            other.LeftArcLines.Clear();
            other.leftSharedPoints = new int[leftSharedPoints.Count()];

            other.RightPoints.Clear();
            other.RightArcLines.Clear();
            other.rightSharedPoints = new int[rightSharedPoints.Count()];

            other.LeftPoints.AddRange(LeftPoints.Select(femmPoint => (FemmPoint) femmPoint.Clone()));
            other.RightPoints.AddRange(RightPoints.Select(femmPoint => (FemmPoint) femmPoint.Clone()));

            other.LeftArcLines.AddRange(LeftArcLines.Select(femmArcLines => (FemmArcLine) femmArcLines.Clone()));
            other.RightArcLines.AddRange(RightArcLines.Select(femmArcLines => (FemmArcLine) femmArcLines.Clone()));

            for (int i = 0; i < LeftArcLines.Count; i++)
            {
                other.LeftArcLines[i].StartPoint = other.LeftPoints[LeftArcLines[i].StartPoint.IndexLocal];
                other.LeftArcLines[i].EndPoint = other.LeftPoints[LeftArcLines[i].EndPoint.IndexLocal];
            }

            for (int i = 0; i < RightArcLines.Count; i++)
            {
                other.RightArcLines[i].StartPoint = other.RightPoints[RightArcLines[i].StartPoint.IndexLocal];
                other.RightArcLines[i].EndPoint = other.RightPoints[RightArcLines[i].EndPoint.IndexLocal];
            }

            for (int i = 0; i < leftSharedPoints.Count(); i++)
                other.leftSharedPoints[i] = leftSharedPoints[i];


            for (int i = 0; i < rightSharedPoints.Count(); i++)
                other.rightSharedPoints[i] = rightSharedPoints[i];

            other.CenterTheta = CenterTheta;
        }

         /// <summary>
        /// Copies the mirror image femm data -- also copies the center theta
        /// </summary>
        /// <param name="other">The other.</param>
        public void CopyFemmDataInvert(SymmetricFemmObjectShared<T> other)
        {
            other.LeftPoints.Clear();
            other.LeftArcLines.Clear();
            other.leftSharedPoints = new int[rightSharedPoints.Count()];

            other.RightPoints.Clear();
            other.RightArcLines.Clear();
            other.rightSharedPoints = new int[leftSharedPoints.Count()];

             foreach (var point in RightPoints)
             {
                 var clone = (FemmPoint)point.Clone();
                 clone.AddAngle(-(clone.PointVector.Direction - CenterTheta)*2);

                 other.LeftPoints.Add(clone);
             }

             foreach (var point in LeftPoints)
             {
                 var clone = (FemmPoint)point.Clone();
                 clone.AddAngle(-(clone.PointVector.Direction - CenterTheta)*2);

                 other.RightPoints.Add(clone);
             }

            other.LeftArcLines.AddRange(RightArcLines.Select(femmArcLines => (FemmArcLine) femmArcLines.Clone()));
            other.RightArcLines.AddRange(LeftArcLines.Select(femmArcLines => (FemmArcLine) femmArcLines.Clone()));

            for (int i = 0; i < RightArcLines.Count; i++)
            {
                other.LeftArcLines[i].StartPoint = other.LeftPoints[RightArcLines[i].EndPoint.IndexLocal];
                other.LeftArcLines[i].EndPoint = other.LeftPoints[RightArcLines[i].StartPoint.IndexLocal];
            }

            for (int i = 0; i < LeftArcLines.Count; i++)
            {
                other.RightArcLines[i].StartPoint = other.RightPoints[LeftArcLines[i].EndPoint.IndexLocal];
                other.RightArcLines[i].EndPoint = other.RightPoints[LeftArcLines[i].StartPoint.IndexLocal];
            }

            for (int i = 0; i < leftSharedPoints.Count(); i++)
                other.leftSharedPoints[i] = rightSharedPoints[i];


            for (int i = 0; i < rightSharedPoints.Count(); i++)
                other.rightSharedPoints[i] = leftSharedPoints[i];

            other.CenterTheta = CenterTheta;
        }

        public abstract bool IsPointValid(FemmArcLine arcLine);

        /// <summary>
        /// Copies the right connector data to other.
        /// </summary>
        /// <param name="other">The other.</param>
        public abstract void CopyRightConnectorData(SymmetricFemmObjectShared<T> other);

        /// <summary>
        /// Copies the left connector data to other.
        /// </summary>
        /// <param name="other">The other.</param>
        public abstract void CopyLeftConnectorData(SymmetricFemmObjectShared<T> other);
        
        /// <summary>
        /// Copies the right connector data to other's left.
        /// </summary>
        /// <param name="other">The other.</param>
        public abstract void CopyRightConnectorDataInvert(SymmetricFemmObjectShared<T> other);

        /// <summary>
        /// Copies the left connector data to other's right.
        /// </summary>
        /// <param name="other">The other.</param>
        public abstract void CopyLeftConnectorDataInvert(SymmetricFemmObjectShared<T> other);

        /// <summary>
        /// Deletes the point.
        /// </summary>
        /// <param name="point">The point.</param>
        public abstract void DeletePoint(FemmPoint point);

        public virtual void Load(string[] motor, ref int index)
        {
            int num = int.Parse(motor[index++]);

            LeftPoints = new List<FemmPoint>();
            for (int i = 0; i < num; i++)
                LeftPoints.Add(new FemmPoint(motor[index++]));
            
            num = int.Parse(motor[index++]);

            RightPoints = new List<FemmPoint>();
            for (int i = 0; i < num; i++)
                RightPoints.Add(new FemmPoint(motor[index++]));
            
            num = int.Parse(motor[index++]);

            LeftArcLines = new List<FemmArcLine>();
            for (int i = 0; i < num; i++)
            {
                int start, end;
                LeftArcLines.Add(new FemmArcLine(motor[index++], out start, out end));

                LeftArcLines[i].StartPoint = LeftPoints[start];
                LeftArcLines[i].EndPoint = LeftPoints[end];
            }

            num = int.Parse(motor[index++]);

            RightArcLines = new List<FemmArcLine>();
            for (int i = 0; i < num; i++)
            {
                int start, end;
                RightArcLines.Add(new FemmArcLine(motor[index++], out start, out end));

                RightArcLines[i].StartPoint = RightPoints[start];
                RightArcLines[i].EndPoint = RightPoints[end];
            }

            leftSharedPoints = new int[int.Parse(motor[index++])];
            for (int i = 0; i < leftSharedPoints.Count(); i++)
                leftSharedPoints[i] = int.Parse(motor[index++]);

            rightSharedPoints = new int[int.Parse(motor[index++])];
            for (int i = 0; i < rightSharedPoints.Count(); i++)
                rightSharedPoints[i] = int.Parse(motor[index++]);

            CenterTheta = new Angle {AngleInDegrees = float.Parse(motor[index++])};
        }
        
        public virtual string Save()
        {
            var obj = new StringBuilder();
            
            obj.AppendLine(LeftPoints.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var femmPoint in LeftPoints)
                obj.AppendLine(femmPoint.Save());

            obj.AppendLine(RightPoints.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var rightPoint in RightPoints)
                obj.AppendLine(rightPoint.Save());

            obj.AppendLine(LeftArcLines.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var arcLine in LeftArcLines)
                obj.AppendLine(arcLine.Save());

            obj.AppendLine(RightArcLines.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var arcLine in RightArcLines)
                obj.AppendLine(arcLine.Save());

            obj.AppendLine(leftSharedPoints.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var arcLine in leftSharedPoints)
                obj.AppendLine(arcLine.ToString(CultureInfo.InvariantCulture));

            obj.AppendLine(rightSharedPoints.Length.ToString(CultureInfo.InvariantCulture));
            foreach (var arcLine in rightSharedPoints)
                obj.AppendLine(arcLine.ToString(CultureInfo.InvariantCulture));

            obj.AppendLine(CenterTheta.ToString());
            
            return obj.ToString();
        }

    }
}