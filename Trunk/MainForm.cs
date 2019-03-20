using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using FANN.Net;
using LuaInterface;

namespace QuickMotorV2
{
    public partial class MainForm : Form
    {
        #region Private Data

        private bool _loadData;

        private bool _recorded;
        private bool _locked;
        private bool _motorReady;
        private Object _lockObject;
        private TransSol _sol;
        private bool _runFull;

        private bool _recordPic = false;

        /// <summary>
        ///     All the input controls, we will use this to update
        ///     all of the controls, and it is a sorted dictionary
        ///     because each control has a priority when updating
        ///     for example, you will want to update the inner radius
        ///     of the stator before you update the ToothTipWidth,
        ///     since the the ToothTipWidth can be a percent.
        /// </summary>
        private readonly SortedDictionary<int, List<IBindingInputInterface>> _allControls;

        /// <summary>
        ///     List of controls that use length units (cm/in)
        /// </summary>
        private readonly ButtonDoubleInputControl[] _lengthControls;

        /// <summary>
        ///     Winding Controls
        /// </summary>
        private readonly IBindingInputInterface[] _windingControls;

        private string _combinedFile;
        private bool _doNet;

        private DefaultFolderFiles _folderFiles;
        private string _loadedMotor;

        /// <summary>
        ///     The Motor
        /// </summary>
        private Motor _motor;

        private bool _noPhaseTableUpdate;
        private Int64 _numSimulations;
        private List<string> _outputCommands;
        private List<string> _outputVariables;
        private string _resutlFiles;
        private Semaphore _semaphore;
        private Angle _symmetry;

        #endregion

        #region Public Properties

        #endregion

        #region Constructor

        /// <summary>
        ///     Initializes a new instance of the <see cref="MainForm" /> class.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _lockObject = new object();
            _motorReady = false;
            _locked = false;
            _recorded = false;
            _loadData = false;

            _doNet = false;

            _lengthControls = new[]
                {
                    _statorOuterRadius, _statorInnerRadius, _statorStackLength, _rotorOuterRadius,
                    _statorToothWidth, _statorToothTipWidth, _statorToothHeight, _rotorLobeWidth,
                    _rotorLobeHeight, _statorFootHeight, _rotorAirGap, _rotorInnerRadius
                };

            _allControls = new SortedDictionary<int, List<IBindingInputInterface>>();
            _windingControls = new IBindingInputInterface[]
                {
                    _windingPhaseInput, _windingNumTurns, _windingDirectionInput,
                    _windingWidthOfWindingWire, _windingPercentSlotfFll
                };

            _windingDirectionInput.Items = new List<object> {WindingDirection.In, WindingDirection.Out};
            
            _folderFiles = new DefaultFolderFiles();
            _noPhaseTableUpdate = false;
        }

        #endregion

        #region Public Methods

        #endregion

        #region Private Methods

        private void SetOutputCommands()
        {
            string commands = _outputCommandsRichTextbox.Text;

            string[] tempList = commands.Split('\n');

            _outputVariables = new List<string>();
            _outputCommands = new List<string>();

            _outputVariables.Add("Angle");

            foreach (string line in tempList)
            {
                if (Regex.IsMatch(line, @"write\s*\(\s*default_file\s*,\s*[""\w]+\s*\)"))
                {
                    string temp = Regex.Match(line, @"write\s*\(\s*default_file\s*,\s*[""\w]+\s*\)").Value;
                    string temp2 = Regex.Match(temp, @",\s*""*\s*\w+\s*,*\s*\w*\s*""*").Value;
                    _outputVariables.Add(Regex.Match(temp2, @"\w+\s*,*\s*\w*").Value);
                }

                _outputCommands.Add(line);
            }
        }

        /// <summary>
        ///     Adds the phase data grid view row.
        /// </summary>
        /// <param name="startAngle">The start angle.</param>
        /// <param name="arcOn">The arc on.</param>
        /// <param name="arcOff">The arc off.</param>
        /// <param name="phase">Phase</param>
        /// <param name="peakCurrent">the peak current</param>
        /// <param name="isSeries">flag set when phase is in series</param>
        /// <param name="name">Name of phase</param>
        private void AddPhaseDataGridViewRow(Angle startAngle, Angle arcOn, Angle arcOff, Phase phase,
                                             double peakCurrent, bool isSeries, string name)
        {
            _phaseDataGridView.Rows.Add(new DataGridViewRow());

            int index = _phaseDataGridView.Rows.Count - 1;

            _phaseDataGridView.Rows[index].Cells[_phaseDataGridColumn.Name].Value = phase;
            _phaseDataGridView.Rows[index].Cells[_phaseStartDataGridColumn.Name].Value = startAngle.AngleInDegrees;
            _phaseDataGridView.Rows[index].Cells[_phaseArcOnDataGridColumn.Name].Value = arcOn.AngleInDegrees;
            _phaseDataGridView.Rows[index].Cells[_phaseArcOffDataGridColumn.Name].Value = arcOff.AngleInDegrees;
            _phaseDataGridView.Rows[index].Cells[_phasePeakCurrentDataGridColumn.Name].Value = peakCurrent;
            _phaseDataGridView.Rows[index].Cells[_phaseIsSeriesDataGridViewColumn.Name].Value = isSeries;
            _phaseDataGridView.Rows[index].Cells[_phaseNameDataGridColumn.Name].Value = name;
        }

        /// <summary>
        ///     Sets the materials.
        /// </summary>
        private void SetMaterials()
        {
            string[] materials;
            string[] paths;

            using (var reader = new StreamReader(Constants.DEFAULT_MATERIAL_FILE_NAME))
                materials = reader.ReadToEnd().Split('~');

            using (var reader = new StreamReader(Constants.DEFAULT_MATERIAL_PATH_FILE_NAME))
                paths = reader.ReadToEnd().Split('\n');

            for (int i = 0; i < materials.Length; i++)
            {
                var material = new FemmMaterial();
                material.CreateFromArray(materials[i].Split('\n'));
                material.Index = i;

                material.FileName = paths[i].Replace("[cd]", Constants.PROGRAM_FOLDER).Trim();

                _motor.Materials.Add(material);

                _materialsDataGridView.Rows.Add();
                _materialsDataGridView[0, i].Value = material.Name;
                _materialsDataGridView[1, i].Value = "View";
                _materialsDataGridView[2, i].Value = material;
            }

            _statorFEA.SetMaterial(_motor.Materials);
            _rotorFEA.SetMaterial(_motor.Materials);
            _windingFEA.SetMaterial(_motor.Materials);
            _boundaryFEA.SetMaterial(_motor.Materials);

            string[] types;

            using (var reader = new StreamReader(Constants.SET_MATERIAL_FILE_NAME))
                types = reader.ReadToEnd().Split('\n');

            _statorFEA.SelectedItem = types[0];
            _statorFEA.Mesh = double.Parse(types[1]);

            _rotorFEA.SelectedItem = types[2];
            _rotorFEA.Mesh = double.Parse(types[3]);

            _windingFEA.SelectedItem = types[4];
            _windingFEA.Mesh = double.Parse(types[5]);

            _boundaryFEA.SelectedItem = types[6];
            _boundaryFEA.Mesh = double.Parse(types[7]);
        }

        /// <summary>
        ///     Sets the FEA.
        /// </summary>
        /// <returns></returns>
        private bool SetFEA()
        {
            double mesh;
            int materialIndex;

            if (!_boundaryFEA.GetData(out mesh, out materialIndex))
            {
                MessageBox.Show("Invalid input for boundary FEA");
                return false;
            }

            _motor.BoundaryMaterial = _motor.Materials[materialIndex];
            _motor.BoundaryMesh = mesh;

            if (!_statorFEA.GetData(out mesh, out materialIndex))
            {
                MessageBox.Show("Invalid value input for stator FEA");
                return false;
            }

            _motor.Stator.Material = _motor.Materials[materialIndex];
            _motor.Stator.Mesh = mesh;

            if (!_rotorFEA.GetData(out mesh, out materialIndex))
            {
                MessageBox.Show("Invalid value input for rotor FEA");
                return false;
            }

            _motor.Rotor.Material = _motor.Materials[materialIndex];
            _motor.Rotor.Mesh = mesh;

            if (!_windingFEA.GetData(out mesh, out materialIndex))
            {
                MessageBox.Show("Invalid value input for winding FEA");
                return false;
            }

            foreach (Winding winding in _motor.Windings)
            {
                winding.Mesh = mesh;
                winding.Material = _motor.Materials[materialIndex];
            }

            return true;
        }

        /// <summary>
        ///     Sets the sweep data-grid-view adds all the parameters to each list.
        /// </summary>
        private void SetParamsDataGridView()
        {
            if (!_allControls.ContainsKey(-1))
                _allControls.Add(-1, new List<IBindingInputInterface>());

            _allControls[-1].Clear();

            for (int i = 0; i < _sweepParamDataGridView.RowCount; i++)
            {
                // save current location in param list
                object tempValue = (_sweepParamDataGridView[0, i]).Value;

                ((DataGridViewComboBoxCell) _sweepParamDataGridView[0, i]).Items.Clear();

                // add params
                foreach (string param in Constants.PARAMETERS)
                    ((DataGridViewComboBoxCell) _sweepParamDataGridView[0, i]).Items.Add(param);

                // add phases
                LinkedListNode<Phase> phase = _motor.Phases.Head;

                string phaseNames = "";

                _cmbPhaseTrans.Items.Clear();
                _cmbPhaseRun.Items.Clear();
                while (phase != null)
                {
                    var control = new AngleControl();

                    ((DataGridViewComboBoxCell) _sweepParamDataGridView[0, i]).Items.Add(phase.Value.Name +
                                                                                         " Start Angle");
                    control.InputName = phase.Value.Name + " Start Angle";
                    control.SetBinding(phase.Value, "StartAngle");
                    _allControls[-1].Add(control);

                    ((DataGridViewComboBoxCell) _sweepParamDataGridView[0, i]).Items.Add(phase.Value.Name + " Angle On");

                    control = new AngleControl();

                    control.InputName = phase.Value.Name + " Angle On";
                    control.SetBinding(phase.Value, "ArcOn");

                    _allControls[-1].Add(control);


                    ((DataGridViewComboBoxCell) _sweepParamDataGridView[0, i]).Items.Add(phase.Value.Name + " Angle Off");

                    control = new AngleControl();

                    control.InputName = phase.Value.Name + " Angle Off";
                    control.SetBinding(phase.Value, "ArcOff");

                    _allControls[-1].Add(control);

                    ((DataGridViewComboBoxCell) _sweepParamDataGridView[0, i]).Items.Add(phase.Value.Name +
                                                                                         " Peak Current");

                    var currentControl = new ButtonDoubleInputControl();

                    currentControl.InputName = phase.Value.Name + " Peak Current";
                    currentControl.SetBinding(phase.Value, "PeakCurrent");

                    _allControls[-1].Add(currentControl);

                    if (phaseNames == "")
                        phaseNames = phase.Value.Name;
                    else
                        phaseNames += " + " + phase.Value.Name;

                    _cmbPhaseTrans.Items.Add(phase.Value);
                    _cmbPhaseRun.Items.Add(phase.Value);

                    _cmbPhaseRun.SelectedIndex = 0;
                    _cmbPhaseTrans.SelectedIndex = 0;

                    phase = phase.Next;
                }

                // reset the position
                foreach (object param in ((DataGridViewComboBoxCell) _sweepParamDataGridView[0, i]).Items)
                {
                    if (param == null || tempValue == null)
                        break;

                    if (param.ToString() == tempValue.ToString())
                        _sweepParamDataGridView[0, i].Value = tempValue;
                }
            }

            if (_motor == null || _motor.Phases.Head == null)
                return;
        }

        #endregion

        #region Events

        private void MotorClicked(object sender, Events.MotorClickEventArgs args)
        {
            _pointBlockDataGridView.Rows.Add();
            int rowIndex = _pointBlockDataGridView.RowCount - 1;


            if (args.SelectMode == SelectMode.Point)
                _pointBlockDataGridView[_typePointBlockDataGridView.Index, rowIndex].Value = "PointVector";

            else
                _pointBlockDataGridView[_typePointBlockDataGridView.Index, rowIndex].Value = "Block";

            _pointBlockDataGridView[_groupPointBlockDataGridColumn.Index, rowIndex].Value = args.Group;
            _pointBlockDataGridView[_indexPointBlockDataGridColumn.Index, rowIndex].Value = args.Index;

            UpdatePointBlock();
        }

