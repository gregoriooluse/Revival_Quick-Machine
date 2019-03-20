using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;

namespace QuickMotorV2
{
    public class Stator : FemmObject
    {
        private Angle _toothTipArc;
        private Angle _toothTipArcOld;

        /// <summary>
        /// Old tooth height -- used to scale the tooth shape
        /// </summary>
        private double _toothHeightOld;       

        /// <summary>
        /// Old tooth width -- used to scale the tooth shape
        /// </summary>
        private double _toothTipWidthOld;

        /// <summary>
        /// Height of tooth foot
        /// </summary>
        private double _footHeight;

        /// <summary>
        /// Right point of the outer circle of the
        /// stator
        /// </summary>
        private FemmPoint _outerLeft;

        /// <summary>
        /// Outer radius of stator
        /// </summary>
        private double _outerRadius;

        /// <summary>
        /// Left point of the outer circle of the stator
        /// </summary>
        private FemmPoint _outerRight;

        /// <summary>
        /// Height of tooth
        /// </summary>
        private double _toothHeight;

        /// <summary>
        /// Width of tooth tip
        /// </summary>
        private double _toothTipWidth;

        /// <summary>
        /// Width of tooth
        /// </summary>
        private double _toothWidth;

        /// <summary>
        /// List of tooth angles
        /// </summary>
        private List<Angle> _angles;

        private double _innerRadius;
        private double _innerRadiusOld;

       

        /// <summary>
        /// Gets the arc that defines the top of
        /// the stator -- this combined with OuterArcBottom
        /// gives the entire stator outer circle
        /// </summary>
        public FemmArcLine OuterArcTop
        {
            get { return new FemmArcLine(_outerRight, _outerLeft, Angle.Pi) {NodeBoundry = 1}; }
        }

        /// <summary>
        /// Gets the that defines the bottom of
        /// the stator -- this combined with OuterArcTop
        /// gives the entire stator outer circle
        /// </summary>
        public FemmArcLine OuterArcBottom
        {
            get { return new FemmArcLine(_outerLeft, _outerRight, Angle.Pi) {NodeBoundry = 1}; }
        }

        /// <summary>
        /// Gets the femm points -- will have duplicates
        /// </summary>
        /// <value>
        /// The femm points.
        /// </value>
        public override List<FemmPoint> FemmPoints
        {
            get
            {
                var points = new List<FemmPoint>();
                foreach (StatorTooth statorTooth in Teeth)
                {
                    points.AddRange(statorTooth.WindingLeft.FemmPoints);
                    points.AddRange(statorTooth.FemmPoints);
                    points.AddRange(statorTooth.WindingRight.FemmPoints);
                }

                points.Add(_outerLeft);
                points.Add(_outerRight);

                return points;
            }
        }

        /// <summary>
        /// Gets or sets the list of tooth angles.
        /// </summary>
        /// <value>
        /// The angles.
        /// </value>
        public List<Angle> Angles
        {
            get { return _angles; }
            set
            {
                _angles = value;

                for (int i = 0; i < _angles.Count; i++ )
                    Teeth[i].AddAngle(_angles[i] - Teeth[i].CenterTheta);

                for (int i = 0; i < _angles.Count; i++)
                {
                    PointVector currentOuter = Teeth[i].WindingRight.OuterPoint.PointVector;
                    Angle center = (_angles[(i + 1)%_angles.Count] - _angles[i])/2 + _angles[i];                                               


                    Teeth[i].WindingRight.OuterPoint.MovePoint(currentOuter - currentOuter.Direction + center);
                    Teeth[(i + 1)%Teeth.Length].WindingLeft.OuterPoint.MovePoint(
                        currentOuter - currentOuter.Direction + center);

                    PointVector currentInner = Teeth[i].WindingRight.InnerPoint.PointVector;

                    Teeth[i].WindingRight.InnerPoint.MovePoint(currentInner - currentInner.Direction + center);
                    Teeth[(i + 1)%Teeth.Length].WindingLeft.InnerPoint.MovePoint(
                        currentInner - currentInner.Direction + center);
                }
            }
        }

