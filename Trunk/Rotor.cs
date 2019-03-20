using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;

namespace QuickMotorV2
{
    public class Rotor : FemmObject
    {
        private List<Angle> _angles;

        private Angle _lobeArcOld ;
        private Angle _lobeArc;
        
        /// <summary>
        /// Old tooth height -- used to scale the tooth shape
        /// </summary>
        private double _lobeHeightOld;

        /// <summary>
        /// Old tooth width -- used to scale the tooth shape
        /// </summary>
        private double _lobeWidthOld;
        
        /// <summary>
        /// Top left point of the inner circle
        /// </summary>
        private FemmPoint _innerPoinLeft;
        /// <summary>
        /// Bottom right point of the inner circle.
        /// </summary>
        private FemmPoint _innerPointRight;
        private double _lobeHeight;
        private double _lobeWidth;
        /// <summary>
        /// Inner radius of the rotor -- defines the
        /// space for the shaft.
        /// </summary>
        private double _rotorInnerRadius;

        private double _outerRadiusOld;
        private double _outerRadius;

        /// <summary>
        /// Gets or sets the air gap.
        /// </summary>
        /// <value>
        /// The air gap.
        /// </value>
        public double AirGap { get; set; }

        public bool CopyOld { get; set; }

        /// <summary>
        /// Gets or sets the air gap percent.
        /// </summary>
        /// <value>
        /// The air gap percent.
        /// </value>
        public double AirGapPercent
        {
            get { return AirGap/StatorInnerRadius*100; }
            set { AirGap = StatorInnerRadius*value/100; }
        }