        private void UpdatePointBlock()
        {
            List<FemmPoint> statorPoints = _motor.Stator.FemmPoints;
            List<FemmPoint> rotorPoints = _motor.Rotor.FemmPoints;
            var points = new List<FemmPoint>();
            points.AddRange(rotorPoints);
            points.AddRange(statorPoints);
            var blocks = new List<FemmBlock>();

            blocks.Add(new FemmBlock(_motor.Stator.Teeth[0].CenterVector.Point, _motor.Stator.Material,
                                     _motor.Stator.Mesh, FemmGroup.Stator));
            blocks.Add(new FemmBlock(_motor.Rotor.Lobes[0].CenterVector.Point, _motor.Rotor.Material, _motor.Rotor.Mesh,
                                     FemmGroup.Rotor));

            blocks.AddRange(_motor.Windings.Select(winding => winding.FemmBlock));

            int rotorEndIndex = rotorPoints.Count;

            foreach (DataGridViewRow row in _pointBlockDataGridView.Rows)
            {
                if (row.Cells[0] == null)
                    continue;

                string type = row.Cells[1].Value.ToString();

                var mode = (FemmGroup) row.Cells[3].Value;
                var index = (int) row.Cells[4].Value;

                if (type == "PointVector")
                {
                    if (mode == FemmGroup.Stator)
                        index += rotorEndIndex;

                    float scale = 1;
                    if (!_centimetersMenuStripButton.Checked)
                        scale = 0.394f;

                    row.Cells[2].Value = "(" + String.Format("{0:0.##}", points[index].X*scale) + ", " +
                                         String.Format("{0:0.##}", points[index].Y*scale) + ")";
                }

                if (type == "Block")
                {
                    row.Cells[2].Value = points[index];
                }
            }
        }

        /// <summary>
        ///     Handles the Click event of the _btnRun control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnRunClick(object sender, EventArgs e)
        {
            _motor.AnglesChange = false;
            _combinedFile = "";

            SetFEA();

            try
            {
                SetNumberOfSimulations();
            }
            catch (ArgumentException)
            {
                _errorProvider.SetError(_sweepParamDataGridView, "Invalid Entry");
                return;
            }

            List<double> angles = new List<double>();

            if (_rbtnAtAngles.Checked)
            {
                for (int i = 0; i < _atAngleDataGridView.RowCount - 1; i++)
                {
                    float temp;

                    if (!float.TryParse(_atAngleDataGridView[0, i].Value.ToString(), out temp))
                    {
                        MessageBox.Show("Please enter valid angle");
                        return;
                    }

                    angles.Add(temp);
                }

                _numSimulations *= _atAngleDataGridView.RowCount - 1;
            }

            else if (_rbtnTimePerRevolution.Checked)
            {
                if (
                    !StaticFunctions.SetAngleList(_txtTimesPerRevolution.Text, angles, new Angle {AngleInDegrees = 0},
                                                  new Angle {AngleInDegrees = 359.9f}))
                {
                    _errorProvider.SetError(_txtTimesPerRevolution, "Invalid Entry");
                    return;
                }

                _numSimulations *= int.Parse(_txtTimesPerRevolution.Text);
            }

            else if (_rbtnTimesPerPeriod.Checked)
            {
                if (
                    !StaticFunctions.SetAngleList(_txtTimePerPeriod.Text, angles, new Angle {AngleInDegrees = 0},
                                                  new Angle {AngleInDegrees = 360f/_motor.Rotor.NumLobes}))
                {
                    _errorProvider.SetError(_txtTimePerPeriod, "Invalid Entry");
                    return;
                }

                _numSimulations *= int.Parse(_txtTimePerPeriod.Text);
            }
            else
            {
                if (!StaticFunctions.SetAngleList2(_txtTimePerPhase.Text, angles, _motor.Phases.Head.Value.StartAngle,
                                                   _motor.Phases.Head.Value.ArcOn + _motor.Phases.Head.Value.StartAngle))
                {
                    _errorProvider.SetError(_txtTimePerPhase, "Invalid Entry");
                    return;
                }

                _numSimulations *= int.Parse(_txtTimePerPhase.Text);

                _motor.AnglesChange = true;
                _motor.AngleInc = _txtTimePerPhase.Text;
            }

            int numProc;
            string resultsFiles;

            using (var form = new RunForm(_folderFiles, _numSimulations))
            {
                DialogResult results = form.ShowDialog();

                if (results == DialogResult.OK)
                {
                    resultsFiles = form.ResultsFile;

                    _motor.ResultsFileName = resultsFiles;
                    _motor.SolutionFileName = form.SolutionsFile;
                    _motor.ScriptFileName = form.ScriptFile;
                    _motor.FemmExe = form.FemmExe;
                    numProc = form.NumProccesses;

                    _combinedFile = form.CombinedResultsFile;
                }

                else
                    return;
            }


            var controls = new List<IBindingInputInterface>();

            for (int i = 0; i < _sweepParamDataGridView.RowCount - 1; i++)
            {
                bool foundControl = false;

                foreach (var controlList in _allControls.Values)
                {
                    foreach (IBindingInputInterface control in controlList)
                    {
                        if (control.InputName.Trim() == _sweepParamDataGridView[0, i].Value.ToString().Trim())
                        {
                            controls.Add(control);
                            foundControl = true;

                            break;
                        }
                    }

                    if (foundControl)
                        break;
                }
            }

            SetOutputCommands();

            _motor.OutputCommands = _outputCommands;

            _motor.SweepValues = new Stack<double>();
            _motor.Angles = angles;
            _motor.Controls = controls;
            _motor.NumProcesses = numProc;
            _motor.Run = 0;

            _motor.BackgroundWorker = _backGroundWorker;

            _resutlFiles = resultsFiles;

            _tabControl.Enabled = false;

            _progressBar.Visible = true;

            _backGroundWorker.RunWorkerAsync();

            _errorProvider.SetError(_sweepParamDataGridView, string.Empty);
        }