        /// <summary>
        /// Gets / Sets the femm arc lines -- will have duplicates
        /// DOES NOT INCLUDE the outer arcs 
        /// </summary>
        /// <value>
        /// The femm arc lines.
        /// </value>
        public override List<FemmArcLine> FemmArcLines
        {
            get
            {
                var arcLines = new List<FemmArcLine>();

                foreach (StatorTooth statorTooth in Teeth)
                {
                    arcLines.AddRange(statorTooth.WindingLeft.FemmArcLines);
                    arcLines.AddRange(statorTooth.FemmArcLines);
                    arcLines.AddRange(statorTooth.WindingRight.FemmArcLines);
                }

                return arcLines;
            }
        }
        
        /// <summary>
        /// Gets or sets a value indicating whether the teeth are fixed by the form parameters
        /// or if they have been shaped by using the tooth shape form.
        /// </summary>
        /// <value>
        /// {D255958A-8513-4226-94B9-080D98F904A1  <c>true</c> if [are teeth free form]; otherwise, <c>false</c>.
        /// </value>
        public bool AreTeethFreeForm { get; set; }

        /// <summary>
        /// Gets or sets the height of the foot.
        /// </summary>
        /// <value>
        /// The height of the foot.
        /// </value>
        public double FootHeight
        {
            get { return _footHeight; }
            set
            {
                if (AreTeethFreeForm)
                    return;
                _footHeight = value;
            }
        }

        /// <summary>
        /// Gets or sets the foot height percent.
        /// </summary>
        /// <value>
        /// The foot height percent.
        /// </value>
        public double FootHeightPercent
        {
            get { return FootHeight/ToothHeight*100; }
            set { FootHeight = ToothHeight*value/100; }
        }

        /// <summary>
        /// Gets the windings.
        /// </summary>
        /// <returns></returns>
        public List<Winding> GetWindings
        {
            get
            {
                var list = new List<Winding>();

                foreach (StatorTooth tooth in Teeth)
                {
                    list.Add(tooth.WindingLeft);
                    list.Add(tooth.WindingRight);
                }

                return list;
            }
        }

        /// <summary>
        /// Gets or sets the inner radius.
        /// </summary>
        /// <value>
        /// The inner radius.
        /// </value>
        public double InnerRadius
        {
            get { return _innerRadius; }
            set
            {
                _innerRadiusOld = CopyOld ? value : _innerRadius;
                _innerRadius = value;
            }
        }

        public bool CopyOld{ get; set; }

        /// <summary>
        /// Gets or sets the material.
        /// </summary>
        /// <value>
        /// The material.
        /// </value>
        public FemmMaterial Material { get; set; }

        /// <summary>
        /// Gets or sets the mesh.
        /// </summary>
        /// <value>
        /// The mesh.
        /// </value>
        public double Mesh { get; set; }

        /// <summary>
        /// Gets or sets the num phases.
        /// </summary>
        /// <value>
        /// The num phases.
        /// </value>
        public int NumPhases { get; set; }

        /// <summary>
        /// Gets or sets the num teeth.
        /// </summary>
        /// <value>
        /// The num teeth.
        /// </value>
        public int NumTeeth { get; set; }

        /// <summary>
        /// Gets or sets the outer radius.
        /// </summary>
        /// <value>
        /// The outer radius.
        /// </value>
        public double OuterRadius
        {
            get { return _outerRadius; }
            set
            {
                _outerRadius = value;

                _outerLeft = new FemmPoint(new PointF((float) - _outerRadius, 0), 0);
                _outerRight = new FemmPoint(new PointF((float) _outerRadius, 0), 0);
            }
        }

        /// <summary>
        /// Gets or sets the length of the stack.
        /// </summary>
        /// <value>
        /// The length of the stack.
        /// </value>
        public double StackLength { get; set; }

