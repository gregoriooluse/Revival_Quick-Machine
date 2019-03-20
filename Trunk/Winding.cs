using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;

namespace QuickMotorV2
{
    public abstract class Winding : FemmObject, ICloneable
    {
        /// <summary>
        /// Angle from the inner tooth point to the inner winding
        /// point
        /// </summary>
        protected Angle innerArc;

        /// <summary>
        /// Number of turns
        /// </summary>
        protected int numTurns;

        /// <summary>
        /// Angle from outer tooth point to outer winding point
        /// </summary>
        protected Angle outerArc;

        /// <summary>
        /// Percent of area filled
        /// </summary>
        protected double percentFilled;

        /// <summary>
        /// Phase of Winding
        /// </summary>
        protected Phase phase;

        /// <summary>
        /// Width of wire.
        /// </summary>
        protected double wireWidth;

        /// <summary>
        /// Initializes a new instance of the <see cref="Winding"/> class.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="percentFilled">The percent filled.</param>
        /// <param name="wireWidth">Width of the wire.</param>
        /// <param name="tooth">The tooth.</param>
        /// <param name="material">The material.</param>
        /// <param name="mesh">The mesh.</param>
        protected Winding(int index, double percentFilled, double wireWidth, StatorTooth tooth,
                          FemmMaterial material, double mesh)
        {
            Index = index;
            this.percentFilled = percentFilled;
            this.wireWidth = wireWidth;
            IsUniform = true;
            Tooth = tooth;

            Mesh = mesh;
            Material = material;

            Direction = WindingDirection.In;
        }

