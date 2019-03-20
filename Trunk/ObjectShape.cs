using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class ObjectShape<T> : Form
    {
        /// <summary>
        /// The different select modes.
        /// </summary>
        public enum SelectMode
        {
            Select,
            Zoom,
            Pan
        }

        private bool _updatePointArcs;

        private FemmArcLine _selectedArc;
        private FemmPoint _selectedPoint;

        /// <summary>
        /// List of snap points
        /// </summary>
        private PointF[] _snapPoints; 
        
        /// <summary>
        /// Determines which select mode is pressed
        /// </summary>
        private SelectMode _selectMode;

        /// <summary>
        /// Previous point used by the pan and draw zoom mechanisms.
        /// </summary>
        private PointF _previousPoint;

        /// <summary>
        /// Current point used by the pen and draw zoom mechanisms. 
        /// </summary>
        private PointF _currentPoint;

        /// <summary>
        /// The motor
        /// </summary>
        private readonly Motor _motor;

        /// <summary>
        /// Set to true if a mouse button is down.
        /// </summary>
        private bool _mouseDown;

        /// <summary>
        /// The object to shape
        /// </summary>
        private readonly List<SymmetricFemmObjectShared<T>> _femmObjects;
        
        /// <summary>
        /// Points to the point that is to be deleted
        /// or the arc that is to be interpolated.
        /// You have to have the _movePointArc, and
        /// the _deleteAddPoint, because the contextMenuClosing
        /// method is called before the interpolate or
        /// delete methods are called
        /// </summary>
        private FemmData _deleteAddPoint;

        /// <summary>
        /// Points to the selected point that is being moved
        /// or the arc that is being adjusted
        /// </summary>
        private FemmData _movePointArc;

        /// <summary>
        /// Transform Matrix
        /// </summary>
        private Matrix _transformMatrix;

        /// <summary>
        /// Initializes a new instance of the <see cref="ObjectShape&lt;T&gt;"/> class.
        /// </summary>
        /// <param name="femmObject">List of teeth or lobes.</param>
        /// <param name="motor">The motor.</param>
        /// <param name="inches">if set to <c>true</c> [inches].</param>
        public ObjectShape(List<SymmetricFemmObjectShared<T>> femmObject, Motor motor, bool inches)
        {
            InitializeComponent();
            
            QuickMotorV2.Events.ShapeInputChangedEvent += InputChanged;
            QuickMotorV2.Events.InputChangedEvent += InputChanged;

            _femmObjects = femmObject;
            _motor = motor;

            _updatePointArcs = true;

            _movePointArc = null;
            _deleteAddPoint = null;

            _selectMode = SelectMode.Select;
            _mouseDown = false;

            _angleInputControl.BindingSource = this;
            _radiusInputControl.BindingSource = this;

            _angleInputControl.Value = 360.0/(_motor.Stator.NumTeeth*3);
            SnapGridAngle = 360.0/(_motor.Stator.NumTeeth*3);

            SnapGridRadius = _motor.Stator.OuterRadius/10;
            
            if (inches)
            {
                _radiusInputControl.Units = "in";
                _radiusInputControl.ConvertFactor = 2.54;
                _radiusInputControl.Value = _motor.Stator.OuterRadius/25.4;
                _radiusInputControl.UpdateSourceFromValue();
            }
            else
            {
                _radiusInputControl.Units = "cm";
                _radiusInputControl.ConvertFactor = 1;
                _radiusInputControl.Value = _motor.Stator.OuterRadius/10;
                _radiusInputControl.UpdateSourceFromValue();
            }

            InputChanged(this, new Events.InputChangedEventArgs(1, "test"));

            FitToolStripButtonClick(this, new EventArgs());
        }

        /// <summary>
        /// Angle increment for the snap grid
        /// </summary>
        public double SnapGridAngle { get; set; }

        /// <summary>
        /// Radius increment for the snap grid
        /// </summary>
        public double SnapGridRadius { get; set; }

        /// <summary>
        /// Paints the picture box -- displays the centered object
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.PaintEventArgs"/> instance containing the event data.</param>
        private void PictureBoxPaint(object sender, PaintEventArgs e)
        {
            if (_femmObjects == null || _motor == null)
                return;

            if (_chkSnapGridOn.Checked)
            {
                var radius = (float) SnapGridRadius;

                while (radius <= _motor.Stator.OuterRadius)
                {
                    var circle = new GraphicsPath();
                    circle.AddEllipse(-radius, -radius, 2*radius, 2*radius);

                    circle.Transform(_transformMatrix);

                    e.Graphics.DrawPath(new Pen(Brushes.LightGray), circle);

                    radius += (float) SnapGridRadius;
                }

                for (float angle = 0; angle < 360; angle += (float) SnapGridAngle)
                {
                    var line = new GraphicsPath();

                    var temp = new PointVector(_motor.Stator.OuterRadius, new Angle {AngleInDegrees = angle});
                    line.AddLine(new PointF(0, 0), temp.Point);

                    line.Transform(_transformMatrix);
                    e.Graphics.DrawPath(new Pen(Brushes.LightGray), line);
                }
            }

            GraphicsPath stator = _motor.Stator.Path;
            GraphicsPath rotor = _motor.Rotor.Path;

            stator.Transform(_transformMatrix);
            rotor.Transform(_transformMatrix);

            e.Graphics.DrawPath(new Pen(Brushes.Gray), stator);
            e.Graphics.DrawPath(new Pen(Brushes.Gray), rotor);

            foreach (var winding in _motor.Windings)
            {
                GraphicsPath windingPath = winding.Path;
                windingPath.Transform(_transformMatrix);

                e.Graphics.DrawPath(new Pen(Brushes.Gray), windingPath);
            }

            // Add the outline of the object to the path
            GraphicsPath path = _femmObjects[0].GetOutLinePath();
            path.Transform(_transformMatrix);

            e.Graphics.DrawPath(new Pen(Brushes.Black), path);

            // Add each select path to the path
            foreach (FemmData femmData in _femmObjects[0].FemmData)
            {
                if (femmData is FemmArcLine)
                    e.Graphics.FillPath(Brushes.Blue, femmData.SelectPath(_transformMatrix));
                else
                    e.Graphics.FillPath(Brushes.Red, femmData.SelectPath(_transformMatrix));
            }

            foreach (var point in _femmObjects[0].RightConnectorPoints)
                e.Graphics.FillPath(Brushes.Red, point.SelectPath(_transformMatrix));

            foreach (var point in _femmObjects[0].LeftConnectorPoints)
                e.Graphics.FillPath(Brushes.Red, point.SelectPath(_transformMatrix));

            foreach (var point in _femmObjects[0].RightConnectorArchLines)
            {
                if (_femmObjects[0].IsPointValid(point))
                    e.Graphics.FillPath(Brushes.Blue, point.SelectPath(_transformMatrix));
            }

            foreach (var point in _femmObjects[0].LeftConnectorArchLines)
            {
                if (_femmObjects[0].IsPointValid(point))
                    e.Graphics.FillPath(Brushes.Blue, point.SelectPath(_transformMatrix));
            }

            FemmData selected = null;

            if (_selectedPoint != null)
                selected = _selectedPoint;

            else if (_selectedArc != null)
                selected = _selectedArc;

            if (selected != null)
            {
                path = selected.SelectPath(_transformMatrix);
                e.Graphics.FillPath(Brushes.Green, path);
            }

            if (_selectMode == SelectMode.Zoom && _mouseDown)
                e.Graphics.DrawRectangle(new Pen(Brushes.Black), Math.Min(_previousPoint.X, _currentPoint.X),
                                         Math.Min(_previousPoint.Y, _currentPoint.Y),
                                         Math.Abs(_previousPoint.X - _currentPoint.X),
                                         Math.Abs(_previousPoint.Y - _currentPoint.Y));

            if (_updatePointArcs)
                UpdatePointsArcs();
            else
                _updatePointArcs = true;



            for (int index = 0; index < _pointsDataGridView.Rows.Count; index++)
            {
                DataGridViewRow rows = _pointsDataGridView.Rows[index];
                var point = (FemmPoint) rows.Cells[_pointDataViewColumn.Index].Value;

                path = GetStringPath((index+1).ToString(CultureInfo.InvariantCulture), e.Graphics, point.PointVector);

                e.Graphics.DrawPath(new Pen(Brushes.Black), path);
            }


            for (int index = 0; index < _arcDataGridView.Rows.Count; index++)
            {
                DataGridViewRow rows = _arcDataGridView.Rows[index];
                var arc = (FemmArcLine) rows.Cells[_arcDataGridViewColumn.Index].Value;

                path = GetStringPath((index+1).ToString(CultureInfo.InvariantCulture), e.Graphics, arc.MidPoint);

                e.Graphics.DrawPath(new Pen(Brushes.Black), path);
            }
        }

        private GraphicsPath GetStringPath(string value, Graphics graphics, PointVector center)
        {
            var stringPath = new GraphicsPath();
            var font = new Font(new FontFamily("Times New Roman"), 16, FontStyle.Regular);

            // Add the string to the path.
            stringPath.AddString(value, new FontFamily("Times New Roman"),
                                 (int) FontStyle.Bold, 16, new Point(0, 0), StringFormat.GenericDefault);

            SizeF size = graphics.MeasureString(value, font);

            var transformMatrix = new Matrix();

            transformMatrix.Translate(-size.Width/2.53f, -size.Height/2.53f);

            var point = new GraphicsPath();
            point.AddLine(center.Point, center.Point);
            point.Transform(_transformMatrix);

            center = new PointVector(point.GetLastPoint());
            transformMatrix.Translate(center.X + 10, center.Y, MatrixOrder.Append);

            stringPath.Transform(transformMatrix);

            return stringPath;            
        }

        private void UpdatePointsArcs()
        {
            _pointsDataGridView.Rows.Clear();
            _arcDataGridView.Rows.Clear();

            int arcCount = 0;
            int pointCount = 0;            

            foreach (var arc in _femmObjects[0].LeftConnectorArchLines)
            {
                if (!_femmObjects[0].IsPointValid(arc))
                    continue;

                _arcDataGridView.Rows.Add(new DataGridViewRow());
                _arcDataGridView[_arcAngleDataGridView.Index, arcCount].Value = arc.ArcAngle;

                _arcDataGridView[_arcDataGridViewColumn.Index, arcCount].Value = arc;
                _arcDataGridView[_idArcsDataGridViewColumn.Index, arcCount].Value = arcCount + 1;

                arcCount++;
            }

            foreach (var point in _femmObjects[0].LeftConnectorPoints)
            {
                _pointsDataGridView.Rows.Add(new DataGridViewRow());
                _pointsDataGridView[_xDataGridViewColumn.Index, pointCount].Value = point.X;
                _pointsDataGridView[_yDataGridViewColumn.Index, pointCount].Value = point.Y;
                _pointsDataGridView[_angleDataGridViewColumn.Index, pointCount].Value =
                    point.PointVector.Direction.AngleInDegrees;
                _pointsDataGridView[_radiusDataGridViewColumn.Index, pointCount].Value = point.PointVector.Magnitude;
                _pointsDataGridView[_pointDataViewColumn.Index, pointCount].Value = point;
                _pointsDataGridView[_idPointsDataGridViewColumn.Index, pointCount].Value = pointCount + 1;

                pointCount++;
            }

            // Add each select path to the path
            foreach (FemmData femmData in _femmObjects[0].FemmData)
            {
                if (femmData is FemmArcLine)
                {
                    var arc = (FemmArcLine) femmData;
                    _arcDataGridView.Rows.Add(new DataGridViewRow());
                    _arcDataGridView[_arcAngleDataGridView.Index, arcCount].Value = arc.ArcAngle;
                    _arcDataGridView[_arcDataGridViewColumn.Index, arcCount].Value = arc;
                    _arcDataGridView[_idArcsDataGridViewColumn.Index, arcCount].Value = arcCount + 1;

                    arcCount++;
                }
                else
                {
                    var point = (FemmPoint) femmData;
                    _pointsDataGridView.Rows.Add(new DataGridViewRow());
                    _pointsDataGridView[_xDataGridViewColumn.Index, pointCount].Value = point.X;
                    _pointsDataGridView[_yDataGridViewColumn.Index, pointCount].Value = point.Y;
                    _pointsDataGridView[_angleDataGridViewColumn.Index, pointCount].Value =
                        point.PointVector.Direction.AngleInDegrees;
                    _pointsDataGridView[_radiusDataGridViewColumn.Index, pointCount].Value = point.PointVector.Magnitude;
                    _pointsDataGridView[_pointDataViewColumn.Index, pointCount].Value = point;
                    _pointsDataGridView[_idPointsDataGridViewColumn.Index, pointCount].Value = pointCount + 1;

                    pointCount++;
                }
            }

            foreach (var point in _femmObjects[0].RightConnectorPoints)
            {
                _pointsDataGridView.Rows.Add(new DataGridViewRow());
                _pointsDataGridView[_xDataGridViewColumn.Index, pointCount].Value = point.X;
                _pointsDataGridView[_yDataGridViewColumn.Index, pointCount].Value = point.Y;
                _pointsDataGridView[_angleDataGridViewColumn.Index, pointCount].Value =
                    point.PointVector.Direction.AngleInDegrees;
                _pointsDataGridView[_radiusDataGridViewColumn.Index, pointCount].Value = point.PointVector.Magnitude;
                _pointsDataGridView[_pointDataViewColumn.Index, pointCount].Value = point;
                _pointsDataGridView[_idPointsDataGridViewColumn.Index, pointCount].Value = pointCount + 1;

                pointCount++;
            }

            foreach (var arc in _femmObjects[0].RightConnectorArchLines)
            {

                if (!_femmObjects[0].IsPointValid(arc))
                    continue;

                _arcDataGridView.Rows.Add(new DataGridViewRow());
                _arcDataGridView[_arcAngleDataGridView.Index, arcCount].Value = arc.ArcAngle;
                _arcDataGridView[_arcDataGridViewColumn.Index, arcCount].Value = arc;
                _arcDataGridView[_idArcsDataGridViewColumn.Index, arcCount].Value = arcCount + 1;

                arcCount++;
            }

            foreach (DataGridViewRow row in _pointsDataGridView.Rows)
            {
                var point = (FemmPoint) row.Cells[_pointDataViewColumn.Index].Value;

                if (point == _selectedPoint)
                {
                    _pointsDataGridView.ClearSelection();
                    row.Selected = true;
                    break;
                }
            }

            foreach (DataGridViewRow row in _arcDataGridView.Rows)
            {
                var arc = (FemmArcLine) row.Cells[_arcDataGridViewColumn.Index].Value;

                if (arc == _selectedArc)
                {
                    _arcDataGridView.ClearSelection();
                    row.Selected = true;
                    break;
                }
            }
        }

        /// <summary>
        /// Mouse down event -- if the user clicks on a select path, then we set selctedPoint
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void PictureBoxMouseDown(object sender, MouseEventArgs e)
        {
            if (_selectMode == SelectMode.Select)
            {
                _movePointArc = null;
                _selectedArc = null;
                _selectedPoint = null;

                foreach (var item in _femmObjects[0].FemmData)
                {
                    var path = item.SelectPath(_transformMatrix);

                    if (!path.IsVisible(e.Location)) continue;

                    _movePointArc = item;

                    if (item is FemmArcLine)
                        _selectedArc = (FemmArcLine) _movePointArc;
                    else 
                        _selectedPoint = (FemmPoint) _movePointArc;
                }

                foreach (var item in _femmObjects[0].LeftConnectorData)
                {
                    var path = item.SelectPath(_transformMatrix);

                    if (!path.IsVisible(e.Location)) continue;

                    _movePointArc = item;

                     if (item is FemmArcLine)
                        _selectedArc = (FemmArcLine) _movePointArc;
                    else 
                        _selectedPoint = (FemmPoint) _movePointArc;
                }

                foreach (var item in _femmObjects[0].RightConnectorData)
                {
                    var path = item.SelectPath(_transformMatrix);

                    if (!path.IsVisible(e.Location)) continue;

                    _movePointArc = item;

                     if (item is FemmArcLine)
                        _selectedArc = (FemmArcLine) _movePointArc;
                    else 
                        _selectedPoint = (FemmPoint) _movePointArc;                    
                }

                

                Refresh();
                return;
            }

            if (e.Button == MouseButtons.Right)
                return;

            _mouseDown = true;

            _previousPoint = e.Location;
            _currentPoint = e.Location;

            if (_selectMode == SelectMode.Pan)
                _pictureBox.Cursor = new Cursor("HandClosed.cur");
        }

        /// <summary>
        /// Copies the femm data.
        /// </summary>
        private void CopyFemmData()
        {
            for (int index = 1; index < _femmObjects.Count; index++)
            {
                Angle center = _femmObjects[index].CenterTheta;
                _femmObjects[0].CopyFemmData(_femmObjects[index]);

                _femmObjects[index].AddAngle(center - _femmObjects[0].CenterTheta);
            }

            if(_femmObjects.Count < 2)
                return;

            for(int index = 1; index < _femmObjects.Count; index++)
            {
                _femmObjects[0].CopyLeftConnectorData(_femmObjects[index]);
                _femmObjects[0].CopyRightConnectorData(_femmObjects[index]);
            }

            if(_femmObjects[0] is StatorTooth)
                _motor.Stator.AvgConnection();

        }

        /// <summary>
        /// Mouse Move event handler, moves the selected point -- if one is selected
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void PictureBoxMouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.None)
                return;

            if (_selectMode == SelectMode.Pan)
            {
                _previousPoint = _currentPoint;
                _currentPoint = e.Location;

                _transformMatrix.Translate(_currentPoint.X - _previousPoint.X, _currentPoint.Y - _previousPoint.Y,
                                           MatrixOrder.Append);
                Refresh();

                return;
            }

            if (_selectMode == SelectMode.Zoom)
            {
                _currentPoint = e.Location;
                Refresh();
                return;
            }

            if (e.Button == MouseButtons.None || _movePointArc == null) return;

            // You can only transform arrays of points, thus 
            // I have to create an array to hold e.location.
            var transformPoints = new PointF[] {e.Location};
            _transformMatrix.Invert();
            _transformMatrix.TransformPoints(transformPoints);
            _transformMatrix.Invert();

            _femmObjects[0].MovePoint(_movePointArc, new PointVector(transformPoints[0]), _motor);

            if (_movePointArc is FemmPoint)
            {
                if (_chkSnapGridOn.Checked)
                {
                    GraphicsPath path = _movePointArc.SelectPath(_transformMatrix);

                    foreach (var point in _snapPoints)
                    {
                        transformPoints[0] = point;
                        _transformMatrix.TransformPoints(transformPoints);

                        if (path.IsVisible(transformPoints[0]))
                            _femmObjects[0].MovePoint(_movePointArc, new PointVector(point), _motor);
                    }
                }
            }
            
            CopyFemmData();

            Refresh();
        }

        /// <summary>
        /// Context menu strip1 opening -- if the user clicked outside of a select path stop the
        /// context menu from opening
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.ComponentModel.CancelEventArgs"/> instance containing the event data.</param>
        private void ContextMenuStripOpening(object sender, CancelEventArgs e)
        {
            if (_movePointArc == null)
                e.Cancel = true;

            if (_movePointArc is FemmArcLine)
            {
                _deleteToolStripMenuItem.Visible = false;
                _interpolateToolStripMenuItem.Visible = true;

                _deleteAddPoint = _movePointArc;
            }

            else
            {
                _deleteToolStripMenuItem.Visible = true;
                _interpolateToolStripMenuItem.Visible = false;

                _deleteAddPoint = _movePointArc;
            }

            _movePointArc = null;
        }

        /// <summary>
        /// Deletes the selected point / arcline
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void DeleteToolStripMenuItemClick(object sender, EventArgs e)
        {
            _femmObjects[0].DeletePoint((FemmPoint)_deleteAddPoint);            
            _deleteAddPoint = null;

            CopyFemmData();
            Refresh();
        }

        /// <summary>
        /// Mouse up event -- if the user didn't right click then we set _selectedPoint to null
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.Windows.Forms.MouseEventArgs"/> instance containing the event data.</param>
        private void PictureBoxMouseUp(object sender, MouseEventArgs e)
        {
            _movePointArc = null;

            if(_selectMode == SelectMode.Pan)
                _pictureBox.Cursor = new Cursor("HandOpen.cur");

            _mouseDown = false;

            if (_selectMode == SelectMode.Zoom)
            {
                var bounds = new RectangleF(Math.Min(_previousPoint.X, _currentPoint.X),
                                                   Math.Min(_previousPoint.Y, _currentPoint.Y),
                                                   Math.Abs(_previousPoint.X - _currentPoint.X),
                                                   Math.Abs(_previousPoint.Y - _currentPoint.Y));

                // Translate to the center of the object
                _transformMatrix.Translate(-(bounds.X + bounds.Width/2), -(bounds.Y + bounds.Height/2), MatrixOrder.Append);

                // Scale for fill screen
                _transformMatrix.Scale((_pictureBox.Width/(bounds.Width)),
                                       (_pictureBox.Height/(bounds.Height)),
                                       MatrixOrder.Append);

                // Translate to center of screen
                _transformMatrix.Translate((float) _pictureBox.Width/2,
                                           (float) _pictureBox.Height/2,
                                           MatrixOrder.Append);

                Refresh();
            }
        }

        /// <summary>
        ///  Makes the right side symmetric with the left side
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void BtnSymLeftClick(object sender, EventArgs e)
        {
            _femmObjects[0].MakeSymmetricLeft();
            CopyFemmData();
            Refresh();
        }

        /// <summary>
        ///  Makes the left side symmetric with the right side
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnSymRightClick(object sender, EventArgs e)
        {
            _femmObjects[0].MakeSymmetricRight();
            CopyFemmData();
            Refresh();
        }

        /// <summary>
        /// Cancel button click event -- close form
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void BtnCancelClick(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Ok button click event
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void BtnOkClick(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;

            Close();
        }


        /// <summary>
        /// Interpolates tool strip menu item click.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void InterpolateToolStripMenuItemClick(object sender, EventArgs e)
        {
            var selectedArcLine = (FemmArcLine) _deleteAddPoint;
            var point = new FemmPoint(selectedArcLine.MidPoint, 0);

            var newArcLine = new FemmArcLine(point, selectedArcLine.EndPoint, selectedArcLine.ArcAngle/2,
                                             selectedArcLine.NegAngle);


            selectedArcLine.EndPoint = point;
            selectedArcLine.ArcAngle /= 2;

            if (_femmObjects[0].LeftArcLines.Contains(selectedArcLine))
            {
                point.IndexLocal = _femmObjects[0].LeftPoints.Count;
                _femmObjects[0].LeftPoints.Add(point);
                _femmObjects[0].LeftArcLines.Insert(_femmObjects[0].LeftArcLines.IndexOf(selectedArcLine) + 1, newArcLine);
            }

            else if (_femmObjects[0].RightArcLines.Contains(selectedArcLine))
            {
                point.IndexLocal = _femmObjects[0].RightPoints.Count;
                _femmObjects[0].RightPoints.Add(point);
                _femmObjects[0].RightArcLines.Insert(_femmObjects[0].RightArcLines.IndexOf(selectedArcLine), newArcLine);
            }

            Refresh();

        }

        /// <summary>
        /// Handles input change event
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="QuickMotorV2.Events.InputChangedEventArgs"/> instance containing the event data.</param>
        private void InputChanged(object sender, Events.InputChangedEventArgs args)
        {
            CopyFemmData();
            
            var radius = (float) SnapGridRadius;

            if (SnapGridRadius > 0 && SnapGridAngle > 0)
            {
                _snapPoints = new PointF[(int) (_motor.Stator.OuterRadius / radius)*(int) (360/(float) SnapGridAngle)];

                int i = 0;
                while (radius <= _motor.Stator.OuterRadius)
                {
                    for (float angle = 0; angle < 360; angle += (float) SnapGridAngle)
                    {
                        if(i >=_snapPoints.Length)
                            break;

                        _snapPoints[i] = (new PointVector(radius, new Angle {AngleInDegrees = angle})).Point;
                        i++;
                    }

                    radius += (float) SnapGridRadius;
                }
            }
            
            Refresh();
        }

        /// <summary>
        /// Handles the Click event of the _fitToolStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void FitToolStripButtonClick(object sender, EventArgs e)
        {
            _transformMatrix = new Matrix();
            
            RectangleF bounds = _femmObjects[0].ConnectedPath.GetBounds();

            // Translate to the center of the object
            _transformMatrix.Translate(-(bounds.X + bounds.Width/2), -(bounds.Y + bounds.Height/2));

            float max = Math.Max(bounds.Width, bounds.Height);

            // Scale for fill screen
            _transformMatrix.Scale((_pictureBox.Width/(max*1.1f)), (_pictureBox.Height/(max*1.1f)),
                                   MatrixOrder.Append);

            // Translate to center of screen
            _transformMatrix.Translate((float) _pictureBox.Width/2,
                                       (float) _pictureBox.Height/2,
                                       MatrixOrder.Append);

            Refresh();
        }

        /// <summary>
        /// Handles the Click event of the _fullToolStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void FullToolStripButtonClick(object sender, EventArgs e)
        {
             _transformMatrix = new Matrix();
            
            RectangleF bounds = _motor.Stator.Path.GetBounds();

            // Translate to the center of the object
            _transformMatrix.Translate(-(bounds.X + bounds.Width/2), -(bounds.Y + bounds.Height/2));

            // Scale for fill screen
            _transformMatrix.Scale((_pictureBox.Width/(bounds.Width*1.1f)), (_pictureBox.Height/(bounds.Height*1.1f)),
                                   MatrixOrder.Append);

            // Translate to center of screen
            _transformMatrix.Translate((float) _pictureBox.Width/2,
                                       (float) _pictureBox.Height/2,
                                       MatrixOrder.Append);

            Refresh();   
        }

        /// <summary>
        /// Handles the Click event of the _selectToolStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void SelectToolStripButtonClick(object sender, EventArgs e)
        {
            _drawZoomToolStripButton.Checked = false;
            _selectToolStripButton.Checked = true;
            _panToolStripButton.Checked = false;

            _pictureBox.Cursor = Cursors.Default;
            _selectMode = SelectMode.Select;
        }

        /// <summary>
        /// Handles the Click event of the _drawZoomToolStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void DrawZoomToolStripButtonClick(object sender, EventArgs e)
        {
            _drawZoomToolStripButton.Checked = true;
            _selectToolStripButton.Checked = false;
            _panToolStripButton.Checked = false;

            _pictureBox.Cursor = Cursors.Cross;
            _selectMode = SelectMode.Zoom;
        }

        /// <summary>
        /// Handles the Click event of the _panToolStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void PanToolStripButtonClick(object sender, EventArgs e)
        {
            _drawZoomToolStripButton.Checked = false;
            _selectToolStripButton.Checked = false;
            _panToolStripButton.Checked = true;

            _pictureBox.Cursor = new Cursor("HandOpen.cur");
            _selectMode = SelectMode.Pan;
        }

        /// <summary>
        /// Handles the CheckedChanged event of the _chkSnapGridOn control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ChkSnapGridOnCheckedChanged(object sender, EventArgs e)
        {
            Refresh();
        }


        private void _pointsDataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0)
                return;
            
            if (_pointsDataGridView[_pointDataViewColumn.Index, e.RowIndex].Value == null)
                return;

            var point = (FemmPoint)_pointsDataGridView[_pointDataViewColumn.Index, e.RowIndex].Value;
            PointVector newPointVector = new PointVector(0, 0);

            if (e.ColumnIndex == _xDataGridViewColumn.Index)
            {
                float temp;

                if (!float.TryParse(_pointsDataGridView[e.ColumnIndex, e.RowIndex].Value.ToString(), out temp))
                    _errorProvider.SetError(_pointsDataGridView, "Please enter a valid number");

                else
                {
                    newPointVector = new PointVector(temp, (float) point.Y);
                    _errorProvider.SetError(_pointsDataGridView, string.Empty);
                }
            }

            else if (e.ColumnIndex == _yDataGridViewColumn.Index)
            {        
                float temp;

                if (!float.TryParse(_pointsDataGridView[e.ColumnIndex, e.RowIndex].Value.ToString(), out temp))
                    _errorProvider.SetError(_pointsDataGridView, "Please enter a valid number");

                else
                {                    
                    newPointVector = new PointVector((float)point.X, temp);
                    _errorProvider.SetError(_pointsDataGridView, string.Empty);
                }                
            }

            else if (e.ColumnIndex == _angleDataGridViewColumn.Index)
            {        
                float temp;

                if (!float.TryParse(_pointsDataGridView[e.ColumnIndex, e.RowIndex].Value.ToString(), out temp))
                    _errorProvider.SetError(_pointsDataGridView, "Please enter a valid number");

                else
                {
                    var angle = new Angle() {AngleInDegrees = temp};

                    newPointVector = new PointVector(point.PointVector.Magnitude, angle);
                    _errorProvider.SetError(_pointsDataGridView, string.Empty);
                }                
            }

            else if (e.ColumnIndex == _radiusDataGridViewColumn.Index)
            {        
                double temp;

                if (!double.TryParse(_pointsDataGridView[e.ColumnIndex, e.RowIndex].Value.ToString(), out temp))
                    _errorProvider.SetError(_pointsDataGridView, "Please enter a valid number");

                else
                {
                    newPointVector = new PointVector(temp, point.PointVector.Direction);
                    _errorProvider.SetError(_pointsDataGridView, string.Empty);
                }                
            }

            _femmObjects[0].MovePoint(point, newPointVector, _motor);
            
            _pointsDataGridView[_xDataGridViewColumn.Index, e.RowIndex].Value = newPointVector.X;
            _pointsDataGridView[_yDataGridViewColumn.Index, e.RowIndex].Value = newPointVector.Y;
            _pointsDataGridView[_angleDataGridViewColumn.Index, e.RowIndex].Value = newPointVector.Direction.AngleInDegrees;
            _pointsDataGridView[_radiusDataGridViewColumn.Index, e.RowIndex].Value = newPointVector.Magnitude;

            CopyFemmData();
            _updatePointArcs = false;
            Refresh();
        }

        private void _arcDataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0)
                return;
            
            if (_arcDataGridView[_arcDataGridViewColumn.Index, e.RowIndex].Value == null)
                return;

            var arc = (FemmArcLine)_arcDataGridView[_arcDataGridViewColumn.Index, e.RowIndex].Value;

            float temp;

            if (!float.TryParse(_arcDataGridView[e.ColumnIndex, e.RowIndex].Value.ToString(), out temp))
                _errorProvider.SetError(_arcDataGridView, "Please enter a valid number");

            else
            {
                bool neg = false;

                if (temp < 0)
                {
                    temp = temp*-1;
                    _arcDataGridView[_arcAngleDataGridView.Index, e.RowIndex].Value = temp;

                    neg = true;
                }

                _errorProvider.SetError(_arcDataGridView, string.Empty);

                arc.ArcAngle = new Angle() {AngleInDegrees = temp};
                arc.NegAngle = arc.NegAngle ^ neg;

                _updatePointArcs = false;
                
                _femmObjects[0].UpdateArc(arc);

                CopyFemmData();
                Refresh();
            }
        }

        private void _btnShowId_Click(object sender, EventArgs e)
        {

        }
        
    }
}