        /// <summary>
        /// Gets the teeth.
        /// </summary>
        public StatorTooth[] Teeth { get; private set; }

        /// <summary>
        /// Gets or sets the height of the tooth.
        /// </summary>
        /// <value>
        /// The height of the tooth.
        /// </value>
        public double ToothHeight
        {
            get { return _toothHeight; }
            set
            {
                _toothHeightOld = CopyOld ? value : _toothHeight;

                _toothHeight = value;
            }
        }

        /// <summary>
        /// Gets or sets the tooth height percent.
        /// </summary>
        /// <value>
        /// The tooth height percent.
        /// </value>
        public double ToothHeightPercent
        {
            get { return ToothHeight/(OuterRadius - InnerRadius)*100; }
            set { ToothHeight = (OuterRadius - InnerRadius)*value/100.0; }
        }

        /// <summary>
        /// Gets or sets the width of the tooth tip.
        /// </summary>
        /// <value>
        /// The width of the tooth tip.
        /// </value>
        public double ToothTipWidth
        {
            get { return _toothTipWidth; }
            set
            {
                _toothTipWidthOld = CopyOld ? value: _toothTipWidth;
                _toothTipArcOld = new Angle
                                      {
                                          AngleInRadians =
                                              (float) (_toothTipWidthOld/(2*Math.PI*_innerRadiusOld)*2*Math.PI)
                                      };

                _toothTipWidth = value;
                _toothTipArc = new Angle
                                      {
                                          AngleInRadians =
                                              (float) (_toothTipWidth/(2*Math.PI*_innerRadius)*2*Math.PI)
                                      };
            }
        }

        /// <summary>
        /// Gets or sets the tooth tip width percent.
        /// </summary>
        /// <value>
        /// The tooth tip width percent.
        /// </value>
        public double ToothTipWidthPercent
        {
            get { return ToothTipWidth/(InnerRadius*2*Math.PI/NumTeeth)*100; }

            set { ToothTipWidth = (InnerRadius*2*Math.PI/NumTeeth)*value/100; }
        }

        /// <summary>
        /// Gets or sets the width of the tooth.
        /// </summary>
        /// <value>
        /// The width of the tooth.
        /// </value>
        public double ToothWidth
        {
            get { return _toothWidth; }
            set
            {
                if (AreTeethFreeForm)
                    return;

                _toothWidth = value;
            }
        }

        /// <summary>
        /// Gets or sets the tooth width percent.
        /// </summary>
        /// <value>
        /// The tooth width percent.
        /// </value>
        public double ToothWidthPercent
        {
            get { return ToothWidth/((InnerRadius + FootHeight)*2*Math.PI/NumTeeth)*100; }
            set { ToothWidth = ((InnerRadius + FootHeight)*2*Math.PI/NumTeeth)*value/100; }
        }

        /// <summary>
        /// Gets the Graphics Path -- this does not include the windings
        /// </summary>
        public GraphicsPath Path
        {
            get
            {
                var path = new GraphicsPath();

                // Add the outer circle
                path.AddEllipse(-(float) OuterRadius, -(float) OuterRadius, (float) OuterRadius*2,
                                (float) OuterRadius*2);

                // Add the path for each tooth, and connect each one
                for (int index = 0; index < Teeth.Length; index++)
                {
                    path.AddPath(Teeth[index].GetOutLinePath(), true);
                    path.AddPath(Teeth[index].WindingRight.OuterArcLine.Path, true);
                    path.AddPath(Teeth[(index + 1)%NumTeeth].WindingLeft.OuterArcLine.Path, true);
                }

                return path;
            }
        }
        