        /// <summary>
        /// Gets the center arc.
        /// </summary>
        public FemmArcLine CenterLine
        {
            get { return new FemmArcLine(InnerPoint, OuterPoint); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether {CC2D43FA-BBC4-448A-9D0B-7B57ADF2655C[neg angle].
        /// </summary>
        /// <value>
        /// {D255958A-8513-4226-94B9-080D98F904A1  <c>true</c> if [neg angle]; otherwise, <c>false</c>.
        /// </value>
        public bool OuterArcNegAngle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether {CC2D43FA-BBC4-448A-9D0B-7B57ADF2655C[inner arc neg angle].
        /// </summary>
        /// <value>
        /// {D255958A-8513-4226-94B9-080D98F904A1  <c>true</c> if [inner arc neg angle]; otherwise, <c>false</c>.
        /// </value>
        public bool InnerArcNegAngle { get; set; }

        /// <summary>
        /// Gets the outer arc line.
        /// </summary>
        public abstract FemmArcLine OuterArcLine { get; }

        /// <summary>
        /// Gets the inner arc line.
        /// </summary>
        public abstract FemmArcLine InnerArcLine { get; }

        /// <summary>
        /// Gets or sets the arc angle of the outer arcline
        /// </summary>
        /// <value>
        /// The outer arc line angle.
        /// </value>
        public Angle OuterArcLineAngle { get; set; }

        /// <summary>
        /// Gets or sets the arc angle of the inner arcline
        /// </summary>
        /// <value>
        /// The inner arc line angle.
        /// </value>
        public Angle InnerArcLineAngle { get; set; }

        /// <summary>
        /// Area of the winding area -- this is approximated by a
        /// Monte Carlo simulation
        /// </summary>
        public double Area { get; set; }

        /// <summary>
        /// Gets a value indicating if numTurns is calculated automatically or not
        /// </summary>
        /// <remarks></remarks>
        public bool IsNumTurnsAuto { get; protected set; }

        /// <summary>
        /// Gets or sets the tooth.
        /// </summary>
        /// <value>
        /// The tooth.
        /// </value>
        public StatorTooth Tooth { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is uniform.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is uniform; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniform { get; set; }

        /// <summary>
        /// Gets the path.
        /// </summary>
        public abstract GraphicsPath Path { get; }

        /// <summary>
        /// Gets or sets the outer point -- this point is shared by the
        /// left and right winding areas of two adjacent teeth
        /// </summary>
        /// <value>
        /// The outer point.
        /// </value>
        public FemmPoint OuterPoint { get; set; }

        /// <summary>
        /// Gets or sets the inner point -- this point is shared by the
        /// left and right winding areas of two adjacent teeth
        /// </summary>
        /// <value>
        /// The inner point.
        /// </value>
        public FemmPoint InnerPoint { get; set; }

        /// <summary>
        /// Gets the femm block.
        /// </summary>
        public FemmBlock FemmBlock
        {
            get
            {
                int sign = 1;

                if (Direction == WindingDirection.In)
                    sign = -1;

                int cirIndex = 0;

                if (phase != null)
                    cirIndex = phase.Index + 1;

                var block = new FemmBlock(CenterVector.Point, Material, Mesh, FemmGroup.Windings)
                                {Circuit = cirIndex, Turns = NumTurns*sign, MeshSize = Mesh};
                return block;
            }
        }

        /// <summary>
        /// Gets or sets the phase.
        /// </summary>
        /// <value>
        /// The phase.
        /// </value>
        public Phase Phase
        {
            get { return phase; }
            set
            {
                if (phase == value)
                    return;

                if (phase != null)
                    phase.RemoveWinding(this);

                phase = value;

                if (phase == null)
                    return;

                phase.AddWinding(this);
            }
        }

        /// <summary>
        /// Gets or sets the num turns (use if winding area is uniform).
        /// </summary>
        /// <value>
        /// The num turns.
        /// </value>
        public int NumTurns
        {
            set
            {
                if (!IsUniform)
                    return;

                if (value == 0)
                {
                    numTurns = (int) (GetAreaStd()*(PercentSlotFill/100)/((WireWidth/1000)*2.54));
                    IsNumTurnsAuto = true;
                }

                else
                {
                    numTurns = value;
                    IsNumTurnsAuto = false;
                }
            }

            get { return numTurns; }
        }

        /// <summary>
        /// Gets or sets the num turns non uniform.
        /// </summary>
        /// <value>
        /// The num turns non uniform.
        /// </value>
        public int NumTurnsNonUniform
        {
            set
            {
                if (value == 0)
                {
                    numTurns = (int) (Area*(PercentSlotFill/100)/((WireWidth/1000)*2.54));
                    IsNumTurnsAuto = true;
                }

                else
                {
                    numTurns = value;
                    IsNumTurnsAuto = false;
                }
            }

            get { return numTurns; }
        }

        /// <summary>
        /// Gets or sets the width of the wire.
        /// </summary>
        /// <value>
        /// The width of the wire.
        /// </value>
        public double WireWidth
        {
            get { return wireWidth; }
            set
            {
                if (IsUniform)
                    wireWidth = value;
            }
        }

        /// <summary>
        /// Gets or sets the wire width non uniform.
        /// </summary>
        /// <value>
        /// The wire width non uniform.
        /// </value>
        public double WireWidthNonUniform
        {
            get { return wireWidth; }
            set { wireWidth = value; }
        }

        /// <summary>
        /// Gets or sets the percent filled.
        /// </summary>
        /// <value>
        /// The percent filled.
        /// </value>
        public double PercentSlotFill
        {
            get { return percentFilled; }
            set
            {
                if (IsUniform)
                    percentFilled = value;
            }
        }

        /// <summary>
        /// Gets or sets the percent slot fill non uniform.
        /// </summary>
        /// <value>
        /// The percent slot fill non uniform.
        /// </value>
        public double PercentSlotFillNonUniform
        {
            get { return percentFilled; }
            set { percentFilled = value; }
        }

        /// <summary>
        /// Gets or sets the direction.
        /// </summary>
        /// <value>
        /// The direction.
        /// </value>
        public WindingDirection Direction { get; set; }

        /// <summary>
        /// Gets the index.
        /// </summary>
        public int Index { get; protected set; }

        /// <summary>
        /// Gets or sets the mesh.
        /// </summary>
        /// <value>
        /// The mesh.
        /// </value>
        public double Mesh { get; set; }

        /// <summary>
        /// Gets or sets the material.
        /// </summary>
        /// <value>
        /// The material.
        /// </value>
        public FemmMaterial Material { get; set; }

        #region ICloneable Members

        /// <summary>
        /// Creates a new object that is a copy of the current instance.
        /// Does a deep copy of the Femm objects, and a shallow copy of
        /// everything else.
        /// </summary>
        /// <returns>A new object that is a copy of this instance.</returns>
        /// <remarks></remarks>
        public object Clone()
        {
            var winding = (Winding) MemberwiseClone();

            winding.OuterPoint = (FemmPoint) OuterPoint.Clone();
            winding.InnerPoint = (FemmPoint) InnerPoint.Clone();

            return winding;
        }

        #endregion

        /// <summary>
        /// This function returns the number of turns with a sign
        /// that shows winding direction - in = positive,  out = negative
        /// </summary>
        /// <returns></returns>
        public int WindingMag()
        {
            int sign = Direction == WindingDirection.In ? -1 : 1;

            return sign*NumTurns;
        }

        /// <summary>
        /// Return string representing winding
        /// </summary>
        /// <returns></returns>
        public string Save()
        {
            var winding = new StringBuilder();

            winding.AppendLine(IsUniform.ToString());
            winding.AppendLine(numTurns.ToString(CultureInfo.InvariantCulture));
            winding.AppendLine(percentFilled.ToString(CultureInfo.InvariantCulture));
            winding.AppendLine(wireWidth.ToString(CultureInfo.InvariantCulture));
            winding.AppendLine(Direction.ToString());
            winding.AppendLine(Tooth.Index.ToString(CultureInfo.InvariantCulture));

            winding.AppendLine(InnerPoint.Save());
            winding.AppendLine(OuterPoint.Save());
            winding.AppendLine(InnerArcLineAngle.ToString());
            winding.AppendLine(InnerArcNegAngle.ToString());
            winding.AppendLine(OuterArcLineAngle.ToString());
            winding.AppendLine(OuterArcNegAngle.ToString());


            return winding.ToString();
        }




        /// <summary>
        /// Copies the femm data from the other.
        /// </summary>
        /// <param name="other">The other.</param>
        public void CopyFemmDataFrom(Winding other)
        {
            OuterPoint.PointVector = new PointVector(other.OuterPoint.PointVector.Magnitude,
                                                     OuterPoint.PointVector.Direction);

            InnerPoint.PointVector = new PointVector(other.InnerPoint.PointVector.Magnitude,
                                                     InnerPoint.PointVector.Direction);

            OuterArcLineAngle = other.OuterArcLineAngle;
            OuterArcNegAngle = other.OuterArcNegAngle;
            InnerArcLineAngle = other.InnerArcLineAngle;
            InnerArcNegAngle = other.InnerArcNegAngle;
        }

        /// <summary>
        /// Resets the num turns.
        /// </summary>
        public void ResetNumTurns()
        {
            if (IsNumTurnsAuto)
                numTurns = (int) (Area*(PercentSlotFill/100)/((WireWidth/1000)*2.54));
        }

        /// <summary>
        /// Gets the femm points -- the outer and inner points
        /// </summary>
        /// <value>
        /// The femm points.
        /// </value>
        public override List<FemmPoint> FemmPoints
        {
            get
            {
                var points = new List<FemmPoint> {OuterPoint, InnerPoint};

                return points;
            }
        }

        /// <summary>
        /// Gets the femm arc lines -- the outer, mid, and inner arcLines
        /// </summary>
        /// <value>
        /// The femm arc lines.
        /// </value>
        public override List<FemmArcLine> FemmArcLines
        {
            get
            {
                var arcLines = new List<FemmArcLine> {OuterArcLine, CenterLine, InnerArcLine};
                return arcLines;
            }
        }

        /// <summary>
        /// NOT IMPLEMENTED -- will throw exception.
        /// </summary>
        /// <returns></returns>
        public override GraphicsPath GetOutLinePath()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the area of a standard tooth winding -- for custom teeth use GetAreaCust
        /// </summary>
        /// <returns></returns>
        public double GetAreaStd()
        {
            double outerRadius = OuterPoint.PointVector.Magnitude;
            double innerRadius = InnerPoint.PointVector.Magnitude;

            // a = (Pi * outradius^2 - Pi * innerRadius^2) * innerArc / (2*Pi) - gets the area of
            // the majority of the arc, there is just a little left over by the tooth.
            double a = (outerRadius*outerRadius - innerRadius*innerRadius)*innerArc.AngleInRadians/2;

            double theta = Angle.Diff(outerArc, innerArc).AngleInRadians;
            double triBase = innerRadius*Math.Cos(theta);
            double triHeight = Math.Sqrt(innerRadius*innerRadius - triBase*triBase);

            double area1 = triBase*triHeight/2;
            double area2 = (outerRadius - triBase)*triHeight/2;

            // b is the small area next to the tooth.
            double b = ((outerRadius*outerRadius)*theta/2) - area1 - area2;

            return a + b;
        }

        /// <summary>
        /// Finds the area -- this is approximated by a
        /// Monte Carlo simulation
        /// </summary>
        /// <returns></returns>
        public double GetAreaCust(int numSamples)
        {
            GraphicsPath path = Path;

            RectangleF bounds = path.GetBounds();
            RectangleF origBounds = bounds;
            Matrix transform = new Matrix();
          //  transform.Scale(10/bounds.Width, 10/bounds.Height);
           // path.Transform(transform);
            bounds = path.GetBounds();

            var random = new Random();

            int count = 0;

            for (int i = 0; i < numSamples; i++)
            {
                var x = (float) random.NextDouble();
                x = (x*bounds.Width) + bounds.X;

                var y = (float) random.NextDouble();
                y = (y*bounds.Height) + bounds.Y;

                if (path.IsVisible(x, y))
                    count++;
            }

            return count/(double) numSamples*origBounds.Width*origBounds.Height;
        }
    }
}