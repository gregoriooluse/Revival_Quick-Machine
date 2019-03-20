using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class MotorPic : UserControl
    {        
        private ToolStripMenuItem _cent;

        private PointF _rightPointLocation;

        private bool _openContextMenu;

        /// <summary>
        /// Selected stator tooth
        /// </summary>
        private StatorTooth _selectedTooth;

        private RotorLobe _selectedLobe;

        /// <summary>
        /// Selected tooth to click and drag shape.
        /// </summary>
        private StatorTooth _clickDragStatorTooth;

        private RotorLobe _clickDragRotorLobe;

        /// <summary>
        /// Selected tooth to click and drag inverted shape
        /// </summary>
        private StatorTooth _clickDragStatorToothInvert;

        private RotorLobe _clickDragRotorLobeInvert;

        /// <summary>
        /// The Motor
        /// </summary>
        private Motor _motor;

        /// <summary>
        /// Actual Motor Picture
        /// </summary>
        private Bitmap _motorPicture;

        private DataGridView _pointBlock;

        /// <summary>
        /// Previous angle of rotor.
        /// </summary>
        private Angle _prevAngle;

        /// <summary>
        /// flag used to signify when the rotor is being dragged.
        /// </summary>
        private bool _rotorRotate;
        

        private SelectMode _selectMode;

        private Winding _selectedWinding;
        private bool _showCover;
        private bool _showFiring;
        private bool _showPhase;
        private bool _update;

        /// <summary>
        /// Initializes a new instance of the <see cref="MotorPic"/> class.
        /// </summary>
        public MotorPic()
        {
            InitializeComponent();

            _selectMode = SelectMode.Normal;

            _motor = null;

            _prevAngle = new Angle {AngleInDegrees = 0};
            _showCover = false;
            _showPhase = true;
            _showFiring = true;

            _selectedWinding = null;
            _clickDragStatorTooth = null;
            _clickDragStatorToothInvert = null;
            _clickDragRotorLobeInvert = null;
            _clickDragRotorLobe = null;
            _update = true;
            _openContextMenu = true;

            RotorClickRotate = true;
            LockedDown = false;
        }

        public ToolStripMenuItem Cent
        {
            set { _cent = value; }
        }

        public bool RotorClickRotate { get; set; }

        public DataGridView PointBlock
        {
            set { _pointBlock = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether {CC2D43FA-BBC4-448A-9D0B-7B57ADF2655C[units in inches].
        /// </summary>
        /// <value>
        /// {D255958A-8513-4226-94B9-080D98F904A1  <c>true</c> if [units in inches]; otherwise, <c>false</c>.
        /// </value>
        public bool UnitsInInches { get; set; }

        /// <summary>
        /// Gets the transform matrix.
        /// </summary>
        public Matrix TransformMatrix
        {
            get
            {
                var scaleTranslate = new Matrix();

                scaleTranslate.Scale((float) (_motorPictureBox.Width/(_motor.Stator.OuterRadius*2)),
                                     (float) (_motorPictureBox.Height/(_motor.Stator.OuterRadius*2)));

                scaleTranslate.Translate((float) _motorPictureBox.Width/2, (float) _motorPictureBox.Height/2,
                                         MatrixOrder.Append);
                return scaleTranslate;
            }
        }

        public Matrix InverseTransformMatrix
        {
            get
            {
                var scaleTranslate = new Matrix();

                scaleTranslate.Translate((float) -_motorPictureBox.Width/2, (float) -_motorPictureBox.Height/2);

                scaleTranslate.Scale((float) ((_motor.Stator.OuterRadius*2)/_motorPictureBox.Width),
                                     (float) ((_motor.Stator.OuterRadius*2)/_motorPictureBox.Height), MatrixOrder.Append);
                return scaleTranslate;
            }
        }

        public bool LockedDown { get; set; }

        public bool UpdateClick
        {
            set { _update = value; }
        }

        public MainForm MainForm { get; set; }

        public SelectMode SelectMode
        {
            set { _selectMode = value; }
            get { return _selectMode; }
        }

        /// <summary>
        /// Gets or sets the selected winding.
        /// </summary>
        /// <value>
        /// The selected winding.
        /// </value>
        public Winding SelectedWinding
        {
            set { _selectedWinding = value; }
            get { return _selectedWinding; }
        }

        /// <summary>
        /// Sets a value indicating whether [show firing].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show firing]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowFiring
        {
            set
            {
                _showFiring = value;
                Refresh();
            }
        }

        /// <summary>
        /// Sets a value indicating whether [show cover].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show cover]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowCover
        {
            set
            {
                _showCover = value;
                Refresh();
            }
        }

        /// <summary>
        /// Sets the motor.
        /// </summary>
        /// <value>
        /// The motor.
        /// </value>
        public Motor Motor
        {
            set { _motor = value; }
        }

        /// <summary>
        /// Sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        public string Message
        {
            set
            {
                _lblMessage.Text = value;
                _lblMessage.Visible = value != string.Empty;
            }
        }

        /// <summary>
        /// Sets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage
        {
            set
            {
                _lblErrorMessage.Text = value;

                if (value != string.Empty)
                {
                    _lblErrorMessage.Visible = true;
                    _lblMessage.Visible = false;
                }

                else
                    _lblErrorMessage.Visible = false;
            }
        }

        /// <summary>
        /// Sets a value indicating whether [show phase].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show phase]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowPhase
        {
            set
            {
                _showPhase = value;
                Refresh();
            }
        }

        private PointF GetPoint(PointF mouseLocal)
        {
            PointF point = mouseLocal;

            point.X -= (float) _motorPictureBox.Width/2;
            point.Y -= (float) _motorPictureBox.Height/2;

            point.X *= (float) ((_motor.Stator.OuterRadius*2)/_motorPictureBox.Width);
            point.Y *= (float) ((_motor.Stator.OuterRadius*2)/_motorPictureBox.Height);

            point.Y *= -1;

            return point;
        }

        /// <summary>
        /// Handles the Paint event of the _motorPictureBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.PaintEventArgs"/> instance containing the event data.</param>
        private void MotorPicPaint(object sender, PaintEventArgs e)
        {
            if (_motor == null)
            {
                var image = new Bitmap("dplogo.bmp");

                e.Graphics.DrawImage(image, new Point(0, 0));
                return;
            }

            if (_motor.Rotor.Lobes == null || _motor.Stator.Teeth == null || _motor.Windings == null)
            {
                var image = new Bitmap("dplogo.bmp");

                e.Graphics.DrawImage(image, new Point(0, 0));
                return;
            }

            try
            {
                _motor.Rotor.CheckDimensions();
                _motor.Stator.CheckDimensions();

                ErrorMessage = string.Empty;
            }
            catch (ArgumentException exp)
            {
                var image = new Bitmap("dplogo.bmp");

                e.Graphics.DrawImage(image, new Point(0, 0));
                _motorPicture = null;

                ErrorMessage = exp.Message;

                return;
            }

            _motorPicture = new Bitmap(_motorPictureBox.Width, _motorPictureBox.Height);

            using (Graphics graphics = Graphics.FromImage(_motorPicture))
            {
                GraphicsPath rotorPath = _motor.Rotor.Path;
                GraphicsPath statorPath = _motor.Stator.Path;

                rotorPath.Transform(TransformMatrix);
                statorPath.Transform(TransformMatrix);

                graphics.FillPath(Brushes.Gray, rotorPath);
                graphics.FillPath(Brushes.LightGray, statorPath);
                //graphics.DrawPath(new Pen(Brushes.Black), statorPath );

                GraphicsPath rotorFirstLobePath = _motor.Rotor.Lobes[0].GetPath();
                rotorFirstLobePath.Transform(TransformMatrix);

                graphics.FillPath(Brushes.DarkBlue, rotorFirstLobePath);

                foreach (Winding winding in _motor.Windings)
                {
                    GraphicsPath windingPath = winding.Path;
                    //windingPath.Transform(TransformMatrix);
                    //graphics.FillPath(Brushes.White, windingPath);
                    windingPath.Transform(TransformMatrix);

                    graphics.DrawPath(new Pen(Brushes.Gray), windingPath);
                }

                foreach (StatorTooth tooth in _motor.Stator.Teeth)
                {
                    if (_showCover)
                    {
                        // ReSharper disable CompareOfFloatsByEqualityOperator
                        if (tooth.PercentCovered(_motor.Rotor.Lobes) == 0)
                            continue;
                        // ReSharper restore CompareOfFloatsByEqualityOperator

                        GraphicsPath toothPercentCoveredPath =
                            StaticFunctions.GetStringPath(
                                String.Format("{0:0.##}", tooth.PercentCovered(_motor.Rotor.Lobes)),
                                _motorPictureBox.Width, _motorPictureBox.Height, _motor.Stator.OuterRadius, e.Graphics,
                                tooth.CenterVector);

                        graphics.FillPath(
                            tooth.PercentCovered(_motor.Rotor.Lobes) > 0 ? Brushes.DarkBlue : Brushes.DarkRed,
                            toothPercentCoveredPath);
                    }
                }


                if (_showFiring)
                {
                    LinkedListNode<Phase> current = _motor.Phases.Head;

                    while (current != null)
                    {
                        if (current.Value.IsOn)
                        {
                            foreach (LeftWinding winding in current.Value.StartWindings)
                            {
                                GraphicsPath windingPath = winding.Path;
                                windingPath.Transform(TransformMatrix);

                                graphics.FillPath(Brushes.GreenYellow, windingPath);
                            }

                            foreach (RightWinding winding in current.Value.EndWindings)
                            {
                                GraphicsPath windingPath = winding.Path;
                                windingPath.Transform(TransformMatrix);
                                windingPath.FillMode = FillMode.Alternate;

                                graphics.FillPath(Brushes.GreenYellow, windingPath);
                            }
                        }

                        current = current.Next;
                    }
                }


                if (_selectedWinding != null)
                {
                    GraphicsPath windingPath = _selectedWinding.Path;
                    windingPath.Transform(TransformMatrix);

                    graphics.FillPath(Brushes.Green, windingPath);
                }


                if (_showPhase)
                {
                    foreach (Winding winding in _motor.Windings)
                    {
                        if (winding.Phase == null)
                            continue;

                        string wireMag = winding.WindingMag().ToString();

                        if (winding.IsNumTurnsAuto && winding.WireWidth == 0)
                            wireMag = "Error";

                        GraphicsPath windingPhasePath =
                            StaticFunctions.GetStringPath(
                                wireMag + "," + (char) ('A' + winding.Phase.Index),
                                _motorPictureBox.Width,
                                _motorPictureBox.Height, _motor.Stator.OuterRadius, e.Graphics,
                                winding.CenterVector);

                        Brush phaseBrush =
                            new SolidBrush(StaticFunctions.GetColor(0, _motor.Phases.Count - 1, winding.Phase.Index));

                        graphics.FillPath(phaseBrush, windingPhasePath);
                    }
                }

                foreach (DataGridViewRow row in _pointBlock.SelectedRows)
                {
                    string pointS = row.Cells[2].Value.ToString();

                    var rx = new Regex(@"[-]*\d+[\.]*\d*");
                    MatchCollection xy = rx.Matches(pointS);

                    string temp = xy[0].Value;

                    var point = new PointF(float.Parse(xy[0].Value), float.Parse(xy[1].Value)*-1);

                    var pointP = new GraphicsPath();
                    pointP.AddEllipse(point.X - .5f, point.Y - .5f, 1, 1);

                    pointP.Transform(TransformMatrix);

                    graphics.FillPath(Brushes.DarkRed, pointP);
                }
            }

            e.Graphics.DrawImage(_motorPicture, 0, 0);
        }

        /// <summary>
        /// Handles the MouseDown event of the _motorPictureBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void MotorPictureBoxMouseDown(object sender, MouseEventArgs e)
        {
            if(LockedDown)
                return;

            if (!_update)
                return;

            if (_motor == null || _motor.Stator == null || _motor.Rotor == null)
                return;

            if (e.Button == MouseButtons.Right)
            {
                _rightPointLocation = GetPoint(e.Location);
                _clickDragStatorToothInvert = null;

                foreach (var statorTooth in _motor.Stator.Teeth)
                {
                    var tooth = statorTooth.GetPath();
                    tooth.Transform(TransformMatrix);

                    if (tooth.IsVisible(e.Location))
                    {
                        _selectedTooth = statorTooth;
                        _clickDragStatorToothInvert = statorTooth;
                        _shapeToothToolStripMenuItem.Visible = true;

                        if(!statorTooth.Uniform)
                            _makeUniformStatorToothToolStripMenuItem.Visible = true;
                        Cursor = new Cursor(@"DragAndDrop.cur");
                    }
                }

                _clickDragRotorLobeInvert = null;

                foreach (var rotorLobe in _motor.Rotor.Lobes)
                {
                    var lobe = rotorLobe.GetPath();
                    lobe.Transform(TransformMatrix);

                    if (lobe.IsVisible(e.Location))
                    {
                        _selectedLobe = rotorLobe;
                        _shapeLobeToolStripMenuItem.Visible = true;

                        if (!rotorLobe.Uniform)
                            _makeUniformRotorLobeToolStripMenuItem1.Visible = true;
                        if (!RotorClickRotate)
                        {
                            _clickDragRotorLobeInvert = rotorLobe;
                            Cursor = new Cursor(@"DragAndDrop.cur");
                        }
                    }
                }
                GetPoint(e.Location);
                return;
            }
            _rotorRotate = false;
            
            _clickDragStatorTooth = null;
            _clickDragRotorLobe = null;

            if (_selectMode == SelectMode.Normal)
            {
                if (_motor.Stator.Teeth == null || !_motor.Stator.Teeth.Any())
                    return;

                foreach (var statorTooth in _motor.Stator.Teeth)
                {
                    var tooth = statorTooth.GetPath();
                    tooth.Transform(TransformMatrix);

                    if (!tooth.IsVisible(e.Location)) continue;

                    _clickDragStatorTooth = statorTooth;

                    Cursor = new Cursor(@"DragAndDrop.cur");
                    return;
                }

                if (_motor.Rotor.Lobes == null || !_motor.Rotor.Lobes.Any())
                    return;

                for (int i = 0; i < _motor.Rotor.Lobes.Count(); i++)
                {
                    GraphicsPath lobe = _motor.Rotor.Lobes[i].GetPath();
                    lobe.Transform(TransformMatrix);

                    if (lobe.IsVisible(e.Location))
                    {
                        if (RotorClickRotate)
                        {

                            _rotorRotate = true;

                            // center the point so that the angle is relative to the
                            // center of the rotor which is on the center of the page
                            float x = e.X - _motorPictureBox.Width/2.0f;
                            float y = e.Y - _motorPictureBox.Height/2.0f;

                            // ReSharper disable CompareOfFloatsByEqualityOperator
                            if (x == 0)
                                _prevAngle.AngleInDegrees = y > 0 ? 90 : 270;
                                // ReSharper restore CompareOfFloatsByEqualityOperator

                            else
                                _prevAngle = new Angle {AngleInRadians = (float) Math.Atan(y/x)};

                            //This give you the true angle relative to the x axis
                            if (x < 0 && y > 0)
                                _prevAngle.AngleInDegrees -= 180;
                            else if (x < 0 && y <= 0)
                                _prevAngle.AngleInDegrees += 180;

                            return;
                        }

                        _clickDragRotorLobe = _motor.Rotor.Lobes[i];
                        Cursor = new Cursor(@"DragAndDrop.cur");
                        return;
                    }
                }


                for (int i = 0; i < _motor.Windings.Count; i++)
                {
                    GraphicsPath windingPath = _motor.Windings[i].Path;
                    windingPath.Transform(TransformMatrix);

                    if (windingPath.IsVisible(e.Location))
                    {
                        if (_motor.Windings[i] == _selectedWinding)
                        {                            
                            _motor.IndexOfWindingInEdit = -1;
                            QuickMotorV2.Events.FireWindingUnSelected(this,
                                                                      new Events.WindingSelectEventArgs(_selectedWinding));

                            _selectedWinding = null;

                        }

                        else
                        {
                            _selectedWinding = _motor.Windings[i];
                            _motor.IndexOfWindingInEdit = i;

                            QuickMotorV2.Events.FireWindingSelected(this,
                                                                    new Events.WindingSelectEventArgs(_selectedWinding));
                        }
                    }
                }
            }

            else if (_selectMode == SelectMode.Point)
            {
                PointVector mousePoint = new PointVector(GetPoint(e.Location));

                var pointsRotor = new List<FemmPoint>();

                pointsRotor = _motor.Rotor.FemmPoints;

                double minDistanceRotor = double.MaxValue;
                int indexRotor = 0;

                for (int i = 0; i < pointsRotor.Count; i++)
                {
                    if (PointVector.Distance(pointsRotor[i].PointVector, mousePoint) < minDistanceRotor)
                    {
                        minDistanceRotor = PointVector.Distance(pointsRotor[i].PointVector, mousePoint);
                        indexRotor = i;
                    }
                }

                List<FemmPoint> pointsStator = _motor.Stator.FemmPoints;

                double minDistnaceStator = double.MaxValue;
                int indexStator = 0;

                for (int i = 0; i < pointsStator.Count; i++)
                {
                    if (PointVector.Distance(pointsStator[i].PointVector, mousePoint) < minDistanceRotor)
                    {
                        minDistnaceStator = PointVector.Distance(pointsStator[i].PointVector, mousePoint);
                        indexStator = i;
                    }
                }

                FemmGroup group = FemmGroup.Rotor;
                int index = indexRotor;

                if (minDistanceRotor > minDistnaceStator)
                {
                    index = indexStator;
                    group = FemmGroup.Stator;
                }

                QuickMotorV2.Events.FireMotorClicked(this,
                                                     new Events.MotorClickEventArgs(mousePoint.Point, SelectMode.Point,
                                                                                    group, index));
            }

            else
            {
                FemmGroup group = FemmGroup.Rotor;
                int index = 0;

                PointF point = GetPoint(e.Location);

                if (_motor.Stator.Path.IsVisible(point))
                {
                    group = FemmGroup.Stator;

                    for (int i = 0; i < _motor.Stator.Teeth.Length; i++)
                    {
                        if (_motor.Stator.Teeth[i].WindingLeft.Path.IsVisible(point))
                            index = 2*i + 1;

                        else if (_motor.Stator.Teeth[i].WindingRight.Path.IsVisible(point))
                            index = 2*i + 2;
                    }

                    index++;
                }

                if (index == 0 && _motor.Rotor.Path.IsVisible(e.Location))
                    group = FemmGroup.Boundary;

                QuickMotorV2.Events.FireMotorClicked(this,
                                                     new Events.MotorClickEventArgs(point, SelectMode.Block, group,
                                                                                    index));
            }
        }

        /// <summary>
        /// Handles the MouseMove event of the _motorPictureBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void MotorPictureBoxMouseMove(object sender, MouseEventArgs e)
        {
            if(LockedDown)
                return;
            
            _openContextMenu = true;
            if (_clickDragStatorTooth != null)
            {
                foreach (var statorTooth in _motor.Stator.Teeth)
                {
                    var tooth = statorTooth.GetPath();
                    tooth.Transform(TransformMatrix);

                    if (!tooth.IsVisible(e.Location)) continue;

                    Cursor = new Cursor(@"DragAndDrop.cur");
                    return;
                }

                Cursor = Cursors.No;
                return;

            }
            
            if (_clickDragStatorToothInvert != null)
            {
                foreach (var statorTooth in _motor.Stator.Teeth)
                {
                    var tooth = statorTooth.GetPath();
                    tooth.Transform(TransformMatrix);

                    _openContextMenu = statorTooth.Index == _clickDragStatorToothInvert.Index;

                    if (!tooth.IsVisible(e.Location)) continue;
                    
                    Cursor = new Cursor(@"DragAndDrop.cur");

                    return;
                }

                Cursor = Cursors.No;
                return;

            }

            if (_clickDragRotorLobe != null)
            {
                foreach (var rotorLobe in _motor.Rotor.Lobes)
                {
                    var lobe = rotorLobe.GetPath();
                    lobe.Transform(TransformMatrix);

                    if (!lobe.IsVisible(e.Location)) continue;

                    Cursor = new Cursor(@"DragAndDrop.cur");
                    return;
                }

                Cursor = Cursors.No;
                return;

            }
            
            if (_clickDragRotorLobeInvert != null)
            {
                foreach (var rotorLobe in _motor.Rotor.Lobes)
                {
                    var lobe = rotorLobe.GetPath();
                    lobe.Transform(TransformMatrix);

                    _openContextMenu = rotorLobe == _clickDragRotorLobeInvert;;

                    if (!lobe.IsVisible(e.Location)) continue;
                    
                    Cursor = new Cursor(@"DragAndDrop.cur");

                    return;
                }

                Cursor = Cursors.No;
                return;

            }

           if (!_update)
                return;

            if (_motor == null || _motor.Stator == null)
                return;

            PointF point = GetPoint(e.Location);

            float scale = 1;

            if (!_cent.Checked)
                scale = 0.394f;

            _lblPos.Text = "Position (" + String.Format("{0:0.##}", point.X*scale) + ", " +
                           String.Format("{0:0.##}", point.Y*scale) + ")";


            if (_rotorRotate)
            {
                // center point
                float x = e.X - _motorPictureBox.Width/2.0f;
                float y = e.Y - _motorPictureBox.Height/2.0f;

                var angle = new Angle();

                // ReSharper disable CompareOfFloatsByEqualityOperator
                if (x == 0)
                    angle.AngleInDegrees = y > 0 ? 90 : 270;
                    // ReSharper restore CompareOfFloatsByEqualityOperator


                else
                    angle = new Angle {AngleInRadians = (float) Math.Atan(y/x)};

                if (x < 0 && y > 0)
                    angle.AngleInDegrees -= 180;
                else if (x < 0 && y <= 0)
                    angle.AngleInDegrees += 180;

                Angle diff = Angle.Diff(_prevAngle, angle);

                if (angle < _prevAngle)
                    diff.AngleInRadians = (float) (2*Math.PI) - diff.AngleInRadians;

                _motor.Rotor.SetAngleDoMove(_motor.Rotor.Angle - diff);

                _prevAngle = angle;

                Refresh();

                return;
            }
        }

        /// <summary>
        /// Handles the MouseUp event of the _motorPictureBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void MotorPictureBoxMouseUp(object sender, MouseEventArgs e)
        {
            if(LockedDown)
                return;

            Cursor = Cursors.Default;

            if (_clickDragStatorTooth != null)
            {
                foreach (var statorTooth in _motor.Stator.Teeth)
                {
                    var tooth = statorTooth.GetPath();
                    tooth.Transform(TransformMatrix);

                    if (!tooth.IsVisible(e.Location)) continue;

                    Angle prev = statorTooth.CenterTheta;

                    // if the copy tooth is the same tooth, then return
                    if (prev == _clickDragStatorTooth.CenterTheta)
                        break;

                    _clickDragStatorTooth.CopyFemmData(statorTooth);
                    _clickDragStatorTooth.CopyLeftConnectorData(statorTooth);
                    _clickDragStatorTooth.CopyRightConnectorData(statorTooth);
                    statorTooth.AddAngle(prev - _clickDragStatorTooth.CenterTheta);
                    statorTooth.Uniform = _clickDragStatorTooth.Uniform;

                    var nextTooth = _motor.Stator.Teeth[(statorTooth.Index + 1)%_motor.Stator.NumTeeth];

                    int index = statorTooth.Index - 1;
                    if(index == -1)
                        index = _motor.Stator.NumTeeth - 1;
                    
                    var prevTooth = _motor.Stator.Teeth[index];

                    prevTooth.WindingRight.OuterPoint.PointVector =
                        new PointVector(_clickDragStatorTooth.WindingLeft.OuterPoint.PointVector.Magnitude,
                                        prevTooth.WindingRight.OuterPoint.PointVector.Direction);
                    prevTooth.WindingRight.InnerPoint.PointVector = 
                        new PointVector(_clickDragStatorTooth.WindingLeft.InnerPoint.PointVector.Magnitude,
                                        prevTooth.WindingRight.InnerPoint.PointVector.Direction);

                    nextTooth.WindingLeft.OuterPoint.PointVector =
                        new PointVector(_clickDragStatorTooth.WindingRight.OuterPoint.PointVector.Magnitude,
                                        nextTooth.WindingLeft.OuterPoint.PointVector.Direction);
                    nextTooth.WindingLeft.InnerPoint.PointVector = 
                        new PointVector(_clickDragStatorTooth.WindingRight.InnerPoint.PointVector.Magnitude,
                                        nextTooth.WindingLeft.InnerPoint.PointVector.Direction);
                }
            }

            if (_clickDragStatorToothInvert != null)
            {
                foreach (var statorTooth in _motor.Stator.Teeth)
                {
                    var tooth = statorTooth.GetPath();
                    tooth.Transform(TransformMatrix);

                    if (!tooth.IsVisible(e.Location)) continue;

                    Angle prev = statorTooth.CenterTheta;

                    // if the copy tooth is the same tooth, then return
                    if (prev == _clickDragStatorToothInvert.CenterTheta)
                        break;

                    _clickDragStatorToothInvert.CopyFemmDataInvert(statorTooth);
                    _clickDragStatorToothInvert.CopyLeftConnectorDataInvert(statorTooth);
                    _clickDragStatorToothInvert.CopyRightConnectorDataInvert(statorTooth);
                    statorTooth.AddAngle(prev - _clickDragStatorToothInvert.CenterTheta);
                    statorTooth.Uniform = _clickDragStatorToothInvert.Uniform;

                    var nextTooth = _motor.Stator.Teeth[(statorTooth.Index + 1)%_motor.Stator.NumTeeth];

                    int index = statorTooth.Index - 1;
                    if(index == -1)
                        index = _motor.Stator.NumTeeth - 1;
                    
                    var prevTooth = _motor.Stator.Teeth[index];

                    prevTooth.WindingRight.OuterPoint.PointVector =
                        new PointVector(statorTooth.WindingLeft.OuterPoint.PointVector.Magnitude,
                                        prevTooth.WindingRight.OuterPoint.PointVector.Direction);
                    prevTooth.WindingRight.InnerPoint.PointVector = 
                        new PointVector(statorTooth.WindingLeft.InnerPoint.PointVector.Magnitude,
                                        prevTooth.WindingRight.InnerPoint.PointVector.Direction);

                    nextTooth.WindingLeft.OuterPoint.PointVector =
                        new PointVector(statorTooth.WindingRight.OuterPoint.PointVector.Magnitude,
                                        nextTooth.WindingLeft.OuterPoint.PointVector.Direction);
                    nextTooth.WindingLeft.InnerPoint.PointVector = 
                        new PointVector(statorTooth.WindingRight.InnerPoint.PointVector.Magnitude,
                                        nextTooth.WindingLeft.InnerPoint.PointVector.Direction);
                }
            }
            _clickDragStatorToothInvert = null;
            _clickDragStatorTooth = null;

            if (_clickDragRotorLobe != null)
            {
                for (int i = 0; i < _motor.Rotor.Lobes.Length; i++)
                {
                    var rotorLobe = _motor.Rotor.Lobes[i];
                    var lobe = rotorLobe.GetPath();
                    lobe.Transform(TransformMatrix);

                    if (!lobe.IsVisible(e.Location)) continue;

                    Angle prev = rotorLobe.CenterTheta;

                    // if the copy tooth is the same tooth, then return
                    if (prev == _clickDragRotorLobe.CenterTheta)
                        break;

                    _clickDragRotorLobe.CopyFemmData(rotorLobe);
                    _clickDragRotorLobe.CopyLeftConnectorData(rotorLobe);
                    _clickDragRotorLobe.CopyRightConnectorData(rotorLobe);
                    rotorLobe.AddAngle(prev - _clickDragRotorLobe.CenterTheta);
                    rotorLobe.Uniform = _clickDragRotorLobe.Uniform;
                    
                    var nextLobe = _motor.Rotor.Lobes[(i + 1)%_motor.Rotor.NumLobes];

                    int index = i - 1;
                    if (index == -1)
                        index = _motor.Rotor.NumLobes - 1;

                    var prevLobe = _motor.Rotor.Lobes[index];

                    nextLobe.LeftConnectorPoint.MovePoint(
                        new PointVector(_clickDragRotorLobe.LeftConnectorPoint.PointVector.Magnitude,
                                        nextLobe.LeftConnectorPoint.PointVector.Direction));

                    prevLobe.RightConnectorPoint.MovePoint(
                        new PointVector(_clickDragRotorLobe.RightConnectorPoint.PointVector.Magnitude,
                                        prevLobe.RightConnectorPoint.PointVector.Direction));
                }
            }

            if (_clickDragRotorLobeInvert != null)
            {
                for (int i = 0; i < _motor.Rotor.Lobes.Length; i++)
                {
                    var rotorLobe = _motor.Rotor.Lobes[i];
                    var lobe = rotorLobe.GetPath();
                    lobe.Transform(TransformMatrix);

                    if (!lobe.IsVisible(e.Location)) continue;

                    Angle prev = rotorLobe.CenterTheta;

                    // if the copy tooth is the same tooth, then return
                    if (prev == _clickDragRotorLobeInvert.CenterTheta)
                        break;

                    _clickDragRotorLobeInvert.CopyFemmDataInvert(rotorLobe);
                    _clickDragRotorLobeInvert.CopyLeftConnectorDataInvert(rotorLobe);
                    _clickDragRotorLobeInvert.CopyRightConnectorDataInvert(rotorLobe);
                    rotorLobe.AddAngle(prev - _clickDragRotorLobeInvert.CenterTheta);
                    rotorLobe.Uniform = _clickDragRotorLobeInvert.Uniform;

                    var nextLobe = _motor.Rotor.Lobes[(i + 1)%_motor.Rotor.NumLobes];

                    int index = i - 1;
                    if (index == -1)
                        index = _motor.Rotor.NumLobes - 1;

                    var prevLobe = _motor.Rotor.Lobes[index];

                    nextLobe.LeftConnectorPoint.MovePoint(
                        new PointVector(rotorLobe.LeftConnectorPoint.PointVector.Magnitude,
                                        nextLobe.LeftConnectorPoint.PointVector.Direction));

                    prevLobe.RightConnectorPoint.MovePoint(
                        new PointVector(rotorLobe.RightConnectorPoint.PointVector.Magnitude,
                                        prevLobe.RightConnectorPoint.PointVector.Direction));
                }
            }
            _clickDragRotorLobeInvert = null;
            _clickDragRotorLobe = null;

            _rotorRotate = false;

            Refresh();
        }

        /// <summary>
        /// Handles the Resize event of the _motorPictureBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MotorPictureBoxResize(object sender, EventArgs e)
        {
            if(LockedDown)
                return;
            Refresh();
        }

        /// <summary>
        /// Handles the Load event of the MotorPic control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MotorPicLoad(object sender, EventArgs e)
        {
            QuickMotorV2.Events.MotorReadyToDraw += MotorReadToDraw;
            QuickMotorV2.Events.RotorMoved += RotorChanged;
        }

        /// <summary>
        /// Motors the read to draw.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MotorReadToDraw(object sender, EventArgs e)
        {
            if (LockedDown)
                return;

            if (_selectedWinding != null && _motor.Stator.Teeth.Count() > _selectedWinding.Index)
            {
                _selectedWinding = _motor.Windings[_motor.IndexOfWindingInEdit];
                QuickMotorV2.Events.FireWindingSelected(this, new Events.WindingSelectEventArgs(_selectedWinding));
            }
            else
            {
                _selectedWinding = null;
                _motor.IndexOfWindingInEdit = -1;
                QuickMotorV2.Events.FireWindingUnSelected(this, new Events.WindingSelectEventArgs(_selectedWinding));
            }
            Refresh();
        }

        /// <summary>
        /// Handles the rotor changed event
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void RotorChanged(object sender, EventArgs e)
        {
            if(LockedDown)
                return;
            
            _txtRotorAngle.Text = _motor.Rotor.Angle.AngleInDegrees.ToString();
            Refresh();
        }

        /// <summary>
        /// Handles the Click event of the _setAngle control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void SetAngleClick(object sender, EventArgs e)
        {
            if (LockedDown)
                return;

            float temp;

            if (!float.TryParse(_txtRotorAngle.Text, out temp))
            {
                MessageBox.Show(@"Please enter a valid angle");
                return;
            }

            _motor.Rotor.SetAngleDoMove(new Angle {AngleInDegrees = temp});

            Refresh();
        }

        private void _selectPointContextMenuItem_Click(object sender, EventArgs e)
        {
            if(LockedDown)
                return;
            
            if (_motor == null || _motor.Rotor == null || _motor.Stator == null || _motor.Rotor.Lobes == null || _motor.Stator.Teeth == null)
                return;

            PointVector mousePoint = new PointVector(_rightPointLocation);

            List<FemmPoint> pointsRotor = _motor.Rotor.FemmPoints;

            double minDistanceRotor = double.MaxValue;
            int indexRotor = 0;

            for (int i = 0; i < pointsRotor.Count; i++)
            {
                if (PointVector.Distance(mousePoint, pointsRotor[i].PointVector) < minDistanceRotor)
                {
                    minDistanceRotor = PointVector.Distance(mousePoint, pointsRotor[i].PointVector);
                    indexRotor = i;
                }
            }

            List<FemmPoint> pointsStator = _motor.Stator.FemmPoints;

            double minDistnaceStator = double.MaxValue;
            int indexStator = 0;

            for (int i = 0; i < pointsStator.Count; i++)
            {
                if (PointVector.Distance(mousePoint, pointsStator[i].PointVector) < minDistnaceStator)
                {
                    minDistnaceStator = PointVector.Distance(mousePoint, pointsStator[i].PointVector);
                    indexStator = i;
                }
            }

            FemmGroup group = FemmGroup.Rotor;
            int index = indexRotor;

            if (minDistanceRotor > minDistnaceStator)
            {
                index = indexStator;
                group = FemmGroup.Stator;
            }

            QuickMotorV2.Events.FireMotorClicked(this, new Events.MotorClickEventArgs(mousePoint.Point, SelectMode.Point, group, index));
             
        }

        private void _selectBlockContextMenuItem_Click(object sender, EventArgs e)
        {
            if(LockedDown)
                return;
            
            if (_motor == null || _motor.Rotor == null || _motor.Stator == null || _motor.Rotor.Lobes == null || _motor.Stator.Teeth == null)
                return;

            FemmGroup group = FemmGroup.Rotor;
            int index = 0;

            PointF point = _rightPointLocation;

            if (_motor.Stator.Path.IsVisible(point))
            {
                group = FemmGroup.Stator;
                index = 1;
            }

            int numTeeth = _motor.Stator.Teeth.Length;

            for (int i = 0; i < _motor.Stator.Teeth.Length; i++)
            {
                if (_motor.Stator.Teeth[i].WindingLeft.Path.IsVisible(point))
                {
                    group = FemmGroup.Stator;
                    index = 2 * ((numTeeth - i) % numTeeth)  + 3;
                }

                else if (_motor.Stator.Teeth[i].WindingRight.Path.IsVisible(point))
                {
                    group = FemmGroup.Stator;
                    index = 2 * ((numTeeth - i) % numTeeth) + 2;


                }
            }
            if (group == FemmGroup.Rotor && !_motor.Rotor.Path.IsVisible(_rightPointLocation))
                group = FemmGroup.Boundary;

            QuickMotorV2.Events.FireMotorClicked(this, new Events.MotorClickEventArgs(point, SelectMode.Block, group, index));
             
        }

        /// <summary>
        /// Handles the Closed event of the _selectContextMenu control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.ToolStripDropDownClosedEventArgs"/> instance containing the event data.</param>
        private void SelectContextMenuClosed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            if(LockedDown)
                return;

            _shapeToothToolStripMenuItem.Visible = false;
            _shapeLobeToolStripMenuItem.Visible = false;
            _makeUniformRotorLobeToolStripMenuItem1.Visible = false;
            _makeUniformStatorToothToolStripMenuItem.Visible = false;
        }


        /// <summary>
        /// Handles the Click event of the _shapeToothToolStripMenuItem control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ShapeToothToolStripMenuItemClick(object sender, EventArgs e)
        {
            if(LockedDown)
                return;

            using (var file = new StreamWriter("shapeToothTemp.mot"))
            {
                file.Write(MainForm.FormToString());
            }

            using (
                var objectShape =
                    new ObjectShape<SharedFemmStator>(
                        new List<SymmetricFemmObjectShared<SharedFemmStator>> { _selectedTooth }, _motor, UnitsInInches))
            {
                _selectedTooth.Uniform = false;
                
                DialogResult results = objectShape.ShowDialog();

                _selectedTooth.Uniform = results != DialogResult.OK;

                if(results != DialogResult.OK)
                {
                    MainForm.LoadMotor("shapeToothTemp.mot");
                }

                Refresh();
            }
        }

        private void _selectContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(LockedDown)
                return;
            
            e.Cancel = !_openContextMenu;

            _openContextMenu = true;
        }

        private void _shapeLobeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(LockedDown)
                return;

             using (var file = new StreamWriter("shapeLobeTemp.mot"))
            {
                file.Write(MainForm.FormToString());
            }

            using (
                var objectShape =
                    new ObjectShape<SharedFemmRotor>(
                        new List<SymmetricFemmObjectShared<SharedFemmRotor>> { _selectedLobe }, _motor, UnitsInInches))
            {
                _selectedLobe.Uniform = false;
                
                DialogResult results = objectShape.ShowDialog();

                if(results != DialogResult.OK)
                {
                    MainForm.LoadMotor("shapeLobeTemp.mot");
                }

                _selectedLobe.Uniform = results != DialogResult.OK;

                Refresh();
            }
        }

        private void _makeUniformStatorToothToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(LockedDown)
                return;

            _selectedTooth.Uniform = true;
            _motor.Stator.NewlyUniformIndex = _selectedTooth.Index;
            QuickMotorV2.Events.FireInputChangeFinished(this, new EventArgs());
        }

        private void makeUniformRotorLobeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if(LockedDown)
                return;

            _selectedLobe.Uniform = true;
            _motor.Rotor.NewlyUniformIndex = _selectedLobe.Index;
            QuickMotorV2.Events.FireInputChangeFinished(this, new EventArgs());
        }
    }
}