        /// <summary>
        /// Gets the angle.
        /// </summary>
        public Angle Angle
        {
            get
            {
                if (Lobes == null || Lobes.Length == 0)
                    return new Angle {AngleInDegrees = 0};

                return Lobes[0].CenterTheta;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the lobes are free form
        /// or just defined by the main form
        /// </summary>
        /// <value>
        /// {D255958A-8513-4226-94B9-080D98F904A1  <c>true</c> if [are lobe free form]; otherwise, <c>false</c>.
        /// </value>
        public bool AreLobeFreeForm { get; set; }

        /// <summary>
        /// Gets the PointVecter between the first two rotor lobes.
        /// </summary>
        /// <remarks></remarks>
        public PointVector BetweenLobes
        {
            get
            {
                var sumLeft = new PointVector(0, 0);
                var sumRight = new PointVector(0, 0);

                sumRight = Lobes[0].RightPoints.Aggregate(sumRight, (current, point) => current + point.PointVector);
                sumLeft = Lobes[1].LeftPoints.Aggregate(sumLeft, (current, point) => current + point.PointVector);

                return (sumLeft + sumRight)/(Lobes[0].RightPoints.Count + Lobes[1].LeftPoints.Count);
            }
        }

        /// <summary>
        /// Gets / Sets the femm arc lines -- will have duplicates
        /// DOES NOT INCLUDE InnerArcTop, and InnerArcBottom
        /// </summary>
        /// <value>The femm arc lines.</value>
        /// <remarks></remarks>
        public override List<FemmArcLine> FemmArcLines
        {
            get
            {
                var arcLines = new List<FemmArcLine>();

                foreach (RotorLobe t in Lobes)
                {
                    arcLines.AddRange(t.LeftConnectorArchLines);
                    arcLines.AddRange(t.FemmArcLines);
                    arcLines.AddRange(t.RightConnectorArchLines);
                }

                return arcLines;
            }
        }

        /// <summary>
        /// Gets the femm points -- will have duplicates
        /// </summary>
        /// <value>The femm points.</value>
        /// <remarks></remarks>
        public override List<FemmPoint> FemmPoints
        {
            get
            {
                var points = new List<FemmPoint>();
                foreach (RotorLobe rotorLobe in Lobes)
                {
                    points.Add(rotorLobe.LeftConnectorPoint);
                    points.AddRange(rotorLobe.FemmPoints);
                    points.Add(rotorLobe.RightConnectorPoint);
                }

                points.Add(_innerPointRight);
                points.Add(_innerPoinLeft);

                return points;
            }
        }

        /// <summary>
        /// Gets the bottom part of the circle that defines the space for
        /// the shaft.  
        /// </summary>
        public FemmArcLine InnerArcBottom
        {
            get { return new FemmArcLine(_innerPoinLeft, _innerPointRight, Angle.Pi); }
        }

        /// <summary>
        /// Gets the top part of the circle that
        /// defines the space for the shaft
        /// </summary>
        public FemmArcLine InnerArcTop
        {
            get { return new FemmArcLine(_innerPointRight, _innerPoinLeft, Angle.Pi); }
        }

        /// <summary>
        /// Gets or sets the inner radius.
        /// </summary>
        /// <value>
        /// The inner radius.
        /// </value>
        public double InnerRadius
        {
            get { return _rotorInnerRadius; }
            set
            {  
                _rotorInnerRadius = value;

                _innerPointRight = new FemmPoint(
                    new PointF((float) _rotorInnerRadius, 0), 0);

                _innerPoinLeft = new FemmPoint(new PointF((float) -_rotorInnerRadius, 0), 0);
            }
        }

        /// <summary>
        /// Gets or sets the inner radius percent.
        /// </summary>
        /// <value>
        /// The inner radius percent.
        /// </value>
        public double InnerRadiusPercent
        {
            get { return InnerRadius/(OuterRadius)*100; }
            set { InnerRadius = (OuterRadius)*value/100; }
        }

        /// <summary>
        /// Gets or sets the height of the lobe.
        /// </summary>
        /// <value>
        /// The height of the lobe.
        /// </value>
        public double LobeHeight
        {
            get { return _lobeHeight; }
            set
            {
                _lobeHeightOld = !CopyOld ? _lobeHeight : value;

                _lobeHeight = value;
            }
        }

        /// <summary>
        /// Gets or sets the lobe height percent.
        /// </summary>
        /// <value>
        /// The lobe height percent.
        /// </value>
        public double LobeHeightPercent
        {
            get { return LobeHeight/(OuterRadius - InnerRadius)*100; }
            set { LobeHeight = (OuterRadius - InnerRadius)*value/100; }
        }

        /// <summary>
        /// Gets the lobes.
        /// </summary>
        public RotorLobe[] Lobes { get; private set; }

        /// <summary>
        /// Gets or sets the width of the lobe.
        /// </summary>
        /// <value>
        /// The width of the lobe.
        /// </value>
        public double LobeWidth
        {
            get { return _lobeWidth; }
            set
            {
                _lobeWidthOld = !CopyOld ? _lobeWidth : value;
                _lobeArcOld = new Angle
                                      {
                                          AngleInRadians =
                                              (float) (_lobeWidthOld/(2*Math.PI*_outerRadiusOld)*2*Math.PI)
                                      };


                _lobeWidth = value;
                _lobeArc = new Angle
                                      {
                                          AngleInRadians =
                                              (float) (_lobeWidth/(2*Math.PI*_outerRadius)*2*Math.PI)
                                      };

            }
        }

        /// <summary>
        /// Gets or sets the lobe width percent.
        /// </summary>
        /// <value>
        /// The lobe width percent.
        /// </value>
        public double LobeWidthPercent
        {
            get { return LobeWidth/(2*Math.PI*(OuterRadius - LobeHeight)/NumLobes)*100; }
            set { LobeWidth = (2*Math.PI*(OuterRadius - LobeHeight)/NumLobes)*value/100; }
        }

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
        /// Gets or sets the num lobes.
        /// </summary>
        /// <value>
        /// The num lobes.
        /// </value>
        public int NumLobes { get; set; }

        /// <summary>
        /// Gets or sets the radius.
        /// </summary>
        /// <value>
        /// The radius.
        /// </value>
        public double OuterRadius
        {
            get { return _outerRadius; }
            set
            {
                _outerRadiusOld = !CopyOld ? _outerRadius : value;
                _outerRadius = value;
            }
        }

        /// <summary>
        /// Gets or sets the outer radius percent.
        /// </summary>
        /// <value>
        /// The outer radius percent.
        /// </value>
        public double OuterRadiusPercent
        {
            get { return ((StatorInnerRadius - AirGap)/OuterRadius*100); }
            set { OuterRadius = (StatorInnerRadius - AirGap)*value/100; }
        }

        /// <summary>
        /// Gets the Graphic path
        /// </summary>
        public GraphicsPath Path
        {
            get
            {
                var path = new GraphicsPath();

                path.AddEllipse(-(float) InnerRadius, -(float) InnerRadius, 2*(float) InnerRadius, 2*(float) InnerRadius);
                path.AddPath(GetOutLinePath(), true);

                return path;
            }
        }

        /// <summary>
        /// Gets or sets the list of lobe angles.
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
                    Lobes[i].AddAngle(_angles[i] - Lobes[i].CenterTheta);

                for (int i = 0; i < _angles.Count; i++)
                {
                    PointVector currentOuter = Lobes[i].RightConnectorPoint.PointVector;
                    Angle center = (_angles[(i + 1)%_angles.Count] - _angles[i])/2 + _angles[i];                                               


                    Lobes[i].RightConnectorPoint.MovePoint(currentOuter - currentOuter.Direction + center);
                    Lobes[(i + 1)%Lobes.Length].LeftConnectorPoint.MovePoint(
                        currentOuter - currentOuter.Direction + center);
                }
            }
        }