        /// <summary>
        ///     Handles the RowsAdded event of the _sweepParamDataGridView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.Windows.Forms.DataGridViewRowsAddedEventArgs" /> instance containing the event data.
        /// </param>
        private void SweepParamDataGridViewRowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            SetParamsDataGridView();
        }

        /// <summary>
        ///     Handles the CheckedChanged event of the _rbtnTimesPerPhase control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void RbtnTimesPerPhaseCheckedChanged(object sender, EventArgs e)
        {
            _txtTimePerPhase.Enabled = _rbtnTimesPerPhase.Checked;
        }

        /// <summary>
        ///     Handles the CheckedChanged event of the _rbtnAtAngles control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void RbtnAtAnglesCheckedChanged(object sender, EventArgs e)
        {
            _atAngleDataGridView.Enabled = _rbtnAtAngles.Checked;
        }

        /// <summary>
        ///     Handles the CheckedChanged event of the _rbtnTimesPerPeriod control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void RbtnTimesPerPeriodCheckedChanged(object sender, EventArgs e)
        {
            _txtTimePerPeriod.Enabled = _rbtnTimesPerPeriod.Checked;
        }

        /// <summary>
        ///     Handles the CheckedChanged event of the _rbtnTimePerRevolution control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void RbtnTimePerRevolutionCheckedChanged(object sender, EventArgs e)
        {
            _txtTimesPerRevolution.Enabled = _rbtnTimePerRevolution.Checked;
        }

        /// <summary>
        ///     Centimeters menu strip button click.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void CentimetersMenuStripButtonClick(object sender, EventArgs e)
        {
            if (_centimetersMenuStripButton.Checked)
                return;

            _inchesMenuStripButton.Checked = false;
            _centimetersMenuStripButton.Checked = true;

            // set the units for all length based controls
            foreach (ButtonDoubleInputControl control in _lengthControls)
            {
                _motorPic.UnitsInInches = false;

                control.Units = "cm";
                control.ConvertFactor = 1;
            }
        }

        /// <summary>
        ///     Handles the Click event of the _inchesMenuStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void InchesMenuStripButtonClick(object sender, EventArgs e)
        {
            if (_inchesMenuStripButton.Checked)
                return;

            _inchesMenuStripButton.Checked = true;
            _centimetersMenuStripButton.Checked = false;

            _motorPic.UnitsInInches = true;

            // set the units for all length based controls
            foreach (ButtonDoubleInputControl control in _lengthControls)
            {
                control.Units = "in";
                control.ConvertFactor = 2.54;
            }
        }

        /// <summary>
        ///     Handles the Load event of the MainForm control. For some reason VS wont let me set these values
        ///     in the properties windows.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void MainFormLoad(object sender, EventArgs e)
        {
            int priority;

            _motor = new Motor(_pointBlockDataGridView, _sweepParamDataGridView);
            _semaphore = new Semaphore(1, 1);
            _motor.Semaphore = _semaphore;

            QuickMotorV2.Events.InputChangeFinished += InputChangedFinished;
            QuickMotorV2.Events.InputChangedEvent += InputChanged;
            QuickMotorV2.Events.WindingSelected += WindingSelected;
            QuickMotorV2.Events.WindingUnSelected += WindingUnSelected;
            QuickMotorV2.Events.MotorClickedEvent += MotorClicked;
            QuickMotorV2.Events.NumTurnsChanged += NumTurnsChanged;
            QuickMotorV2.Events.NumTurnsNonUniformChanged += NumTurnsNonUniforChanged;

            // Set the binding object in the stator table layout to the _stator,
            // also add the control to the all controls list
            foreach (IBindingInputInterface control in _statorGeometryTableLayout.Controls)
            {
                control.BindingSource = _motor.Stator;
                priority = control.Priority;

                if (!_allControls.ContainsKey(priority))
                    _allControls.Add(priority, new List<IBindingInputInterface>());

                _allControls[priority].Add(control);
            }

            foreach (Control control in _statorToothTableLayoutPanel.Controls)
            {
                if (control is IBindingInputInterface)
                {
                    var c = (IBindingInputInterface) control;

                    c.BindingSource = _motor.Stator;
                    priority = c.Priority;

                    if (!_allControls.ContainsKey(priority))
                        _allControls.Add(priority, new List<IBindingInputInterface>());

                    _allControls[priority].Add(c);
                }
            }

            foreach (Control control in _rotorLobeTableLayoutPanel.Controls)
            {
                if (control is IBindingInputInterface)
                {
                    var c = (IBindingInputInterface) control;

                    c.BindingSource = _motor.Rotor;
                    priority = c.Priority;

                    if (!_allControls.ContainsKey(priority))
                        _allControls.Add(priority, new List<IBindingInputInterface>());

                    _allControls[priority].Add(c);
                }
            }

            // set the binding source of the inner radius of the stator to the 
            // motor since the inner radius will effect both the stator and rotor.
            _statorInnerRadius.BindingName = "StatorInnerRadiusPercent";
            _statorInnerRadius.BindingSource = _motor;

            // set the source for the controls in the stator winding table layout
            // also add the control to the all controls list
            foreach (Control control in _motorWindingTableLayout.Controls)
            {
                if (!(control is IBindingInputInterface))
                    continue;

                var iBindControl = (IBindingInputInterface) control;

                iBindControl.BindingSource = _motor;
                priority = iBindControl.Priority;

                if (!_allControls.ContainsKey(priority))
                    _allControls.Add(priority, new List<IBindingInputInterface>());

                _allControls[priority].Add(iBindControl);
            }

            //Set the binding source for the rotor
            // also add the control to the all controls list
            foreach (IBindingInputInterface control in _rotorGeometryTableLayout.Controls)
            {
                control.BindingSource = _motor.Rotor;
                priority = control.Priority;

                if (!_allControls.ContainsKey(priority))
                    _allControls.Add(priority, new List<IBindingInputInterface>());

                _allControls[priority].Add(control);
            }

            _motor.AllControls = _allControls;
            _motorPic.Motor = _motor;
            _motorPic.PointBlock = _pointBlockDataGridView;
            _motorPic.Cent = _centimetersMenuStripButton;
            _motorPic.MainForm = this;

            QuickMotorV2.Events.RotorMoved += RotorMoved;

            SetMaterials();

            SetParamsDataGridView();

            _scriptOpenFile.DefaultFile = _folderFiles.FemmScriptFolder + "\\" + _folderFiles.ScriptName + ".lua";
            _femmOpenFile.DefaultFile = _folderFiles.FemmMotorFolder + "\\" + _folderFiles.MotorName + ".fem";
            _transOutputFile.DefaultFile = _folderFiles.TransFile;

            using (var reader = new StreamReader(Constants.DEFAULT_UNITS))
            {
                string units = reader.ReadLine().Trim();

                if (units == "in")
                    InchesMenuStripButtonClick(this, new EventArgs());
            }

            using (var writer = new StreamWriter(Constants.CLEAR_MOT))
                writer.Write(FormToString());
        }

        private void NumTurnsChanged(object sender, Events.NumChangedArgs e)
        {
            if (e.IsZero)
            {
                _motorPercentFill.Enabled = true;
                _motorWindingWireWidth.Enabled = true;
            }

            else
            {
                _motorPercentFill.Enabled = false;
                _motorWindingWireWidth.Enabled = false;
            }
        }

        private void NumTurnsNonUniforChanged(object sender, Events.NumChangedArgs e)
        {
            if (e.IsZero)
            {
                _windingPercentSlotfFll.Enabled = true;
                _windingWidthOfWindingWire.Enabled = true;
            }

            else
            {
                _windingPercentSlotfFll.Enabled = false;
                _windingWidthOfWindingWire.Enabled = false;
            }
        }

        /// <summary>
        ///     Handles the input changed events - updates all controls with a higher priority
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">
        ///     The <see cref="QuickMotorV2.Events.InputChangedEventArgs" /> instance containing the event data.
        /// </param>
        private void InputChanged(object sender, Events.InputChangedEventArgs args)
        {
            foreach (int key in _allControls.Keys)
            {
                if (key > args.Priority)
                {
                    foreach (object control in _allControls[key])
                    {
                        MethodInfo updateMethod = control.GetType().GetMethod("UpdateSourceFromValue");
                        updateMethod.Invoke(control, null);
                    }
                }
            }
        }

        /// <summary>
        ///     Handles the event when the input has finished.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void InputChangedFinished(object sender, EventArgs args)
        {
            var temp = new Angle {AngleInDegrees = 0};

            if (_motor.Rotor != null)
                temp = _motor.Rotor.Angle;

            try
            {
                _motor.SetMotor();
                QuickMotorV2.Events.FireMotorReadyToDraw(this, new EventArgs());
                
                _btnAddPhase.Enabled = true;
                _btnClearPhases.Enabled = true;
                _btnPhaseAutoSet.Enabled = true;
                _phaseDataGridView.Enabled = true;
                _btnAnalyze.Enabled = true;
                _btnRun.Enabled = true;
                _btnGenerateFlux.Enabled = true;
                
                _motorPic.Refresh();
                UpdatePointBlock();

                _rbtnAdvancedLobe.Checked = _motor.Rotor.AreLobeFreeForm;
                _rbtnAdvancedTooth.Checked = _motor.Stator.AreTeethFreeForm;
                _rbtnSimpleTooth.Checked = !_motor.Stator.AreTeethFreeForm;

                _motorReady = true;
            }
            catch (ArgumentException exp)
            {
                _motorPic.ErrorMessage = exp.Message;

                _btnAddPhase.Enabled = false;
                _btnClearPhases.Enabled = false;
                _btnPhaseAutoSet.Enabled = false;
                _phaseDataGridView.Enabled = false;
                _btnAnalyze.Enabled = false;
                _btnRun.Enabled = false;

                for (int i = 0; i < _phaseDataGridView.Rows.Count; i++)
                    _phaseDataGridView[0, i].Value = "Set Teeth";

                if (_motor.Rotor != null) _rbtnAdvancedLobe.Checked = _motor.Rotor.AreLobeFreeForm;
                _rbtnAdvancedTooth.Checked = _motor.Stator.AreTeethFreeForm;
                _rbtnSimpleTooth.Checked = !_motor.Stator.AreTeethFreeForm;

                _motorReady = false;
                _runTableLayout.Enabled = false;
                _sol = null;

            }
            catch (TeethChanged)
            {
                _phaseDataGridView.Rows.Clear();
                _editWindingGroupBox.Enabled = false;

                _motorPic.SelectedWinding = null;
                _motorPic.Refresh();
                UpdatePointBlock();

                if (_motor.Rotor != null) _rbtnAdvancedLobe.Checked = _motor.Rotor.AreLobeFreeForm;
                _rbtnAdvancedTooth.Checked = _motor.Stator.AreTeethFreeForm;
                _rbtnSimpleTooth.Checked = !_motor.Stator.AreTeethFreeForm;

                _motorReady = false;
                _runTableLayout.Enabled = false;
                _sol = null;
            }

            if (_motor.Rotor != null) _motor.Rotor.AddAngle(temp);
        }

        /// <summary>
        ///     Handles the Click event of the _percentMenuStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void PercentMenuStripButtonClick(object sender, EventArgs e)
        {
            _percentMenuStripButton.Checked = !_percentMenuStripButton.Checked;
            _motorPic.ShowCover = _percentMenuStripButton.Checked;
        }

        /// <summary>
        ///     Handles the Click event of the _phaseMenuStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void PhaseMenuStripButtonClick(object sender, EventArgs e)
        {
            _phaseMenuStripButton.Checked = !_phaseMenuStripButton.Checked;
            _motorPic.ShowPhase = _phaseMenuStripButton.Checked;
        }

        /// <summary>
        ///     Handles the Click event of the _firingToolStripMenuButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void FiringToolStripMenuButtonClick(object sender, EventArgs e)
        {
            _firingToolStripMenuButton.Checked = !_firingToolStripMenuButton.Checked;
            _motorPic.ShowFiring = _firingToolStripMenuButton.Checked;
        }

        /// <summary>
        ///     Handles the rotor Moved event.  Selects the
        ///     phase that is firing and highlights it in the
        ///     data-grid-view.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        public void RotorMoved(object sender, EventArgs args)
        {
            foreach (DataGridViewRow row in _phaseDataGridView.Rows)
                row.Selected = ((Phase) row.Cells[_phaseDataGridColumn.Name].Value).IsAngleInPhase(_motor.Rotor.Angle);

            UpdatePointBlock();
        }

        /// <summary>
        ///     Handles the Click event of the _windingAutoSet control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void WindingAutoSetClick(object sender, EventArgs e)
        {
            _motor.ClearPhases();
            _phaseDataGridView.Rows.Clear();
            List<Phase> phases = _motor.AutoPhase();

            foreach (Phase phase in phases)
                AddPhaseDataGridViewRow(phase.StartAngle, phase.ArcOn, phase.ArcOff, phase, phase.PeakCurrent, true,
                                        phase.Name);

            var tempPhases = new List<object>();
            tempPhases.AddRange(phases.ToArray());
            tempPhases.Add("No Phase");

            _windingPhaseInput.NullIndex = tempPhases.Count - 1;

            _windingPhaseInput.Items = tempPhases;

            SetParamsDataGridView();
        }

        /// <summary>
        ///     Handles the Click event of the _loadMotorMenuStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void LoadMotorMenuStripButtonClick(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal) +
                                          "\\Quick Machine\\";
                dialog.Filter = "Motor|*.mot|All Files|*.*";

                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    _loadedMotor = dialog.FileName;
                    LoadMotor(dialog.FileName);
                }
            }

            SetParamsDataGridView();
        }

        public void LoadMotor(string fileName)
        {
            string[] motor;
            Angle rotorAngle;

            using (var file = new StreamReader(fileName))
            {
                if (file.ReadLine() == "IN")
                    InchesMenuStripButtonClick(this, new EventArgs());

                else
                    CentimetersMenuStripButtonClick(this, new EventArgs());

                motor = Regex.Split(file.ReadToEnd(), "\r\n");
            }

            int idx = 0;

            try
            {
                _motor.NumTurns = int.Parse(motor[idx++]);
                _motor.PercentSlotFill = double.Parse(motor[idx++]);
                _motor.WireWidth = double.Parse(motor[idx++]);

                _motor.Stator.CopyOld = true;
                _motor.Stator.NumTeeth = int.Parse(motor[idx++]);
                _motor.Stator.OuterRadius = double.Parse(motor[idx++]);
                _motor.StatorInnerRadius = double.Parse(motor[idx++]);
                _motor.Stator.ToothWidth = double.Parse(motor[idx++]);
                _motor.Stator.ToothTipWidth = double.Parse(motor[idx++]);
                _motor.Stator.ToothHeight = double.Parse(motor[idx++]);
                _motor.Stator.FootHeight = double.Parse(motor[idx++]);
                _motor.Stator.StackLength = double.Parse(motor[idx++]);
                _motor.Stator.CopyOld = false;

                bool ffs = bool.Parse(motor[idx++]);

                _motor.Rotor.CopyOld = true;
                _motor.Rotor.NumLobes = int.Parse(motor[idx++]);
                _motor.Rotor.AirGap = double.Parse(motor[idx++]);
                _motor.Rotor.OuterRadius = double.Parse(motor[idx++]);
                _motor.Rotor.InnerRadius = double.Parse(motor[idx++]);
                _motor.Rotor.LobeWidth = double.Parse(motor[idx++]);
                _motor.Rotor.LobeHeight = double.Parse(motor[idx++]);
                _motor.Rotor.CopyOld = false;


                try
                {
                    _motor.SetMotor();
                }
                catch (TeethChanged)
                {
                }
                catch (ArgumentException)
                {
                    _motor.Windings.Clear();
                }

                bool ffr = bool.Parse(motor[idx++]);
                _motor.Rotor.AreLobeFreeForm = ffr;
                _motor.Stator.AreTeethFreeForm = ffs;

                var angles = new List<Angle>();
                foreach (StatorTooth tooth in _motor.Stator.Teeth)
                {
                    tooth.Load(motor, ref idx);
                    angles.Add(tooth.CenterTheta);
                }

                _motor.Stator.Angles = angles;

                angles = new List<Angle>();
                foreach (RotorLobe lobe in _motor.Rotor.Lobes)
                {
                    lobe.Load(motor, ref idx);
                    angles.Add(lobe.CenterTheta);
                }

                _motor.Rotor.Angles = angles;

                _rbtnAdvancedTooth.Checked = ffs;
                _rbtnSimpleTooth.Checked = !ffs;

                _rbtnAdvancedLobe.Checked = ffr;

                rotorAngle = new Angle {AngleInDegrees = float.Parse(motor[idx++])};

                try
                {
                    _motor.SetMotor();
                    QuickMotorV2.Events.FireMotorReadyToDraw(this, new EventArgs());
                }
                catch (TeethChanged)
                {
                }
                catch (ArgumentException)
                {
                    _motor.Windings.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to read file -- " + ex.Message);
                return;
            }

            foreach (var controlsDicEntry in _allControls)
            {
                foreach (IBindingInputInterface control in controlsDicEntry.Value)
                {
                    MethodInfo controlProp = control.GetType().GetMethod("UpdateValueFromSource");
                    controlProp.Invoke(control, null);
                }
            }

            QuickMotorV2.Events.FireInputChangeFinished(this, new EventArgs());

            List<Winding> windings = _motor.Windings;

            var phases = new MySortedList<Phase>();
            _phaseDataGridView.Rows.Clear();

            _noPhaseTableUpdate = true;

            try
            {
                foreach (Winding winding in windings)
                {
                    winding.IsUniform = bool.Parse(motor[idx++]);

                    if (winding.IsUniform)
                    {
                        winding.NumTurns = int.Parse(motor[idx++]);
                        winding.PercentSlotFill = double.Parse(motor[idx++]);
                        winding.WireWidth = double.Parse(motor[idx++]);
                    }

                    else
                    {
                        winding.NumTurnsNonUniform = int.Parse(motor[idx++]);
                        winding.PercentSlotFillNonUniform = double.Parse(motor[idx++]);
                        winding.WireWidthNonUniform = double.Parse(motor[idx++]);
                    }

                    string dir = motor[idx++];

                    if (dir == "In")
                        winding.Direction = WindingDirection.In;

                    else
                        winding.Direction = WindingDirection.Out;

                    int toothIndex = int.Parse(motor[idx++]);

                    winding.InnerPoint = new FemmPoint(motor[idx++]);
                    winding.OuterPoint = new FemmPoint(motor[idx++]);

                    winding.InnerArcLineAngle = new Angle {AngleInDegrees = float.Parse(motor[idx++])};
                    winding.InnerArcNegAngle = bool.Parse(motor[idx++]);

                    winding.OuterArcLineAngle = new Angle {AngleInDegrees = float.Parse(motor[idx++])};
                    winding.OuterArcNegAngle = bool.Parse(motor[idx++]);
                }

                int count = int.Parse(motor[idx++]);

                for (int j = 0; j < count; j++)
                {
                    Phase phase = _motor.AddPhase(int.Parse(motor[idx++]));

                    phase.StartAngle = new Angle {AngleInRadians = float.Parse(motor[idx++])};
                    phase.ArcOn = new Angle {AngleInRadians = float.Parse(motor[idx++])};
                    phase.ArcOff = new Angle {AngleInRadians = float.Parse(motor[idx++])};
                    phase.PeakCurrent = double.Parse(motor[idx++]);
                    phase.IsSeries = bool.Parse(motor[idx++]);

                    int countLeft = int.Parse(motor[idx++]);

                    for (int k = 0; k < countLeft; k++)
                    {
                        int wIndex = int.Parse(motor[idx++]);

                        foreach (Winding winding in windings)
                        {
                            if (winding.Index == wIndex && winding is LeftWinding)
                                phase.AddWinding(winding);
                        }
                    }

                    int countRight = int.Parse(motor[idx++]);

                    for (int k = 0; k < countRight; k++)
                    {
                        int wIndex = int.Parse(motor[idx++]);

                        foreach (Winding winding in windings)
                        {
                            if (winding.Index == wIndex && winding is RightWinding)
                                phase.AddWinding(winding);
                        }
                    }

                    _phaseDataGridView.Rows.Add();

                    _phaseDataGridView[0, j].Value = "Phase" + (char) ('A' + phase.Index);
                    _phaseDataGridView[1, j].Value = phase.StartAngle.AngleInDegrees;
                    _phaseDataGridView[2, j].Value = phase.ArcOn.AngleInDegrees;
                    _phaseDataGridView[3, j].Value = phase.ArcOff.AngleInDegrees;
                    _phaseDataGridView[4, j].Value = phase.PeakCurrent;
                    _phaseDataGridView[5, j].Value = phase.IsSeries;
                    _phaseDataGridView[6, j].Value = phase;

                    phases.Add(phase);
                }

                _materialsDataGridView.Rows.Clear();
                _motor.Materials.Clear();

                int matCount = int.Parse(motor[idx++]);

                for (int j = 0; j < matCount; j++)
                {
                    var material = new FemmMaterial(Constants.ConvertFileNameFromWolrd(motor[idx++]));
                    material.Index = j;

                    _motor.Materials.Add(material);

                    _materialsDataGridView.Rows.Add();
                    _materialsDataGridView[0, _materialsDataGridView.RowCount - 1].Value = material.Name;
                    _materialsDataGridView[1, _materialsDataGridView.RowCount - 1].Value = "View";
                    _materialsDataGridView[2, _materialsDataGridView.RowCount - 1].Value = material;

                    _statorFEA.SetMaterial(_motor.Materials);
                    _rotorFEA.SetMaterial(_motor.Materials);
                    _windingFEA.SetMaterial(_motor.Materials);
                    _boundaryFEA.SetMaterial(_motor.Materials);
                }
                _statorFEA.SelectedItem = motor[idx++].Trim();
                double mesh = double.Parse(motor[idx++]);
                _statorFEA.Mesh = mesh;

                _rotorFEA.SelectedItem = motor[idx++].Trim();
                mesh = double.Parse(motor[idx++]);
                _rotorFEA.Mesh = mesh;

                _windingFEA.SelectedItem = motor[idx++].Trim();
                mesh = double.Parse(motor[idx++]);
                _windingFEA.Mesh = mesh;

                _boundaryFEA.SelectedItem = motor[idx++].Trim();
                mesh = double.Parse(motor[idx++]);
                _boundaryFEA.Mesh = mesh;

                _scriptOpenFile.FileName = Constants.ConvertFileNameFromWolrd(motor[idx++]);
                _femmOpenFile.FileName = Constants.ConvertFileNameFromWolrd(motor[idx++]);

                int param = int.Parse(motor[idx++]);

                for (int j = 0; j < param; j++)
                {
                    _sweepParamDataGridView.Rows.Add(new DataGridViewRow());
                    SetParamsDataGridView();

                    _sweepParamDataGridView[0, j].Value = motor[idx++];
                    _sweepParamDataGridView[1, j].Value = motor[idx++];
                    _sweepParamDataGridView[2, j].Value = motor[idx++];
                    _sweepParamDataGridView[3, j].Value = motor[idx++];

                    bool temp;

                    if (bool.TryParse(motor[idx], out temp))
                        _sweepParamDataGridView[4, j].Value = temp;

                    else
                        _sweepParamDataGridView[4, j].Value = false;

                    idx++;

                    if (bool.TryParse(motor[idx], out temp))
                        _sweepParamDataGridView[5, j].Value = temp;

                    else
                        _sweepParamDataGridView[4, j].Value = false;
                    idx++;
                }

                bool clicked = bool.Parse(motor[idx++]);

                if (clicked)
                    _rbtnAtAngles.Checked = true;


                int countA = int.Parse(motor[idx++]);
                _atAngleDataGridView.Rows.Clear();

                for (int j = 0; j < countA; j++)
                {
                    _atAngleDataGridView.Rows.Add(new DataGridViewRow());

                    _atAngleDataGridView[0, j].Value = motor[idx++];
                }

                clicked = bool.Parse(motor[idx++]);

                if (clicked)
                    _rbtnTimesPerPeriod.Checked = true;

                _txtTimePerPeriod.Text = motor[idx++];

                clicked = bool.Parse(motor[idx++]);

                if (clicked)
                    _rbtnTimePerRevolution.Checked = true;

                _txtTimesPerRevolution.Text = motor[idx++];

                clicked = bool.Parse(motor[idx++]);

                if (clicked)
                    _rbtnTimesPerPhase.Checked = true;

                _txtTimePerPhase.Text = motor[idx++];

                int points = int.Parse(motor[idx++]);

                _pointBlockDataGridView.Rows.Clear();

                for (int j = 0; j < points; j++)
                {
                    _pointBlockDataGridView.Rows.Add(new DataGridViewRow());

                    _pointBlockDataGridView[0, j].Value = motor[idx++];
                    _pointBlockDataGridView[1, j].Value = motor[idx++];
                    _pointBlockDataGridView[2, j].Value = motor[idx++];

                    if (motor[idx] == "Stator")
                        _pointBlockDataGridView[3, j].Value = FemmGroup.Stator;

                    else if (motor[idx] == "Rotor")
                        _pointBlockDataGridView[3, j].Value = FemmGroup.Rotor;

                    else
                        _pointBlockDataGridView[3, j].Value = FemmGroup.Boundary;

                    idx++;

                    _pointBlockDataGridView[4, j].Value = int.Parse(motor[idx++]);
                }

                _outputCommandsRichTextbox.Text = motor[idx++];
            }

            catch (Exception ex)
            {
                MessageBox.Show("Unable to read file: " + ex.Message);

                _noPhaseTableUpdate = false;
                return;
            }

            _noPhaseTableUpdate = false;

            _motor.Phases = phases;

            var tempPhases = new List<object>();
            tempPhases.AddRange(_motor.Phases.ToList().ToArray());
            tempPhases.Add("No Phase");

            _windingPhaseInput.NullIndex = tempPhases.Count - 1;
            _windingPhaseInput.Items = tempPhases;

            QuickMotorV2.Events.FireInputChangeFinished(this, new EventArgs());
            _motor.Rotor.AddAngle(rotorAngle);
        }

        /// <summary>
        ///     Handles the CellValueChanged event of the _phaseDataGridView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.Windows.Forms.DataGridViewCellEventArgs" /> instance containing the event data.
        /// </param>
        private void PhaseDataGridViewCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_noPhaseTableUpdate)
                return;

            if (e.RowIndex == -1)
                return;

            if (e.ColumnIndex < 1)
                return;

            float angle;

            if (e.ColumnIndex == 1)
            {
                if (float.TryParse(_phaseDataGridView[1, e.RowIndex].Value.ToString(), out angle))
                {
                    ((Phase) _phaseDataGridView[_phaseDataGridColumn.Name, e.RowIndex].Value).StartAngle =
                        new Angle {AngleInDegrees = angle};

                    _motor.ChangeStartAngle((Phase) _phaseDataGridView[_phaseDataGridColumn.Name, e.RowIndex].Value);
                }
                else
                    MessageBox.Show(@"Please enter a valid value");
            }

            if (e.ColumnIndex == 2)
            {
                if (float.TryParse(_phaseDataGridView[2, e.RowIndex].Value.ToString(), out angle))
                    ((Phase) _phaseDataGridView[_phaseDataGridColumn.Name, e.RowIndex].Value).ArcOn =
                        new Angle {AngleInDegrees = angle};

                else
                    MessageBox.Show(@"Please enter a valid value");
            }

            if (e.ColumnIndex == 3)
            {
                if (float.TryParse(_phaseDataGridView[3, e.RowIndex].Value.ToString(), out angle))
                    ((Phase) _phaseDataGridView[_phaseDataGridColumn.Name, e.RowIndex].Value).ArcOff =
                        new Angle {AngleInDegrees = angle};

                else
                    MessageBox.Show(@"Please enter a valid value");
            }

            if (e.ColumnIndex == 4)
            {
                double current;

                if (double.TryParse(_phaseDataGridView[4, e.RowIndex].Value.ToString(), out current))
                    ((Phase) _phaseDataGridView[_phaseDataGridColumn.Name, e.RowIndex].Value).PeakCurrent = current;
            }

            Refresh();

            RotorMoved(this, new EventArgs());
        }

        /// <summary>
        ///     Handles the Click event of the _btnAddPhase control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnAddPhaseClick(object sender, EventArgs e)
        {
            var zero = new Angle {AngleInDegrees = 0};
            var fullCirc = new Angle {AngleInDegrees = 360};

            AddPhaseDataGridViewRow(zero, zero, fullCirc, _motor.AddPhase(_phaseDataGridView.Rows.Count), 20, true,
                                    "Phase" + (char) ('A' + _phaseDataGridView.Rows.Count));

            var tempPhases = new List<object>();
            tempPhases.AddRange(_motor.Phases.ToList().ToArray());
            tempPhases.Add("No Phase");

            _windingPhaseInput.NullIndex = tempPhases.Count - 1;
            _windingPhaseInput.Items = tempPhases;

            SetParamsDataGridView();
        }

        /// <summary>
        ///     Handles the UserDeletedRow event of the _phaseDataGridView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.Windows.Forms.DataGridViewRowEventArgs" /> instance containing the event data.
        /// </param>
        private void PhaseDataGridViewUserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            _motor.RemovePhase((Phase) e.Row.Cells[_phaseDataGridColumn.Index].Value);

            SetParamsDataGridView();
        }

        /// <summary>
        ///     Deletes the rows context menu button item clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">
        ///     The <see cref="System.Windows.Forms.ToolStripItemClickedEventArgs" /> instance containing the event data.
        /// </param>
        private void DeleteRowsContextMenuButtonItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            foreach (DataGridViewRow row in _phaseDataGridView.SelectedRows)
                _motor.RemovePhase((Phase) row.Cells[_phaseDataGridColumn.Index].Value);

            int count = _phaseDataGridView.SelectedRows.Count;

            for (int i = count - 1; i >= 0; i--)
                _phaseDataGridView.Rows.Remove(_phaseDataGridView.SelectedRows[i]);

            SetParamsDataGridView();
        }

        /// <summary>
        ///     Handles the Click event of the _btnClearPhases control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnClearPhasesClick(object sender, EventArgs e)
        {
            _phaseDataGridView.Rows.Clear();
            _motor.ClearPhases();

            _motorPic.SelectedWinding = null;
            _editWindingGroupBox.Enabled = false;
            _motorPic.Refresh();
        }

        /// <summary>
        ///     Handles the Click event of the _btnAnalyze control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnAnalyzeClick(object sender, EventArgs e)
        {
            _motor.ScriptFileName = _scriptOpenFile.FileName;
            _motor.SolutionFileName = _femmOpenFile.FileName;
            _motor.FemmExe = _folderFiles.FemmExe;

            if (SetFEA())
                _motor.WriteFemmFile();
        }

        /// <summary>
        ///     Handles the winding selected event
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">
        ///     The <see cref="QuickMotorV2.Events.WindingSelectEventArgs" /> instance containing the event data.
        /// </param>
        private void WindingSelected(object sender, Events.WindingSelectEventArgs e)
        {
            _editWindingGroupBox.Enabled = true;
            _windingMakeUniform.Checked = e.Winding.IsUniform;

            foreach (IBindingInputInterface bindingInputInterface in _windingControls)
            {
                bindingInputInterface.SetBinding(e.Winding, bindingInputInterface.BindingName);
                bindingInputInterface.UpdateValueFromSource();
            }

            _motorPic.Refresh();
        }

        /// <summary>
        ///     Handles the winding unselected event.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">
        ///     The <see cref="QuickMotorV2.Events.WindingSelectEventArgs" /> instance containing the event data.
        /// </param>
        private void WindingUnSelected(object sender, Events.WindingSelectEventArgs e)
        {
            _editWindingGroupBox.Enabled = false;

            _motorPic.Refresh();
        }

        /// <summary>
        ///     Handles the CheckedChanged event of the _windingMakeUniform control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void WindingMakeUniformCheckedChanged(object sender, EventArgs e)
        {
            _motorPic.SelectedWinding.IsUniform = _windingMakeUniform.Checked;

            if (!_windingMakeUniform.Checked)
            {
                _windingNumTurns.Enabled = true;
                _windingPercentSlotfFll.Enabled = true;
                _windingWidthOfWindingWire.Enabled = true;
            }

            else
            {
                _windingNumTurns.Enabled = false;
                _windingPercentSlotfFll.Enabled = false;
                _windingWidthOfWindingWire.Enabled = false;
            }

            QuickMotorV2.Events.FireInputChangeFinished(this, new EventArgs());
        }

        /// <summary>
        ///     Handles the Click event of the _btnAddFromLibrary control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnAddFromLibraryClick(object sender, EventArgs e)
        {
            using (var fileDialog = new OpenFileDialog())
            {
                fileDialog.InitialDirectory = Directory.GetCurrentDirectory() + "\\Material\\";

                DialogResult results = fileDialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    var material = new FemmMaterial(fileDialog.FileName);
                    material.Index = _materialsDataGridView.RowCount;

                    _motor.Materials.Add(material);

                    _materialsDataGridView.Rows.Add();
                    _materialsDataGridView[0, _materialsDataGridView.RowCount - 1].Value = material.Name;
                    _materialsDataGridView[1, _materialsDataGridView.RowCount - 1].Value = "View";
                    _materialsDataGridView[2, _materialsDataGridView.RowCount - 1].Value = material;

                    _statorFEA.SetMaterial(_motor.Materials);
                    _rotorFEA.SetMaterial(_motor.Materials);
                    _windingFEA.SetMaterial(_motor.Materials);
                    _boundaryFEA.SetMaterial(_motor.Materials);
                }
            }
        }

        /// <summary>
        ///     Handles the CellContentClick event of the _materialsDataGridView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.Windows.Forms.DataGridViewCellEventArgs" /> instance containing the event data.
        /// </param>
        private void MaterialsDataGridViewCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == 1)
            {
                using (var form = new MaterialsForm(_motor.Materials[e.RowIndex]))
                {
                    DialogResult results = form.ShowDialog();

                    if (results == DialogResult.OK)
                    {
                        _motor.Materials[e.RowIndex] = form.Material;
                    }
                }
            }
        }

        #endregion

        private void SetNumberOfSimulations()
        {
            _numSimulations = 1;

            for (int i = 0; i < _sweepParamDataGridView.RowCount - 1; i++)
            {
                double start;
                double end;
                double inc;

                if (
                    !double.TryParse(_sweepParamDataGridView[_startSweepDataGridViewColumn.Index, i].Value.ToString(),
                                     out start))
                    throw new ArgumentException();

                if (
                    !double.TryParse(_sweepParamDataGridView[_finishSweedDataGridViewColumn.Index, i].Value.ToString(),
                                     out end))
                    throw new ArgumentException();

                if (
                    !double.TryParse(
                        _sweepParamDataGridView[_incrementSweedDataGridViewColumn.Index, i].Value.ToString(), out inc))
                    throw new ArgumentException();

                if (_sweepParamDataGridView[_incWithAboveSweepDataGridView.Index, i].Value == null ||
                    (bool) (_sweepParamDataGridView[_incWithAboveSweepDataGridView.Index, i].Value) == false)
                    _numSimulations *= (int) (Math.Abs(end - start)/Math.Abs(inc)) + 1;
            }
        }

        /// <summary>
        ///     Handles the DoWork event of the _backGroundWorker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.ComponentModel.DoWorkEventArgs" /> instance containing the event data.
        /// </param>
        private void _backGroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            _motor.RunSweep(0, 0);

            StaticFunctions.WaitForProcess("femm", 1, 50);
        }

        /// <summary>
        ///     Handles the ProgressChanged event of the _backGroundWorker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.ComponentModel.ProgressChangedEventArgs" /> instance containing the event data.
        /// </param>
        private void _backGroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _semaphore.WaitOne();

            _motorPic.Refresh();
            _progressBar.Value = (int) (e.ProgressPercentage/(double) _numSimulations*100);

            _semaphore.Release();
        }

        /// <summary>
        ///     Handles the RunWorkerCompleted event of the _backGroundWorker control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.ComponentModel.RunWorkerCompletedEventArgs" /> instance containing the event data.
        /// </param>
        private void _backGroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            var combinedFiles = new StringBuilder();
            _motor.OnePhase = string.Empty;

            for (int i = 0; i < _sweepParamDataGridView.RowCount - 1; i++)
                combinedFiles.Append(_sweepParamDataGridView[0, i].Value + ", ");

            for (int i = 0; i < _outputVariables.Count - 1; i++)
                combinedFiles.Append(_outputVariables[i] + ", ");

            combinedFiles.AppendLine(_outputVariables[_outputVariables.Count - 1]);

            string ext = string.Empty;
            string tempResults = _resutlFiles;

            for (Int64 i = 0; i < _motor.Run; i++)
            {
                using (var reader = new StreamReader(tempResults + i + ".txt"))
                    combinedFiles.AppendLine(reader.ReadToEnd());
            }

            using (var writer = new StreamWriter(_combinedFile))
                writer.WriteLine(combinedFiles.ToString());

            _motor.AnglesChange = false;

            _tabControl.Enabled = true;
            _progressBar.Visible = false;

            if (!_doNet)
                return;

            int currIndex = 0;
            int angleIndex = 1;
            int torqueIndex = 2;
            int fluxIndex = 3;

            var input = new List<double[]>();
            var outputDataF = new List<double[]>();
            var outputDataT = new List<double[]>();

            double start = -1;
            double end = 0;

            try
            {
                string[] data;

                using (var reader = new StreamReader(_combinedFile))
                {
                    string file = reader.ReadToEnd();

                    data = file.Split(new[] {'\n'});

                    for (int i = 0; i < data.Length; i++)
                    {
                        data[i] = data[i].Trim();
                    }
                }

                var numData = (uint) (data.Length - 1);
                uint numInput = 2;
                uint numOutput = 1;

                string[] header = data[0].Split(new[] {','});
                char phase = header[fluxIndex][header[fluxIndex].Length - 1];

                for (int i = 1; i < data.Length; i++)
                {
                    var inp = new double[2];
                    var outp = new double[1];
                    var outT = new double[1];

                    string[] line = data[i].Trim().Split(new[] {','});

                    for (int k = 0; k < line.Length; k++)
                        line[k] = line[k].Trim();

                    if (line[0] == "")
                        continue;

                    try
                    {
                        inp[0] = double.Parse(line[currIndex]);
                        inp[1] = double.Parse(line[angleIndex]);
                        outp[0] = double.Parse(line[fluxIndex]);
                        outT[0] = -1*double.Parse(line[torqueIndex]);

                        if (start == -1)
                            start = inp[1];
                        end = inp[1];

                        input.Add(inp);
                        outputDataF.Add(outp);
                        outputDataT.Add(outT);
                    }
                    catch (ArgumentException)
                    {
                        MessageBox.Show("Unable to parse file -- unknown error");
                        _doNet = false;
                        return;
                    }
                }

                var trainingDataF = new TrainingData();
                trainingDataF.SetTrainData((uint) input.Count, numInput, input.ToArray(), numOutput,
                                           outputDataF.ToArray());

                var trainingDataT = new TrainingData();
                trainingDataT.SetTrainData((uint) input.Count, numInput, input.ToArray(), numOutput,
                                           outputDataT.ToArray());

                _phaseNNDataGridView.Rows.Clear();

                Cursor = Cursors.WaitCursor;

                int count = 0;

                _phaseNNDataGridView.Rows.Add(new DataGridViewRow());
                var net = new NeuralNetwork(trainingDataF, true, phase, start, end);
                _phaseNNDataGridView[_errorDataGridViewColumn.Index, count].Value = net.Error;
                _phaseNNDataGridView[_netDataGridViewColumn.Index, count].Value = net;
                _phaseNNDataGridView[_viewLogDataGridView.Index, count].Value = "View Log";
                _phaseNNDataGridView[_editNetDataGridView.Index, count].Value = "Edit Net";
                _phaseNNDataGridView[_phaseDataGridViewColumn.Index, count].Value = "Flux";
                _phaseNNDataGridView[_exportDataDataGridViewColumn.Index, count].Value = "Export Data";
                _phaseNNDataGridView[_plotDataGridViewColumn.Index, count].Value = "Plot";
                _phaseNNDataGridView[_retrainNetDataGridView.Index, count].Value = "Retrain";
                _phaseNNDataGridView[_netSaveGridViewColumn.Index, count].Value = "Save";

                count++;

                _phaseNNDataGridView.Rows.Add(new DataGridViewRow());
                net = new NeuralNetwork(trainingDataT, false, phase, start, end);
                _phaseNNDataGridView[_errorDataGridViewColumn.Index, count].Value = net.Error;
                _phaseNNDataGridView[_netDataGridViewColumn.Index, count].Value = net;
                _phaseNNDataGridView[_viewLogDataGridView.Index, count].Value = "View Log";
                _phaseNNDataGridView[_editNetDataGridView.Index, count].Value = "Edit Net";
                _phaseNNDataGridView[_phaseDataGridViewColumn.Index, count].Value = "Torque";
                _phaseNNDataGridView[_exportDataDataGridViewColumn.Index, count].Value = "Export Data";
                _phaseNNDataGridView[_plotDataGridViewColumn.Index, count].Value = "Plot";
                _phaseNNDataGridView[_retrainNetDataGridView.Index, count].Value = "Retrain";
                _phaseNNDataGridView[_netSaveGridViewColumn.Index, count].Value = "Save";

                

                Cursor = Cursors.Default;
                _loadData = false;
            }


            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                _doNet = false;

                Cursor = Cursors.Default;
            }

            _doNet = false;
        }

        private void setDefaultFilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new DefaultFolderFilesForm(_folderFiles, true))
            {
                DialogResult results = form.ShowDialog();

                if (results == DialogResult.OK)
                {
                    _folderFiles = new DefaultFolderFiles();
                    _scriptOpenFile.DefaultFile = _folderFiles.FemmScriptFolder + "\\" + _folderFiles.ScriptName +
                                                  ".lua";
                    _femmOpenFile.DefaultFile = _folderFiles.FemmMotorFolder + "\\" + _folderFiles.MotorName + ".fem";
                }
            }
        }

        /// <summary>
        ///     Handles the Click event of the _saveMotorMenuStripButton control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void SaveMotorMenuStripButtonClick(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal) +
                                          "\\Quick Machine\\";
                dialog.Filter = "Motor|*.mot|All Files|*.*";

                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamWriter(dialog.FileName))
                    {
                        file.Write(FormToString());
                        _loadedMotor = dialog.FileName;
                    }
                }
            }
        }

        public string FormToString()
        {
            var file = new StringBuilder();

            if (_inchesMenuStripButton.Checked)
                file.AppendLine("IN");

            else
                file.AppendLine("CM");

            file.AppendLine(_motor.Save());

            file.AppendLine(_statorFEA.SelectedItem);
            file.AppendLine(_statorFEA.Mesh.ToString());
            file.AppendLine(_rotorFEA.SelectedItem);
            file.AppendLine(_rotorFEA.Mesh.ToString());
            file.AppendLine(_windingFEA.SelectedItem);
            file.AppendLine(_windingFEA.Mesh.ToString());
            file.AppendLine(_boundaryFEA.SelectedItem);
            file.AppendLine(_boundaryFEA.Mesh.ToString());

            file.AppendLine(Constants.ConvertFileNameToWorld(_scriptOpenFile.FileName));
            file.AppendLine(Constants.ConvertFileNameToWorld(_femmOpenFile.FileName));


            file.AppendLine((_sweepParamDataGridView.Rows.Count - 1).ToString());
            for (int i = 0; i < _sweepParamDataGridView.Rows.Count - 1; i++)
            {
                for (int j = 0; j < _sweepParamDataGridView.ColumnCount; j++)
                {
                    if (_sweepParamDataGridView[j, i].Value == null)
                        file.AppendLine();
                    else
                        file.AppendLine(_sweepParamDataGridView[j, i].Value.ToString());
                }
            }

            file.AppendLine((_rbtnAtAngles.Checked).ToString());

            file.AppendLine((_atAngleDataGridView.RowCount - 1).ToString());
            for (int i = 0; i < _atAngleDataGridView.RowCount - 1; i++)
                file.AppendLine(_atAngleDataGridView[0, i].Value.ToString());

            file.AppendLine(_rbtnTimesPerPeriod.Checked.ToString());
            file.AppendLine(_txtTimePerPeriod.Text);
            file.AppendLine(_rbtnTimePerRevolution.Checked.ToString());
            file.AppendLine(_txtTimesPerRevolution.Text);
            file.AppendLine(_rbtnTimesPerPhase.Checked.ToString());
            file.AppendLine(_txtTimePerPhase.Text);

            file.AppendLine(_pointBlockDataGridView.Rows.Count.ToString());
            for (int i = 0; i < _pointBlockDataGridView.Rows.Count; i++)
            {
                for (int j = 0; j < _pointBlockDataGridView.ColumnCount; j++)
                {
                    if (_pointBlockDataGridView[j, i].Value == null)
                        file.AppendLine();
                    else
                        file.AppendLine(_pointBlockDataGridView[j, i].Value.ToString());
                }
            }

            file.AppendLine(_outputCommandsRichTextbox.Text);

            return file.ToString();
        }

        private void _btnOpenScript_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamReader(dialog.FileName))
                    {
                        _outputCommandsRichTextbox.Text = file.ReadToEnd();
                    }
                }
            }
        }

        private void _btnSaveScript_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamWriter(dialog.FileName))
                    {
                        file.WriteLine(_outputCommandsRichTextbox.Text);
                    }
                }
            }
        }

        private void _closeMenuStripButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void quickMachineManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("Quick_Machine_User_Manual.pdf");
        }

        private void fEMMManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("FEMM_Manual.pdf");
        }

        private void _btnSetDefaultMaterials_Click(object sender, EventArgs e)
        {
            double sMesh;
            double rMesh;
            double wMesh;
            double bMesh;
            string error = "Stator";

            try
            {
                sMesh = _statorFEA.Mesh;
                error = "Rotor";
                rMesh = _rotorFEA.Mesh;
                error = "Winding";
                wMesh = _windingFEA.Mesh;
                error = "Air Gap";
                bMesh = _boundaryFEA.Mesh;
            }
            catch (FormatException)
            {
                MessageBox.Show("Unable to parse " + error + " mesh");
                return;
            }


            File.Copy(Constants.DEFAULT_MATERIAL_FILE_NAME, Constants.DEFAULT_MATERIAL_FILE_NAME + "c", true);
            File.Copy(Constants.DEFAULT_MATERIAL_PATH_FILE_NAME, Constants.DEFAULT_MATERIAL_PATH_FILE_NAME + "c", true);
            File.Copy(Constants.SET_MATERIAL_FILE_NAME, Constants.SET_MATERIAL_FILE_NAME + "c", true);

            try
            {
                using (var writer = new StreamWriter(Constants.DEFAULT_MATERIAL_FILE_NAME))
                {
                    using (var writerP = new StreamWriter(Constants.DEFAULT_MATERIAL_PATH_FILE_NAME))
                    {
                        for (int i = 0; i < _materialsDataGridView.RowCount; i++)
                        {
                            var mat = (FemmMaterial) _materialsDataGridView[2, i].Value;

                            writerP.WriteLine(mat.FileName);
                            writer.WriteLine(mat.ToString());

                            if (i != _materialsDataGridView.RowCount - 1)
                                writer.WriteLine("~");
                        }
                    }
                }

                using (var writer = new StreamWriter(Constants.SET_MATERIAL_FILE_NAME))
                {
                    writer.WriteLine(_statorFEA.SelectedItem);
                    writer.WriteLine(sMesh);

                    writer.WriteLine(_rotorFEA.SelectedItem);
                    writer.WriteLine(rMesh);

                    writer.WriteLine(_windingFEA.SelectedItem);
                    writer.WriteLine(wMesh);

                    writer.WriteLine(_boundaryFEA.SelectedItem);
                    writer.WriteLine(bMesh);
                }

                MessageBox.Show("Default Set");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error - " + ex.Message);

                File.Copy(Constants.DEFAULT_MATERIAL_FILE_NAME + "c", Constants.DEFAULT_MATERIAL_FILE_NAME, true);
                File.Copy(Constants.DEFAULT_MATERIAL_PATH_FILE_NAME + "c", Constants.DEFAULT_MATERIAL_PATH_FILE_NAME,
                          true);
                File.Copy(Constants.SET_MATERIAL_FILE_NAME + "c", Constants.SET_MATERIAL_FILE_NAME, true);
            }
        }

        private void deleteRowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string sItem = _statorFEA.SelectedItem;
            string rItem = _rotorFEA.SelectedItem;
            string wItem = _windingFEA.SelectedItem;
            string bItem = _boundaryFEA.SelectedItem;

            foreach (DataGridViewRow row in _materialsDataGridView.SelectedRows)
                _motor.Materials.Remove((FemmMaterial) row.Cells[2].Value);

            while (_materialsDataGridView.SelectedRows.Count > 0)
                _materialsDataGridView.Rows.Remove(_materialsDataGridView.SelectedRows[0]);

            for (int i = 0; i < _materialsDataGridView.RowCount; i++)
                ((FemmMaterial) _materialsDataGridView[2, i].Value).Index = i;

            _statorFEA.SetMaterial(_motor.Materials);
            _rotorFEA.SetMaterial(_motor.Materials);
            _windingFEA.SetMaterial(_motor.Materials);
            _boundaryFEA.SetMaterial(_motor.Materials);

            _statorFEA.SelectedItem = sItem;
            _rotorFEA.SelectedItem = rItem;
            _boundaryFEA.SelectedItem = bItem;
            _windingFEA.SelectedItem = wItem;

            if (_statorFEA.SelectedIndex == -1)
                _statorFEA.SelectedIndex = 0;
            if (_rotorFEA.SelectedIndex == -1)
                _rotorFEA.SelectedIndex = 0;
            if (_windingFEA.SelectedIndex == -1)
                _windingFEA.SelectedIndex = 0;
            if (_boundaryFEA.SelectedIndex == -1)
                _boundaryFEA.SelectedIndex = 0;
        }

        private void clearMotorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _loadedMotor = string.Empty;

            LoadMotor(Constants.CLEAR_MOT);

            _motorPic.Refresh();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            bool change = false;

            if (_loadedMotor != null && _loadedMotor != string.Empty)
            {
                using (var reader = new StreamReader(_loadedMotor))
                {
                    string temp = reader.ReadToEnd();

                    if (temp != FormToString())
                        change = true;
                }
            }

            else
            {
                using (var reader = new StreamReader(Constants.CLEAR_MOT))
                {
                    string temp = reader.ReadToEnd();
                    string temp2 = FormToString();

                    temp2 = temp2.Replace("NaN", "0");
                    temp = temp.Replace("NaN", "0");

                    if (temp != temp2)
                        change = true;
                }
            }

            if (!change)
                return;

            DialogResult result = MessageBox.Show("Do you wish to save your work?", "Save Changes",
                                                  MessageBoxButtons.YesNoCancel, MessageBoxIcon.Asterisk,
                                                  MessageBoxDefaultButton.Button1);

            if (result == DialogResult.Yes)
            {
                SaveMotorMenuStripButtonClick(this, new EventArgs());
            }
            if (result == DialogResult.Cancel)
                e.Cancel = true;
        }

        private void deleteSelectedRowrowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            while (_pointBlockDataGridView.SelectedRows.Count > 0)
            {
                _pointBlockDataGridView.Rows.Remove(_pointBlockDataGridView.SelectedRows[0]);
            }
        }

        private void deleteSelectedRowRowsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            while (_atAngleDataGridView.SelectedRows.Count > 0)
                _atAngleDataGridView.Rows.Remove(_atAngleDataGridView.SelectedRows[0]);
        }

        /// <summary>
        ///     Handles the Click event of the _btnShapeTooth control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnShapeToothClick(object sender, EventArgs e)
        {
            using (var file = new StreamWriter(Constants.USER_FOLDER + "shapeToothTemp.mot"))
            {
                file.Write(FormToString());
            }

            using (
                var objectShape =
                    new ObjectShape<SharedFemmStator>(
                        new List<SymmetricFemmObjectShared<SharedFemmStator>>(_motor.Stator.Teeth), _motor,
                        _statorOuterRadius.Units == "in"))
            {
                DialogResult result = objectShape.ShowDialog();

                if (result == DialogResult.OK)
                {
                    _motor.Stator.CopyTeethFemmData();
                    Refresh();
                }
                else
                {
                    LoadMotor(Constants.USER_FOLDER + "shapeToothTemp.mot");
                }

                File.Delete(Constants.USER_FOLDER + "shapeToothTemp.mot");
            }
        }

        private void _rbtnAdvanced_CheckedChanged(object sender, EventArgs e)
        {
            _statorFootHeight.Enabled = !_rbtnAdvancedTooth.Checked;
            _statorToothWidth.Enabled = !_rbtnAdvancedTooth.Checked;
            _btnShapeTooth.Enabled = _rbtnAdvancedTooth.Checked;
            _motor.Stator.AreTeethFreeForm = _rbtnAdvancedTooth.Checked;

            try
            {
                _motor.SetMotor();
            }
            catch (ArgumentException)
            {
            }
            catch (TeethChanged)
            {
            }

            _motorPic.Refresh();
        }

        private void _rBtnAdvancedLobe_CheckedChanged(object sender, EventArgs e)
        {
            _motor.Rotor.AreLobeFreeForm = _rbtnAdvancedLobe.Checked;
            _btnShapeLobe.Enabled = _rbtnAdvancedLobe.Checked;

            try
            {
                _motor.SetMotor();
            }
            catch (ArgumentException)
            {
            }
            catch (TeethChanged)
            {
            }

            _motorPic.Refresh();
        }

        /// <summary>
        ///     Handles the Click event of the _btnShapeLobe control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnShapeLobeClick(object sender, EventArgs e)
        {
            using (var file = new StreamWriter(Constants.USER_FOLDER + "shapeLobeTemp.mot"))
            {
                file.Write(FormToString());
            }

            using (
                var objectShape =
                    new ObjectShape<SharedFemmRotor>(
                        new List<SymmetricFemmObjectShared<SharedFemmRotor>>(_motor.Rotor.Lobes), _motor,
                        _statorOuterRadius.Units.Equals("in")))
            {
                DialogResult result = objectShape.ShowDialog();

                if (result != DialogResult.OK)
                {
                    LoadMotor(Constants.USER_FOLDER + "shapeLobeTemp.mot");
                    return;
                }

                _motor.Rotor.CopyLobeFemmData();
                Refresh();                
            }
        }

        /// <summary>
        ///     Handles the Click event of the _btnSetAngle control.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">
        ///     The <see cref="System.EventArgs" /> instance containing the event data.
        /// </param>
        private void BtnSetAngleClick(object sender, EventArgs e)
        {
            using (var form = new SetAngles<SharedFemmStator>())
            {
                form.StringId = "Stator Tooth";
                form.ObjectList = _motor.Stator.Teeth;

                DialogResult result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    _motor.Stator.Angles = form.Angles;
                    QuickMotorV2.Events.FireInputChanged(this, new Events.InputChangedEventArgs(100, "test"));
                }

                _motorPic.Refresh();
            }
        }

        private void _btnSetLobeAngle_Click(object sender, EventArgs e)
        {
            using (var form = new SetAngles<SharedFemmRotor>())
            {
                form.StringId = "Rotor Lobe";
                form.ObjectList = _motor.Rotor.Lobes;

                DialogResult result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    _motor.Rotor.Angles = form.Angles;
                    QuickMotorV2.Events.FireInputChanged(this, new Events.InputChangedEventArgs(100, "test"));
                }

                _motorPic.Refresh();
            }
        }

        private void _rbtnAdvancedLobe_Click(object sender, EventArgs e)
        {
            _rbtnAdvancedLobe.Checked = !_rbtnAdvancedLobe.Checked;
        }

        private void rotateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyShapeToolStripMenuItem.Checked = false;
            rotateToolStripMenuItem.Checked = true;

            _motorPic.RotorClickRotate = true;
        }

        private void copyShapeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rotateToolStripMenuItem.Checked = false;
            copyShapeToolStripMenuItem.Checked = true;

            _motorPic.RotorClickRotate = false;
        }

        private void _btnApproxWindingArea_Click(object sender, EventArgs e)
        {
            using (var form = new ApproximateArea())
            {
                form.Motor = _motor;
                DialogResult result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    _motorNumTurns.Value = form.NumTurns;

                    QuickMotorV2.Events.FireInputChanged(this, new Events.InputChangedEventArgs(2, "Num Turns"));
                }
            }
        }

        private void _btnLoadFlux_Click(object sender, EventArgs e)
        {
            TrainingData[] trainingData;
            char phase;
            double start, end;

            using (var fileDialog = new OpenFileDialog())
            {
                DialogResult result = fileDialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    using (var fluxLoadForm = new FluxLoadForm())
                    {
                        fluxLoadForm.FileName = fileDialog.FileName;

                        result = fluxLoadForm.ShowDialog();

                        if (result == DialogResult.OK)
                        {
                            trainingData = fluxLoadForm.Data;
                            phase = fluxLoadForm.Phase;
                            end = fluxLoadForm.End;
                            start = fluxLoadForm.Start;
                        }

                        else
                            return;
                    }
                }

                else
                    return;
            }

            _phaseNNDataGridView.Rows.Clear();

            Cursor = Cursors.WaitCursor;

            int count = 0;
            _phaseNNDataGridView.Rows.Add();
            var net = new NeuralNetwork(trainingData[0], true, phase, start, end);
            _phaseNNDataGridView[_errorDataGridViewColumn.Index, count].Value = net.Error;
            _phaseNNDataGridView[_netDataGridViewColumn.Index, count].Value = net;
            _phaseNNDataGridView[_viewLogDataGridView.Index, count].Value = "View Log";
            _phaseNNDataGridView[_editNetDataGridView.Index, count].Value = "Edit Net";
            _phaseNNDataGridView[_phaseDataGridViewColumn.Index, count].Value = "Flux";
            _phaseNNDataGridView[_exportDataDataGridViewColumn.Index, count].Value = "Export Data";
            _phaseNNDataGridView[_plotDataGridViewColumn.Index, count].Value = "Plot";
            _phaseNNDataGridView[_retrainNetDataGridView.Index, count].Value = "Retrain";
            _phaseNNDataGridView[_netSaveGridViewColumn.Index, count].Value = "Save";

            count++;

            _phaseNNDataGridView.Rows.Add();
            net = new NeuralNetwork(trainingData[1], false, phase, start, end);
            _phaseNNDataGridView[_errorDataGridViewColumn.Index, count].Value = net.Error;
            _phaseNNDataGridView[_netDataGridViewColumn.Index, count].Value = net;
            _phaseNNDataGridView[_viewLogDataGridView.Index, count].Value = "View Log";
            _phaseNNDataGridView[_editNetDataGridView.Index, count].Value = "Edit Net";
            _phaseNNDataGridView[_phaseDataGridViewColumn.Index, count].Value = "Torque";
            _phaseNNDataGridView[_exportDataDataGridViewColumn.Index, count].Value = "Export Data";
            _phaseNNDataGridView[_plotDataGridViewColumn.Index, count].Value = "Plot";
            _phaseNNDataGridView[_retrainNetDataGridView.Index, count].Value = "Retrain";
            _phaseNNDataGridView[_netSaveGridViewColumn.Index, count].Value = "Save";


            Cursor = Cursors.Default;
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == _viewLogDataGridView.Index)
            {
                using (var form = new LogForm())
                {
                    form.Log =
                        ((NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, e.RowIndex].Value).Log;
                    form.ShowDialog();
                }
            }

            if (e.ColumnIndex == _exportDataDataGridViewColumn.Index)
            {
                using (var form = new ExportForm())
                {
                    form.Net = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, e.RowIndex].Value;
                    form.ShowDialog();
                }
            }

            if (e.ColumnIndex == _plotDataGridViewColumn.Index)
            {
                try
                {
                    using (var form = new PlotForm())
                    {
                        form.Net = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, e.RowIndex].Value;
                        form.ShowDialog();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("You must have Matlab to use the plot function");
                }
            }

            if (e.ColumnIndex == _retrainNetDataGridView.Index)
            {
                var net = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, e.RowIndex].Value;

                Cursor = Cursors.WaitCursor;
                net.ResTrain();
                Cursor = Cursors.Default;

                _phaseNNDataGridView[_errorDataGridViewColumn.Index, e.RowIndex].Value = net.Error;
            }

            if (e.ColumnIndex == _editNetDataGridView.Index)
            {
                using (var form = new EditNetwork())
                {
                    form.Net = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, e.RowIndex].Value;

                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _phaseNNDataGridView[_netDataGridViewColumn.Index, e.RowIndex].Value = form.Net;
                        _phaseNNDataGridView[_errorDataGridViewColumn.Index, e.RowIndex].Value = form.Net.Error;
                    }
                }
            }

            if (e.ColumnIndex == _netSaveGridViewColumn.Index)
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string output =
                            ((NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, e.RowIndex].Value).Save();

                        using (StreamWriter writer = new StreamWriter(dialog.FileName))
                            writer.Write(output);
                    }
                }
            }
        }

        private void _btnGenerateFlux_Click(object sender, EventArgs e)
        {
            if (_motor == null || _motor.Phases == null)
                return;

            double startCurrent;
            double endCurrent;
            double incCurrent;
            double startAngle;
            double endAngle;
            double incAngle;

            if (!double.TryParse(_txtMinCurrent.Text, out startCurrent))
            {
                _errorProvider.SetError(_txtMinCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMaxCurrent.Text, out endCurrent))
            {
                _errorProvider.SetError(_txtMaxCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtIncCurrent.Text, out incCurrent))
            {
                _errorProvider.SetError(_txtIncCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMinAngle.Text, out startAngle))
            {
                _errorProvider.SetError(_txtMinAngle, "Please enter a valid number");
                return;
            }

            if (!double.TryParse(_txtMaxAngle.Text, out endAngle))
            {
                _errorProvider.SetError(_txtMaxAngle, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtIncAngle.Text, out incAngle))
            {
                _errorProvider.SetError(_txtIncAngle, "Please enter a valid number");
                return;
            }
            if (_cmbPhaseTrans.SelectedItem == null)
            {
                _errorProvider.SetError(_cmbPhaseTrans, "Please selected Phase");
                return;
            }

            if (endAngle < startAngle)
                endAngle += 360;

            _errorProvider.SetError(_txtMinCurrent, "");
            _errorProvider.SetError(_txtMaxCurrent, "");
            _errorProvider.SetError(_txtIncCurrent, "");
            _errorProvider.SetError(_txtMinAngle, "");
            _errorProvider.SetError(_txtMaxAngle, "");
            _errorProvider.SetError(_txtIncAngle, "");
            _errorProvider.SetError(_cmbPhaseTrans, "");

            string temp = "Phase" + _cmbPhaseTrans.SelectedItem + " Peak Current";
            _motor.OnePhase = _cmbPhaseTrans.SelectedItem.ToString();
            var output =
                new StringBuilder(
                    "-- Select the rotor\nmo_groupselectblock(2)\n-- Calculating the torque acting on the rotor\nTorque = mo_blockintegral(22)\n-- Output the value to file\nwrite(default_file, Torque)\n");

            output.AppendLine("c, v, Flux" + _cmbPhaseTrans.SelectedItem + " = mo_getcircuitproperties(\"Phase " +
                              _cmbPhaseTrans.SelectedItem + "\")");
            output.AppendLine("write(default_file, \", \")");
            output.AppendLine("write(default_file, Flux" + _cmbPhaseTrans.SelectedItem + ")\n");

            _symmetry = new Angle {AngleInDegrees = (float) (endAngle - startAngle)};
            
            _sweepParamDataGridView.Rows.Clear();            
            _outputCommandsRichTextbox.Clear();

            _rbtnAtAngles.Checked = true;

            _sweepParamDataGridView.Rows.Add(new DataGridViewRow());
            _sweepParamDataGridView[0, 0].Value = temp;

            _sweepParamDataGridView[1, 0].Value = _txtMinCurrent.Text;
            _sweepParamDataGridView[2, 0].Value = _txtMaxCurrent.Text;
            _sweepParamDataGridView[3, 0].Value = _txtIncCurrent.Text;
            
            _atAngleDataGridView.Rows.Clear();

            Angle sA = new Angle() { AngleInDegrees = (float)startAngle };
            Angle eA = new Angle() { AngleInDegrees = (float)endAngle };

            double diff = Angle.Diff(sA, eA).AngleInDegrees;

            int k = 0;
            for (; diff >= 0; startAngle += incAngle)
            {
                if (diff - incAngle < 0)
                    startAngle = endAngle;

                _atAngleDataGridView.Rows.Add(new DataGridViewRow());
                _atAngleDataGridView[0, k].Value = startAngle;
                diff = diff - incAngle;
                k++;
            }

            _outputCommandsRichTextbox.Text = output.ToString();
            _doNet = true;
            _loadData = true;

            _progressBar.Visible = true;
            
            BtnRunClick(this, new EventArgs());
        }

        private void _btnAutoSetTrans_Click(object sender, EventArgs e)
        {
            Angle symmetry = _motor.Stator.Teeth[1].CenterTheta - _motor.Stator.Teeth[0].CenterTheta;
            symmetry = symmetry/2;

            Angle temp2 = (_motor.Rotor.Lobes[1].CenterTheta - _motor.Rotor.Lobes[0].CenterTheta)/2;            

            if (temp2.AngleInDegrees < symmetry.AngleInDegrees)
                symmetry = temp2;
            
            _txtMinAngle.Text = (_motor.Stator.Teeth[0].CenterTheta - symmetry).AngleInDegrees.ToString();
            _txtMaxAngle.Text = _motor.Stator.Teeth[0].CenterTheta.AngleInDegrees.ToString();
            _txtIncAngle.Text = "1";

            string temp = _motor.Stator.Teeth[0].WindingLeft.Phase.ToString();

            _cmbPhaseTrans.SelectedItem = _motor.Stator.Teeth[0].WindingLeft.Phase;
        }

        private void _btnLoadNet_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    NeuralNetwork net = new NeuralNetwork();

                    using (StreamReader reader = new StreamReader(dialog.FileName))
                        net.Load(reader.ReadToEnd());

                    for (int i = 0; i < _phaseNNDataGridView.RowCount; i++)
                    {
                        NeuralNetwork n =
                            (NeuralNetwork) _phaseNNDataGridView.Rows[i].Cells[_netDataGridViewColumn.Index].Value;

                        if (n.IsFlux == net.IsFlux)
                        {
                            _phaseNNDataGridView.Rows[i].Cells[_netDataGridViewColumn.Index].Value = net;
                            _phaseNNDataGridView.Rows[i].Cells[_errorDataGridViewColumn.Index].Value = net.Error;

                            return;
                        }
                    }

                    _phaseNNDataGridView.Rows.Add();
                    int count = _phaseNNDataGridView.RowCount - 1;
                    _phaseNNDataGridView[_errorDataGridViewColumn.Index, count].Value = net.Error;
                    _phaseNNDataGridView[_netDataGridViewColumn.Index, count].Value = net;
                    _phaseNNDataGridView[_viewLogDataGridView.Index, count].Value = "View Log";
                    _phaseNNDataGridView[_editNetDataGridView.Index, count].Value = "Edit Net";
                    _phaseNNDataGridView[_phaseDataGridViewColumn.Index, count].Value = net.IsFlux ? "Flux" : "Torque";
                    _phaseNNDataGridView[_exportDataDataGridViewColumn.Index, count].Value = "Export Data";
                    _phaseNNDataGridView[_plotDataGridViewColumn.Index, count].Value = "Plot";
                    _phaseNNDataGridView[_retrainNetDataGridView.Index, count].Value = "Retrain";
                    _phaseNNDataGridView[_netSaveGridViewColumn.Index, count].Value = "Save";
                }
            }
        }

        private void _btnStartRun_Click(object sender, EventArgs e)
        {
            if (_btnStartRun.Text == "Start")
            {
                _runTableLayout.Controls.Remove(this._outputGroupBox);
                _runTableLayout.Controls.Add(_debugGroupBox, 0, 2);
                _sol.MotorControlScrip = _txtMotorControl.Text;
                Enable(false);
                _btnRunSol.Enabled = false;

                _motorPic.LockedDown = true;
                _locked = true;
                
                _sol.DriverControlScrip = _txtDriverControlScript.Text;
                _sol.MotorControlScrip = _txtMotorControl.Text;
                _sol.OutputScript = _txtOutput.Text;

                _sol.OutputFile = _transOutputFile.FileName;

                _runFull = false;
                _backgroundWorkerSol.RunWorkerAsync();

                _btnStartRun.Text = "Restart";                
                return;
            }

            lock (_lockObject)
            {
                _sol.DoReset = true;
            }
        }

        private void Enable(bool enable)
        {
            _geometryTableLayout.Enabled = enable;
            _finiteElementBaseTableLayout.Enabled = enable;
            _windingTableLayoutPanel.Enabled = enable;
            _transientTableLayout.Enabled = enable;
            _optimizeBaseTableLayoutPanel.Enabled = enable;
            _btnSaveOutputScript.Enabled = enable;
            _btnOpenOutputScript.Enabled = enable;
            _transOutputFile.Enabled = enable;
            _txtOutput.Enabled = enable;
        }

        private void _btnRunSol_Click(object sender, EventArgs e)
        {
            if (_btnRunSol.Text == "Run Script")
            {
                _runTableLayout.Controls.Remove(this._outputGroupBox);
                _runTableLayout.Controls.Add(_debugGroupBox, 0, 2);

                _recorded = true;
                _tranRunTableLayout.Enabled = false;                
                _startTransTableLayoutPanel.Enabled = false;
                Enable(false);

                _sol.DriverControlScrip = _txtDriverControlScript.Text;
                _sol.MotorControlScrip = _txtMotorControl.Text;
                _sol.OutputScript = _txtOutput.Text;

                _sol.OutputFile = _transOutputFile.FileName;

                _motorPic.LockedDown = true;
                _locked = true;

                _runFull = true;

                lock(_lockObject)
                    _sol.ContinueRun = true;

                _backgroundWorkerSol.RunWorkerAsync();
                _btnRunSol.Text = "Abort";
                return;
            }
                
            lock (_lockObject)
                _sol.ContinueRun = false;

            _btnRunSol.Text = "Run Script";


        }

        private void _btnEndRun_Click(object sender, EventArgs e)
        {
            lock (_lockObject)
                _sol.ContinueRun = false;
        }

        private void _backgroundWorkerSol_DoWork(object sender, DoWorkEventArgs e)
        {
             if (_sol == null)
             {
                 MessageBox.Show("Solution object does not exist");
                 return;
            }
            _sol.ContinueRun = true;
                if (_runFull)
                    _sol.RunScript();
                else
                    _sol.Run();
        }

        private void _backgroundWorkerSol_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            lock (_lockObject)
            {
                if(_rbtnUpdatePic.Checked)
                    _motorPic.Refresh();

                SetLabels();
            }
        }

        private void _backgroundWorkerSol_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            Enable(true);
            _tranRunTableLayout.Enabled = true;
            _btnRunSol.Enabled = true;
            _startTransTableLayoutPanel.Enabled = true;

            _motorPic.LockedDown = false;
            _locked = false;
            _btnStartRun.Text = "Start";
            _btnRunSol.Text = "Run Script";
            
            _runTableLayout.Controls.Remove(_debugGroupBox);
            _runTableLayout.Controls.Add(_outputGroupBox, 0, 2);

            _sol.CloseFile();

            if (e.Error != null && e.Error.GetType() != typeof(AbortException))
            {
                MessageBox.Show(e.Error.Message);
                _phaseNNDataGridView_CellValueChanged(this, new DataGridViewCellEventArgs(0, 0));

                return;
            }

            if (_recorded)
            {
                using (var form = new GraphDataForm(_sol.OutputFile))
                {
                    form.ShowDialog();
                }

                _recorded = false;
            }
        }

        private void CreateTransSol(NeuralNetwork flux, NeuralNetwork torque)
        {            
            _sol = new TransSol(flux, torque, _motor, _lockObject);
            _sol.MotorControlScrip = _txtMotorControl.Text;
            _sol.BackgroundWorker = _backgroundWorkerSol;
            foreach (Control control in _tranRunTableLayout.Controls)
            {
                if (control is IBindingInputInterface)
                {
                    ((IBindingInputInterface) control).BindingSource = _sol;
                    ((IBindingInputInterface) control).UpdateSourceFromValue();
                }
            }

            foreach (Control control in _dynoTableLayout.Controls)
            {
                if (control is IBindingInputInterface)
                {
                    ((IBindingInputInterface) control).BindingSource = _sol;
                    ((IBindingInputInterface) control).UpdateSourceFromValue();
                }
            }

            _displayRateUserControl.BindingSource = _sol;
            _displayRateUserControl.UpdateSourceFromValue();

            _displayRateUserControl.MinValue = 0.0005;

        }

        private void _phaseNNDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs ex)
        {
            int count = _phaseNNDataGridView.RowCount;

            if (count < 2)
                return;                

            NeuralNetwork flux = null;
            NeuralNetwork torque = null;
            
            if (_phaseNNDataGridView[_netDataGridViewColumn.Index, 0].Value == null)
                return;

            if (((NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, 0].Value).IsFlux)
                flux = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, 0].Value;
            else
                torque = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, 0].Value;
            
            if (_phaseNNDataGridView[_netDataGridViewColumn.Index, 1].Value == null)
                return;

            if (((NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, 1].Value).IsFlux)
                flux = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, 1].Value;
            else
                torque = (NeuralNetwork) _phaseNNDataGridView[_netDataGridViewColumn.Index, 1].Value;
            
            if (flux == null)
                return;
            if (torque == null)
                return;

            if (_motorReady)
            {
                CreateTransSol(flux, torque);
                _runTableLayout.Enabled = true;
            }
        }

        /// <summary>
        /// *********WARNING***************
        /// Must have lock to call
        /// </summary>
        private void SetLabels()
        {
            _lblTime.Text = String.Format("Time: {0:0.00000} sec", _sol.Time);
            _lblAngle.Text = String.Format("Angle: {0:0.00} deg", _sol.X[0]*180/Math.PI);
            _lblSpeed.Text = String.Format("Speed: {0:0.000} RPM", _sol.X[1]*60/(2*Math.PI));
            _lblLoadTorque.Text = String.Format("Load Torque: {0:0.00} N*m", _sol.X[2]);
            _lblVoltage.Text = String.Format("Voltage: {0:0.00} V", _sol.Volts);
            _lblElectricTorque.Text = String.Format("Electric Torque: {0:0.00} N*m", _sol.ElectricTorque);

            _lblPhaseCurrent.Text = String.Format("Current: {0:0.00000} amp", _sol.X[3 + _cmbPhaseRun.SelectedIndex]);
            _lblPhaseVoltage.Text = String.Format("Voltage: {0:0.00} V",
                                                  _sol.VoltsTable[_cmbPhaseRun.SelectedIndex]);
            _lblPhaseTorque.Text = String.Format("Torque: {0:0.00000} N*m", _sol.Torque[_cmbPhaseRun.SelectedIndex]);
            _lblDPhiDI.Text = String.Format("dPhi/Di: {0:0.00000000}", _sol.DPhiDi[_cmbPhaseRun.SelectedIndex]);
            _lblDPhiDTheta.Text = String.Format("dPhi/DTheta: {0:0.00000000}",
                                                _sol.DPhiDTheta[_cmbPhaseRun.SelectedIndex]);

            if(_txtDebug.Text != _sol.Debug)
                _txtDebug.Text = _sol.Debug;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            _sol.Rate = (_videoSpeedTrackBar.Maximum - _videoSpeedTrackBar.Value);
        }

        private void _btnPause_Click(object sender, EventArgs e)
        {
            
            if(_btnPause.Text == "Pause")
            {
                lock (_lockObject)
                    _sol.Wait = true;

                _btnPause.Text = "Un-Pause";

                return;
            }

            if(_btnPause.Text == "Un-Pause")
            {
                lock (_lockObject)
                    _sol.Wait = false;

                _btnPause.Text = "Pause";

            }
        }

        private void _cmbPhaseRun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(_locked)
            {
                lock (_lockObject)
                {
                    SetLabels();
                }
            }
        }

        private void _rbtnUpdatePic_Click(object sender, EventArgs e)
        {
            _rbtnUpdatePic.Checked = !_rbtnUpdatePic.Checked;
        }

        private void _rbtnSpeedFixed_CheckedChanged(object sender, EventArgs e)
        {
            if (!_rbtnSpeedFixed.Checked)
                return;

            lock (_lockObject)
                _sol.Fix = TransSol.Fixed.Speed;                            
        }

        private void _rbtnFixedTorque_CheckedChanged(object sender, EventArgs e)
        {
            if(!_rbtnFixedTorque.Checked)
                return;

            lock (_lockObject)
                _sol.Fix = TransSol.Fixed.Toruqe;
        }

        private void _btnRecord_Click(object sender, EventArgs e)
        {
            if (_btnRecord.Text == "Record")
            {
                _recorded = true;
                _sol.Recording = true;
                _btnRecord.Text = "End Recording";
            }

            else
            {
                _sol.Recording = false;
                _btnRecord.Text = "Record";
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            
            using (var file = new OpenFileDialog())
            {
                DialogResult result = file.ShowDialog();

                if (result == DialogResult.OK)
                {
                    using (var form = new GraphDataForm(file.FileName))
                    {
                        form.ShowDialog();
                    }
                }
            }
        }

        private void _btnOpenScriptTran_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamReader(dialog.FileName))
                    {
                        _txtMotorControl.Text = file.ReadToEnd();
                    }
                }
            }
        }

        private void _btnSaveScriptTran_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamWriter(dialog.FileName))
                    {
                        file.WriteLine(_txtMotorControl.Text);
                    }
                }
            }

        }

        private void _btnOpenScriptDriver_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamReader(dialog.FileName))
                    {
                        _txtDriverControlScript.Text = file.ReadToEnd();
                    }
                }
            }
        }

        private void _btnSaveScriptDriver_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamWriter(dialog.FileName))
                    {
                        file.WriteLine(_txtDriverControlScript.Text);
                    }
                }
            }
        }

        private void _btnOpenOutputScript_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamReader(dialog.FileName))
                    {
                        _txtOutput.Text = file.ReadToEnd();
                    }
                }
            }
        }

        private void _btnSaveOutputScript_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                DialogResult results = dialog.ShowDialog();

                if (results == DialogResult.OK)
                {
                    using (var file = new StreamWriter(dialog.FileName))
                    {
                        file.WriteLine(_txtOutput.Text);
                    }
                }
            }
        }

        private void transientEquationToolStripMenuItem_Click(object sender, EventArgs e)
        {            
            Process.Start("TransientEQ.pdf");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _recordPic = !_recordPic;

            double ub;
            if (_recordPic)
            {

                if (!SetFEA())
                {
                    MessageBox.Show("Motor materials are unset");
                    return;
                }                
            _motor.ScriptFileName = _scriptOpenFile.FileName;
            _motor.FemmExe = _folderFiles.FemmExe;
                using (var dialog = new FLuxLinkageMaxMin())
                {
                    dialog.FileLocation = _femmOpenFile.FileName;

                    DialogResult results = dialog.ShowDialog();

                    if (results == DialogResult.OK)
                    {
                        
                        lock (_lockObject)
                        {
                            _motor.FemmStyle = ProcessWindowStyle.Normal;
                            _motor.SolutionFileName = dialog.FileLocation;
                            _motor.OutputTransient = dialog.Output;
                        }
                    }
                    else
                    {
                        _recordPic = false;
                        return;
                    }
                        
                }

                button2.Text = "Stop";
            }
            else
                button2.Text = "Record Pic";

            _sol.RecordingPic = _recordPic;


        }

        private void _tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}