        /// <summary>
        /// Checks the dimensions, and sets the radiuses and arcs that
        /// define the stator teeth.
        /// </summary>
        public void CheckDimensions()
        {
            // Make sure dimensions are positive
            if (NumTeeth < 2)
                throw new ArgumentException("Stator must have at least 2 teeth");

            if (OuterRadius <= 0)
                throw new ArgumentException("Stator outer radius must be positive");

            if (InnerRadius <= 0)
                throw new ArgumentException("Stator inner radius must be positive");

            if (InnerRadius >= OuterRadius)
                throw new ArgumentException("Stator inner radius must be less then the outer radius");

            if (ToothHeight <= 0)
                throw new ArgumentException("Stator tooth height must be positive");

            if (ToothTipWidth <= 0)
                throw new ArgumentException("Stator tooth tip width must be positive");

            if (FootHeight < 0)
                throw new ArgumentException("Stator foot height must be greater then 0");

            if (ToothWidth <= 0)
                throw new ArgumentException("Stator tooth width must be positive");

            if (ToothTipWidth <= ToothWidth)
                throw new ArgumentException("Stator tooth tip width must be larger then the tooth width");

            if (FootHeight > ToothHeight)
                throw new ArgumentException("Stator foot height must be less then the tooth height");

            if (FootHeight <= 0)
                throw new ArgumentException("Stator foot height must be greater then 0");

            if (ToothHeight > OuterRadius - InnerRadius)
                throw new ArgumentException(
                    "Stator tooth height must be less then the difference between the inner radius and outer radius");
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Save()
        {
            var stator = new StringBuilder();

            stator.AppendLine(NumTeeth.ToString(CultureInfo.InvariantCulture));
            stator.AppendLine(OuterRadius.ToString(CultureInfo.InvariantCulture));
            stator.AppendLine(InnerRadius.ToString(CultureInfo.InvariantCulture));
            stator.AppendLine(ToothWidth.ToString(CultureInfo.InvariantCulture));
            stator.AppendLine(ToothTipWidth.ToString(CultureInfo.InvariantCulture));
            stator.AppendLine(ToothHeight.ToString(CultureInfo.InvariantCulture));
            stator.AppendLine(FootHeight.ToString(CultureInfo.InvariantCulture));
            stator.AppendLine(StackLength.ToString(CultureInfo.InvariantCulture));

            stator.AppendLine(AreTeethFreeForm.ToString());


            return stator.ToString();
        }

        /// <summary>
        /// Copies the femm data from the first tooth to the rest of the teeth
        /// </summary>
        public void CopyTeethFemmData()
        {
            for (int i = 1; i < Teeth.Length; i++)
            {
                Angle center = Teeth[i].CenterTheta;
                Teeth[0].CopyFemmData(Teeth[i]);

                Teeth[i].AddAngle(center - Teeth[0].CenterTheta);
            }
        }

        /// <summary>
        /// Copies the femm data from the copyFrom tooth
        /// </summary>
        public void CopyTeethFemmData(StatorTooth copyFrom)
        {
            foreach (StatorTooth t in Teeth)
            {
                Angle center = t.CenterTheta;
                copyFrom.CopyFemmData(t);
                copyFrom.CopyLeftConnectorData(t);
                copyFrom.CopyRightConnectorData(t);

                t.AddAngle(center - copyFrom.CenterTheta);
                t.WindingRight.AddAngle(center - copyFrom.CenterTheta);
                t.WindingLeft.AddAngle(center - copyFrom.CenterTheta);
            }
        }


        /// <summary>
        /// Sets the stator.
        /// </summary>
        public List<Winding> SetStator(int numTurns, double percentFill, double wireWidth)
        {
            CheckDimensions();

            double middleToothRadius = InnerRadius + FootHeight;
            double outerToothRadius = InnerRadius + ToothHeight;

            if (ToothWidth > 2*Math.PI*middleToothRadius/NumTeeth)
                throw new ArgumentException("Stator teeth overlap");

            if (ToothTipWidth > 2*Math.PI*InnerRadius/NumTeeth)
                throw new ArgumentException("Stator teeth overlap");

            // innerToothArc is the arc between the left-tooth-tip to the right-tooth-tip
            var innerToothArc = new Angle {AngleInRadians = (float) (ToothTipWidth/InnerRadius)};

            // middleInArc is the arc between the left inner part of the foot to the right inner part of the foot.
            var middleInToothArc = new Angle {AngleInRadians = (float) (ToothWidth/middleToothRadius)};

            // middleOutArc is the arc between the left outer part of the foot to the right outer part of the foot.
            var middleOutToothArc = new Angle {AngleInRadians = (float) (ToothTipWidth/middleToothRadius)};

            // outerToothArc is the arc between the left top corner to the right top corner.  
            var outerToothArc = new Angle {AngleInRadians = (float) (ToothWidth/outerToothRadius)};

            FemmMaterial windingMaterial = null;
            double windingMesh = -1;

            if (Teeth != null && Teeth.Length > 0)
            {
                windingMaterial = Teeth[0].WindingRight.Material;
                windingMesh = Teeth[0].WindingRight.Mesh;
            }

            StatorTooth[] oldTeeth = Teeth;

            Teeth = new StatorTooth[NumTeeth];

            //angleIncrement is the angle between each tooth.
            var angleIncrement = new Angle {AngleInRadians = (2*(float) Math.PI)/NumTeeth};

            //currentAngle is the angle of the current tooth.
            var currentAngle = Angle.Zero;

            List<Angle> tempAngles = new List<Angle>();

            Angle innerArcWinding = (angleIncrement - middleInToothArc)/2;
            Angle outerArcWinding = (angleIncrement - outerToothArc)/2;

            var windings = new List<Winding>();

            for (var i = 0; i < NumTeeth; i++)
            {
                var tooth = new StatorTooth(outerToothArc, innerToothArc, middleInToothArc, middleOutToothArc,
                                            currentAngle, outerToothRadius, InnerRadius, middleToothRadius, i);

                Teeth[i] = tooth;

                var leftWinding = new LeftWinding(innerArcWinding, outerArcWinding, i, numTurns, percentFill,
                                                  wireWidth, tooth, windingMaterial, windingMesh);

                var rightWinding = new RightWinding(innerArcWinding, outerArcWinding, i, numTurns, percentFill,
                                                    wireWidth, tooth, windingMaterial, windingMesh);

                windings.Add(leftWinding);
                windings.Add(rightWinding);

                tooth.WindingLeft = leftWinding;
                tooth.WindingRight = rightWinding;

                tempAngles.Add(currentAngle);

                currentAngle += angleIncrement;
            }

            if (_angles == null || _angles.Count != tempAngles.Count)
                Angles = tempAngles;

            else
                Angles = _angles;

            if (oldTeeth == null || oldTeeth.Length != Teeth.Length)
            {
                AreTeethFreeForm = false;
                return windings;
            }

            float translateOld = (float)(_innerRadiusOld + _toothHeightOld);
            float translateNew = (float)(_innerRadius + _toothHeight);
            float translateDiff = (float)(_innerRadius - _innerRadiusOld);

            StatorTooth uniform = null;

            for (int index = 0; index < oldTeeth.Length; index++)
            {
                var statorTooth = oldTeeth[index];
                
                if (AreTeethFreeForm || !statorTooth.Uniform)
                {
                    Angle center = statorTooth.CenterTheta;

                    foreach (var point in statorTooth.FemmPoints)
                    {
                        double diffMag = point.PointVector.Magnitude - _innerRadiusOld;
                        double diffPer = diffMag/_toothHeightOld;

                        Angle diffAngle = 2* Angle.Diff(center, point.PointVector.Direction);                       
                        float diffPerAngle = diffAngle.AngleInRadians/
                                              _toothTipArcOld.AngleInRadians;

                        Angle dir = center;
                        if (point.PointVector.Direction > center)
                            dir = dir - (_toothTipArc*diffPerAngle)/2;
                        else
                            dir = dir + (_toothTipArc*diffPerAngle)/2;

                        point.MovePoint(new PointVector(_innerRadius + _toothHeight*diffPer, dir));
                    }
                    
                    foreach (var point in statorTooth.LeftConnectorPoints)
                    {
                        double diffMag = point.PointVector.Magnitude - _innerRadiusOld;
                        double diffPer = diffMag/_toothHeightOld;

                        point.MovePoint(new PointVector(_innerRadius + _toothHeight*diffPer,
                                                           point.PointVector.Direction));
                    }
                    
                    foreach (var point in statorTooth.RightConnectorPoints)
                    {
                        double diffMag = point.PointVector.Magnitude - _innerRadiusOld;
                        double diffPer = diffMag/_toothHeightOld;

                        point.MovePoint(new PointVector(_innerRadius + _toothHeight*diffPer,
                                                           point.PointVector.Direction));
                    }
                    
                    statorTooth.CopyFemmData(Teeth[index]);
                    statorTooth.CopyLeftConnectorData(Teeth[index]);
                    statorTooth.CopyRightConnectorData(Teeth[index]);

                    Teeth[index].Uniform = statorTooth.Uniform;

                    if (Teeth[index].Uniform && index != NewlyUniformIndex)
                        uniform = Teeth[index];
                }
            }

            NewlyUniformIndex = -1;

            if(uniform != null)
            {
                foreach (var statorTooth in Teeth)
                {
                    if (statorTooth.Uniform && statorTooth != uniform)
                    {
                        Angle angle = statorTooth.CenterTheta;

                        uniform.CopyFemmData(statorTooth);
                        uniform.CopyLeftConnectorData(statorTooth);
                        uniform.CopyRightConnectorData(statorTooth);

                        statorTooth.AddAngle(angle - uniform.CenterTheta);
                    }
                }
            }

            _toothHeightOld = _toothHeight;
            _toothTipWidthOld = _toothTipWidth;
            _innerRadiusOld = _innerRadius;
            _toothTipArcOld = _toothTipArc;

            for (int i = 0; i < NumTeeth; i++ )
            {
                Angle dir = Teeth[i].CenterTheta + Angle.Diff(Teeth[(i + 1) % NumTeeth].CenterTheta, Teeth[i].CenterTheta)/2;

                double inMag = Teeth[(i + 1)%NumTeeth].WindingLeft.InnerPoint.PointVector.Magnitude;
                double outMag = Teeth[(i + 1)%NumTeeth].WindingLeft.OuterPoint.PointVector.Magnitude;
                
                Teeth[(i + 1)%NumTeeth].WindingLeft.OuterPoint.MovePoint(new PointVector(outMag, dir));
                Teeth[(i + 1)%NumTeeth].WindingLeft.InnerPoint.MovePoint(new PointVector(inMag, dir));
                Teeth[i].WindingRight.OuterPoint.MovePoint(new PointVector(outMag, dir));
                Teeth[i].WindingRight.InnerPoint.MovePoint(new PointVector(inMag, dir));
            }

            return windings;
        }

        public void AvgConnection()
        {
            for(int i = 0; i < Teeth.Length; i++)
            {
                PointVector left = Teeth[(i + 1)%NumTeeth].WindingLeft.OuterPoint.PointVector;
                PointVector right = Teeth[i].WindingRight.OuterPoint.PointVector;

                PointVector avg = (left + right)/2;

                Teeth[(i + 1)%NumTeeth].WindingLeft.OuterPoint.MovePoint(avg);
                Teeth[i].WindingRight.OuterPoint.MovePoint(avg);

                left = Teeth[(i + 1) % NumTeeth].WindingLeft.InnerPoint.PointVector;
                right = Teeth[i].WindingRight.InnerPoint.PointVector;

                avg = (left + right)/2;

                Teeth[(i + 1)%NumTeeth].WindingLeft.InnerPoint.MovePoint(avg);
                Teeth[i].WindingRight.InnerPoint.MovePoint(avg);
                
            }
        }
    }
}