        /// <summary>
        /// Sets or gets the stator inner radius.
        /// </summary>
        /// <value>
        /// The stator inner radius.
        /// </value>
        public double StatorInnerRadius { set; get; }
        
        /// <summary>
        /// Adds the angle to all the rotor lobes - rotates the rotor
        /// </summary>
        /// <param name="angle">The angle.</param>
        public override void AddAngle(Angle angle)
        {
            if (Lobes == null)
                return;

            foreach (RotorLobe rotorLobe in Lobes)
            {
                rotorLobe.AddAngle(angle);
                rotorLobe.LeftConnectorPoint.AddAngle(angle);
                rotorLobe.RightConnectorPoint.AddAngle(angle);
            }

            Events.FireRotorMoved(this, new EventArgs());
        }
        
        /// <summary>
        /// Checks the dimensions of the rotor, and if there is
        /// an error throw an argument exception.
        /// </summary>
        public void CheckDimensions()
        {
            if (LobeWidth <= 0)
                throw new ArgumentException("Rotor lobe width must be greater then 0");

            if (OuterRadius <= 0)
                throw new ArgumentException("Rotor radius must be greater then 0");

            if (NumLobes <= 1)
                throw new ArgumentException("The rotor must have at least one lobe");

            if (LobeHeight <= 0)
                throw new ArgumentException("Lobe height must be greater then 0");

            if (LobeHeight >= OuterRadius)
                throw new ArgumentException("Lobe height must be less then the radius");

            if (InnerRadius >= (OuterRadius - LobeHeight))
                throw new ArgumentException(
                    "inner Radius must be less then then the difference of the outer radius and lobe height");
        }

        /// <summary>
        /// Copies the femm data from the first lobe to the rest of the lobes
        /// </summary>
        public void CopyLobeFemmData()
        {
            for (int i = 1; i < Lobes.Length; i++)
            {
                Angle center = Lobes[i].CenterTheta;
                Lobes[0].CopyFemmData(Lobes[i]);

                Lobes[i].AddAngle(center - Lobes[0].CenterTheta);
            }
        }

