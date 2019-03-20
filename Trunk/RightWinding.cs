using System.Drawing.Drawing2D;

namespace QuickMotorV2
{
    public sealed class RightWinding : Winding
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RightWinding"/> class.
        /// </summary>
        /// <param name="inArc">The in arc.</param>
        /// <param name="outArc">The out arc.</param>
        /// <param name="index">The index.</param>
        /// <param name="numTurns">The num turns.</param>
        /// <param name="percentFill">The percent fill.</param>
        /// <param name="wireWidth">Width of the wire.</param>
        /// <param name="tooth">The tooth.</param>
        /// <param name="material">The material.</param>
        /// <param name="mesh">The mesh.</param>
        /// <remarks></remarks>
        public RightWinding(Angle inArc, Angle outArc, int index, int numTurns, double percentFill, double wireWidth,
                            StatorTooth tooth, FemmMaterial material, double mesh)
            : base(index, percentFill, wireWidth, tooth, material, mesh)
        {
            OuterPoint = new FemmPoint(tooth.OutRight.PointVector - outArc, 0, true);
            InnerPoint = new FemmPoint(tooth.MidRight.PointVector - inArc, 0, true);

            OuterArcLineAngle = Angle.Diff(Tooth.OutRight.PointVector.Direction, OuterPoint.PointVector.Direction);
            InnerArcLineAngle = Angle.Diff(Tooth.MidRight.PointVector.Direction, InnerPoint.PointVector.Direction);

            OuterArcNegAngle = true;
            InnerArcNegAngle = false;

            innerArc = inArc;
            outerArc = outArc;

            NumTurns = numTurns;
        }

         /// <summary>
        /// Gets the outer arc line.
        /// </summary>
        public override FemmArcLine OuterArcLine
        {
            get { return new FemmArcLine(Tooth.OutRight, OuterPoint, OuterArcLineAngle, OuterArcNegAngle); }
        }

        /// <summary>
        /// Gets the inner arc line.
        /// </summary>
        public override FemmArcLine InnerArcLine
        {
            get { return new FemmArcLine(InnerPoint, Tooth.MidRight, InnerArcLineAngle, InnerArcNegAngle); }
        }

        /// <summary>
        /// Gets the path.
        /// </summary>
        /// <remarks></remarks>
        public override GraphicsPath Path
        {
            get
            {
                var path = new GraphicsPath();

                foreach (FemmArcLine arcLine in Tooth.RightSide)
                    path.AddPath(arcLine.Path, true);

                path.AddPath(OuterArcLine.Path, true);
                path.AddPath(CenterLine.Path, true);
                path.AddPath(InnerArcLine.Path, true);
                

                return path;
            }
        }

        /// <summary>
        /// Gets the center vector, by averaging all femmPointsLocal
        /// </summary>
        /// <remarks></remarks>
        public override PointVector CenterVector
        {
            get
            {
                var center = Tooth.MidRight.PointVector;
                center += Tooth.OutRight.PointVector;
                center += OuterPoint.PointVector;
                center += InnerPoint.PointVector;                

                return center/4;
            }
        }               
    }
}