        /// <summary>
        /// Copies the lobe femm data.
        /// </summary>
        /// <param name="copyFrom">The copy from.</param>
        public void CopyLobeFemmData(RotorLobe copyFrom)
        {            
            foreach (var t in Lobes)
            {
                Angle center = t.CenterTheta;
                copyFrom.CopyFemmData(t);

                t.AddAngle(center - copyFrom.CenterTheta);
            }
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Save()
        {
            var rotor = new StringBuilder();

            rotor.AppendLine(NumLobes.ToString(CultureInfo.InvariantCulture));
            rotor.AppendLine(AirGap.ToString(CultureInfo.InvariantCulture));
            rotor.AppendLine(OuterRadius.ToString(CultureInfo.InvariantCulture));
            rotor.AppendLine(InnerRadius.ToString(CultureInfo.InvariantCulture));
            rotor.AppendLine(LobeWidth.ToString(CultureInfo.InvariantCulture));
            rotor.AppendLine(LobeHeight.ToString(CultureInfo.InvariantCulture));
            rotor.AppendLine(AreLobeFreeForm.ToString());

           

            return rotor.ToString();
        }

        /// <summary>
        /// Sets the angle of the rotor and fires rotor move event
        /// </summary>
        /// <param name="angle">The angle.</param>
        public void SetAngleDoMove(Angle angle)
        {
            SetAngleNoMove(angle);
            Events.FireRotorMoved(this, new EventArgs());
        }

        /// <summary>
        /// Sets the angle of the rotor and does not fire rotor move event
        /// </summary>
        /// <param name="angle"></param>
        public void SetAngleNoMove(Angle angle)
        {
            if (Lobes == null)
                return;
            
            for (int index = 0; index < Lobes.Length; index++)
            {
                RotorLobe rotorLobe = Lobes[index];
                Angle centerTheta = rotorLobe.CenterTheta;
                rotorLobe.AddAngle(Angles[index] - rotorLobe.CenterTheta + angle);
                
                rotorLobe.RightConnectorPoint.AddAngle(Angles[index] - centerTheta + angle);                
                Lobes[(index + 1)%Lobes.Length].LeftConnectorPoint = rotorLobe.RightConnectorPoint;
            }
        }

        /// <summary>
        /// Sets the rotor and checks to make sure the inputs are valid.
        /// </summary>
        public void SetRotor()
        {
            CheckDimensions();

            double middleRadius = OuterRadius - LobeHeight;

            //innerArc is the arc angle of the bottom of the lobe (in radians), and is used
            //to make sure that the number of lobes and lobe width are valid inputs.
            var innerArc = new Angle {AngleInRadians = (float) (LobeWidth/middleRadius)};

            //the outer arc is the angle from the outer left corner to the outer right corner.
            var outerArc = new Angle {AngleInRadians = (float) (LobeWidth/OuterRadius)};

            if (innerArc.AngleInRadians*NumLobes >= 2*Math.PI)
                throw new ArgumentException("Rotor lobes overlap");

            SetAngleNoMove(Angle.Zero);

            RotorLobe[] oldLobes = Lobes;
            Lobes = new RotorLobe[NumLobes];

            //angleIncrement is the angle between each tooth.
            var angleIncrement = new Angle {AngleInRadians = (2*(float) Math.PI)/NumLobes};

            //currentAngle is the angle of the current tooth.
            var currentAngle = new Angle {AngleInDegrees = 0};
            
            var tempAngles = new List<Angle>();

            
            for (var i = 0; i < NumLobes; i++)
            {
                var leftPoint =
                    new FemmPoint(new PointVector(OuterRadius - LobeHeight, currentAngle - (angleIncrement/2)), 0);

                var rightPoint =
                    new FemmPoint(new PointVector(OuterRadius - LobeHeight, currentAngle + (angleIncrement/2)), 0);


                var lobe = new RotorLobe(outerArc, innerArc, currentAngle, OuterRadius, middleRadius, leftPoint,
                                         rightPoint, i);

                Lobes[i] = lobe;

                tempAngles.Add(currentAngle);

                currentAngle += angleIncrement;
            }
            
            if (_angles == null || _angles.Count != tempAngles.Count)
                Angles = tempAngles;

            else
                Angles = _angles;

            if (oldLobes == null || oldLobes.Length != Lobes.Length)
            {
                AreLobeFreeForm = false;
                return;
            }

            float translateOld = (float)(_outerRadiusOld - _lobeHeightOld/2);
            float translateNew = (float)(_outerRadius - _lobeHeight/2);

            RotorLobe uniform = null;

            for (int index = 0; index < oldLobes.Length; index++)
            {
                var rotorLobe = oldLobes[index];

                if (AreLobeFreeForm || !rotorLobe.Uniform) 
                {/*
                    var transform = new Matrix();

                    transform.Rotate((-lobe.CenterTheta).AngleInDegrees);
                    transform.Translate(-translateOld, 0, MatrixOrder.Append);
                    transform.Scale((float) (_lobeHeight/_lobeHeightOld), (float) (_lobeWidth/_lobeWidthOld),
                                    MatrixOrder.Append);
                    //transform.Translate((float) (_lobeHeight - _lobeHeightOld)/4, 0, MatrixOrder.Append);
                    transform.Translate(translateNew, 0, MatrixOrder.Append);
                    transform.Rotate(lobe.CenterTheta.AngleInDegrees, MatrixOrder.Append);

                    foreach (var femmData in lobe.FemmData)
                        femmData.Transform(transform);

                    lobe.RightConnectorPoint.Transform(transform);
                    lobe.LeftConnectorPoint.Transform(transform);
                    */
                    
                    Angle center = rotorLobe.CenterTheta;

                    foreach (var point in rotorLobe.FemmPoints)
                    {
                        double diffMag = OuterRadius - point.PointVector.Magnitude;
                        double diffPer = diffMag/_lobeHeightOld;

                        Angle diffAngle = 2* Angle.Diff(center, point.PointVector.Direction);                       
                        float diffPerAngle = diffAngle.AngleInRadians/
                                              _lobeArcOld.AngleInRadians;

                        Angle dir = center;
                        if (point.PointVector.Direction > center)
                            dir = dir - (_lobeArc*diffPerAngle)/2;
                        else
                            dir = dir + (_lobeArc*diffPerAngle)/2;

                        point.MovePoint(new PointVector(_outerRadius - _lobeHeight*diffPer, dir));
                    }
                    
                    foreach (var point in rotorLobe.LeftConnectorPoints)
                    {
                        double diffMag = _outerRadiusOld - point.PointVector.Magnitude;
                        double diffPer = diffMag/_lobeHeightOld;

                        point.MovePoint(new PointVector(_outerRadius - _lobeHeight*diffPer,
                                                           point.PointVector.Direction));
                    }
                    
                    foreach (var point in rotorLobe.RightConnectorPoints)
                    {
                        double diffMag = _outerRadiusOld - point.PointVector.Magnitude;
                        double diffPer = diffMag/_lobeHeightOld;

                        point.MovePoint(new PointVector(_outerRadius - _lobeHeight*diffPer,
                                                           point.PointVector.Direction));
                    }

                    rotorLobe.CopyFemmData(Lobes[index]);
                    rotorLobe.CopyLeftConnectorData(Lobes[index]);
                    rotorLobe.CopyRightConnectorData(Lobes[index]);

                    Lobes[index].Uniform = rotorLobe.Uniform;

                    if (Lobes[index].Uniform && NewlyUniformIndex != index)
                        uniform = Lobes[index];
                }
                
            }

            NewlyUniformIndex = -1;

            if(uniform != null)
            {
                foreach (var rotorLobe in Lobes)
                {
                    if (rotorLobe.Uniform && rotorLobe != uniform)
                    {
                        Angle angle = rotorLobe.CenterTheta;

                        uniform.CopyFemmData(rotorLobe);
                        uniform.CopyLeftConnectorData(rotorLobe);
                        uniform.CopyRightConnectorData(rotorLobe);

                        rotorLobe.AddAngle(angle - uniform.CenterTheta);
                    }
                }
            }

            for (int i = 0; i < NumLobes; i++)
            {
                Angle dir = Lobes[i].CenterTheta +
                            Angle.Diff(Lobes[(i + 1)%NumLobes].CenterTheta, Lobes[i].CenterTheta)/2;

                double mag = Lobes[i].RightConnectorPoint.PointVector.Magnitude;
                Lobes[i].RightConnectorPoint.MovePoint(new PointVector(mag, dir));
                Lobes[(i + 1)%NumLobes].LeftConnectorPoint.MovePoint(new PointVector(mag, dir));
            }

            _lobeHeightOld = _lobeHeight;
            _lobeWidthOld = _lobeWidth;
            _outerRadiusOld = _outerRadius;
        }
    }
}