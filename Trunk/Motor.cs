 using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
 using System.Globalization;
 using System.IO;
using System.Linq;
 using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public class Motor
    {
        /// <summary>
        /// Stator inner radius
        /// </summary>
        private double _statorInnerRadius;

        public ProcessWindowStyle FemmStyle { get; set; }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Motor"/> class.
        /// </summary>
        public Motor(DataGridView pointBlock, DataGridView sweep)
        {
            FemmStyle = ProcessWindowStyle.Minimized;
            Rotor = new Rotor();
            Phases = new MySortedList<Phase>();
            Stator = new Stator();
            Windings = new List<Winding>();
            Materials = new List<FemmMaterial>();

            IndexOfWindingInEdit = -1;
            AnglesChange = false;

            PointBlock = pointBlock;
            SweepDataGridView = sweep;

            Events.InputChangedSweep += InputChangedSweep;
            OnePhase = string.Empty;
        }

        /// <summary>
        /// Gets or sets the femm exe file name
        /// </summary>
        /// <value>The femm exe.</value>
        /// <remarks></remarks>
        public string FemmExe { get; set; }

        public string OnePhase { get; set; }

        /// <summary>
        /// TODO: Find a better way of doing this
        /// Gets the point block
        /// </summary>
        public DataGridView PointBlock { get; private set; }

        /// <summary>
        /// Gets or sets the output commands for the lua script
        /// </summary>
        /// <value>
        /// The output commands.
        /// </value>
        public List<string> OutputCommands { get; set; }

        public string OutputTransient { get; set; }

        /// <summary>
        /// Gets or Sets the background worker -- that does the
        /// optometric sweep.
        /// </summary>
        /// <value>
        /// The background worker.
        /// </value>
        public BackgroundWorker BackgroundWorker { get; set; }

        /// <summary>
        /// Gets or Sets the semaphore -- for controlling the 
        /// optometric sweep
        /// </summary>
        /// <value>
        /// The semaphore.
        /// </value>
        public Semaphore Semaphore { get; set; }

        /// <summary>
        /// TODO: Find a better way of doing this
        /// Gets or Sets all the user input controls
        /// </summary>
        /// <value>
        /// All controls.
        /// </value>
        public SortedDictionary<int, List<IBindingInputInterface>> AllControls { get; set; }

        /// <summary>
        /// Gets or sets the stator inner radius. 
        /// </summary>
        /// <value>
        /// The stator inner radius.
        /// </value>
        public double StatorInnerRadius
        {
            get { return _statorInnerRadius; }
            set
            {
                _statorInnerRadius = value;
                Stator.InnerRadius = value;

                // the stator inner radius equals the max radius
                // for the rotor.
                Rotor.StatorInnerRadius = value;
            }
        }

        /// <summary>
        /// Gets or sets the stator inner radius percent.
        /// </summary>
        /// <value>
        /// The stator inner radius percent.
        /// </value>
        public double StatorInnerRadiusPercent
        {
            get { return (_statorInnerRadius/Stator.OuterRadius)*100; }

            set
            {
                _statorInnerRadius = Stator.OuterRadius*value/100;
                Stator.InnerRadius = _statorInnerRadius;
                Rotor.StatorInnerRadius = _statorInnerRadius;
            }
        }

        /// <summary>
        /// Gets or sets the num processes to run in an
        /// optometric sweep
        /// </summary>
        /// <value>
        /// The num processes.
        /// </value>
        public int NumProcesses { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the list of angles changes in
        /// the optometric sweep. This will be the case if the angles are set to
        /// times per phase
        /// </summary>
        /// <value>
        ///   <c>true</c> if [angles change]; otherwise, <c>false</c>.
        /// </value>
        public bool AnglesChange { get; set; }

        /// <summary>
        /// Gets or sets the angle inc -- used for the optometric sweep
        /// </summary>
        /// <value>
        /// The angle inc.
        /// </value>
        public string AngleInc { get; set; }

        /// <summary>
        /// Gets or sets the angles.
        /// </summary>
        /// <value>
        /// The angles.
        /// </value>
        public List<double> Angles { get; set; }

        /// <summary>
        /// Gets or sets the run.
        /// </summary>
        /// <value>
        /// The run.
        /// </value>
        public long Run { get; set; }

        /// <summary>
        /// Gets or sets the sweep values.
        /// </summary>
        /// <value>
        /// The sweep values.
        /// </value>
        public Stack<double> SweepValues { get; set; }

        /// <summary>
        /// Gets or sets the sweep data grid view.
        /// </summary>
        /// <value>
        /// The sweep data grid view.
        /// </value>
        public DataGridView SweepDataGridView { get; set; }

        /// <summary>
        /// Gets or sets the controls.
        /// </summary>
        /// <value>
        /// The controls.
        /// </value>
        public List<IBindingInputInterface> Controls { get; set; }

        /// <summary>
        /// Gets or Sets the name of the script file.
        /// </summary>
        /// <value>
        /// The name of the script file.
        /// </value>
        public string ScriptFileName { get; set; }

        /// <summary>
        /// Gets or Sets the name of the results file.
        /// </summary>
        /// <value>
        /// The name of the results file.
        /// </value>
        public string ResultsFileName { get; set; }

        /// <summary>
        /// Gets or sets the name of the solution file.
        /// </summary>
        /// <value>
        /// The name of the solution file.
        /// </value>
        public string SolutionFileName { get; set; }

        /// <summary>
        /// Gets or sets the index of winding in edit.
        /// </summary>
        /// <value>
        /// The index of winding in edit.
        /// </value>
        public int IndexOfWindingInEdit { get; set; }

        /// <summary>
        /// Gets the stator.
        /// </summary>
        public Stator Stator { get; private set; }

        /// <summary>
        /// Gets the rotor.
        /// </summary>
        public Rotor Rotor { get; private set; }

        /// <summary>
        /// Gets the phases.
        /// </summary>
        public MySortedList<Phase> Phases { get; set; }

        /// <summary>
        /// Gets the windings.
        /// </summary>
        public List<Winding> Windings { get; private set; }

        /// <summary>
        /// Gets or sets the num turns.
        /// </summary>
        /// <value>
        /// The num turns.
        /// </value>
        public int NumTurns { get; set; }

        /// <summary>
        /// Gets or sets the percent slot fill.
        /// </summary>
        /// <value>
        /// The percent slot fill.
        /// </value>
        public double PercentSlotFill { get; set; }

        /// <summary>
        /// Gets or sets the width of the wire.
        /// </summary>
        /// <value>
        /// The width of the wire.
        /// </value>
        public double WireWidth { get; set; }

        /// <summary>
        /// Gets or sets the materials.
        /// </summary>
        /// <value>
        /// The materials.
        /// </value>
        public List<FemmMaterial> Materials { get; set; }

        /// <summary>
        /// Gets or sets the boundary mesh.
        /// </summary>
        /// <value>
        /// The boundary mesh.
        /// </value>
        public double BoundaryMesh { get; set; }

        /// <summary>
        /// Gets or sets the boundary material.
        /// </summary>
        /// <value>
        /// The boundary material.
        /// </value>
        public FemmMaterial BoundaryMaterial { get; set; }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <returns></returns>
        /// <remarks></remarks>
        public string Save()
        {
            var motor = new StringBuilder();

            motor.AppendLine(NumTurns.ToString(CultureInfo.InvariantCulture));
            motor.AppendLine(PercentSlotFill.ToString(CultureInfo.InvariantCulture));
            motor.AppendLine(WireWidth.ToString(CultureInfo.InvariantCulture));

            Angle rotorAngle = Rotor.Angle;
            Rotor.SetAngleNoMove(Angle.Zero);

            motor.Append(Stator.Save());
            motor.Append(Rotor.Save());

            if (Stator.Teeth != null)
            {
                foreach (var statorTooth in Stator.Teeth)
                    motor.Append(statorTooth.Save());
            }

            if (Rotor.Lobes != null)
            {
                foreach (var rotorLobe in Rotor.Lobes)
                    motor.Append(rotorLobe.Save());
            }

            motor.AppendLine(rotorAngle.ToString());
            Rotor.SetAngleNoMove(rotorAngle);

            foreach (Winding winding in Windings)
                motor.Append(winding.Save());

            LinkedListNode<Phase> phase = Phases.Head;

            motor.AppendLine(Phases.Count.ToString(CultureInfo.InvariantCulture));

            while (phase != null)
            {
                motor.Append(phase.Value.Save());
                phase = phase.Next;
            }

            int j = Materials.Count(t => t.FileName != string.Empty);

            motor.AppendLine(j.ToString(CultureInfo.InvariantCulture));

            foreach (FemmMaterial material in Materials)
            {
                if (material.FileName != string.Empty)
                    motor.AppendLine(Constants.ConvertFileNameToWorld(material.FileName));
            }

            return motor.ToString().Trim();
        }

        /// <summary>
        /// Sets the motor.
        /// </summary>
        public void SetMotor()
        {
            if (Rotor.OuterRadius >= Stator.InnerRadius)
                throw new ArgumentException(@"Rotor and stator overlap");

            Rotor.SetRotor();

            List<Winding> tempWindings = Stator.SetStator(NumTurns, PercentSlotFill, WireWidth);

            if (tempWindings != null)
            {
                if( Windings.Count != tempWindings.Count)
                {
                    IndexOfWindingInEdit = -1;
                    Windings = tempWindings;
                    Phases.Clear();

                    throw new TeethChanged();
                }

                for (int i = 0; i < Windings.Count; i++)
                {
                    if (i == IndexOfWindingInEdit || !Windings[i].IsUniform)
                    {
                        //Need to fix this -- should be copying just the number turns, isUniform, etc.
                        //tempWindings[i] = (Winding) Windings[i].Clone();
                        tempWindings[i] = Windings[i];

                        if (Windings[i] is RightWinding)
                            tempWindings[i].Tooth.WindingRight = Windings[i];

                        else
                            tempWindings[i].Tooth.WindingLeft = Windings[i];
                    }
                }
            }

            //Had an issue with the winding updating direction 
            //This forloop solved it.
            Windings = new List<Winding>();
            for (int i = 0; i < Stator.Teeth.Length; i++)
            {
                Windings.Add(Stator.Teeth[i].WindingLeft);
                Windings.Add(Stator.Teeth[i].WindingRight);
            }

            LinkedListNode<Phase> current = Phases.Head;

            while (current != null)
            {
                current.Value.ResetWindings();
                current = current.Next;
            }

        }

        private StringBuilder GetFemmData(bool on)
        {
            var points = new List<FemmPoint>();
            var arcs = new List<FemmArcLine>();
            var lines = new List<FemmArcLine>();
            var blocks = new List<FemmBlock>();
            var circuits = new List<FemmCircuit>();

            foreach (FemmPoint femmPoint in Rotor.FemmPoints)
            {
                int indexOf = points.IndexOf(femmPoint);
                if (indexOf == -1)
                {
                    femmPoint.Index = points.Count;
                    points.Add(femmPoint);
                }
                else
                    femmPoint.Index = indexOf;
            }

            foreach (FemmPoint femmPoint in Stator.FemmPoints)
            {
                int indexOf = points.IndexOf(femmPoint);
                if (indexOf == -1)
                {
                    femmPoint.Index = points.Count;
                    points.Add(femmPoint);
                }
                else
                    femmPoint.Index = indexOf;
            }

            foreach (FemmArcLine femmArcLine in Rotor.FemmArcLines)
            {
                if (femmArcLine.IsLine)
                {
                    if (!lines.Contains(femmArcLine))
                        lines.Add(femmArcLine);
                }

                else
                {
                    if (!arcs.Contains(femmArcLine))
                        arcs.Add(femmArcLine);
                }
            }

            arcs.Add(Rotor.InnerArcBottom);
            arcs.Add(Rotor.InnerArcTop);

            foreach (FemmArcLine femmArcLine in Stator.FemmArcLines)
            {
                if (femmArcLine.IsLine)
                {
                    if (!lines.Contains(femmArcLine))
                        lines.Add(femmArcLine);
                }

                else
                {
                    if (!arcs.Contains(femmArcLine))
                        arcs.Add(femmArcLine);
                }
            }

            arcs.Add(Stator.OuterArcBottom);
            arcs.Add(Stator.OuterArcTop);

            LinkedListNode<Phase> currentPhase = Phases.Head;

            Phase[] phases = new Phase[Phases.Count];
            
            while (currentPhase != null)
            {
                phases[currentPhase.Value.Index] = currentPhase.Value;
                currentPhase = currentPhase.Next;
            }

            for (int i = 0; i < phases.Length; i++)
            {
                if (OnePhase == string.Empty)
                    phases[i].GetFemmData(circuits, on, false);
                else if (phases[i].ToString() == OnePhase)
                    phases[i].GetFemmData(circuits, false, false);
                else
                    phases[i].GetFemmData(circuits, on, true);
            }

            blocks.Add(new FemmBlock(Stator.Teeth[0].CenterVector.Point, Stator.Material, Stator.Mesh, FemmGroup.Stator));
            blocks.Add(new FemmBlock(Rotor.Lobes[0].CenterVector.Point, Rotor.Material, Rotor.Mesh, FemmGroup.Rotor));

            blocks.AddRange(Windings.Select(winding => winding.FemmBlock));

            blocks.Add(new FemmBlock(new PointF(0, 0), BoundaryMaterial, BoundaryMesh, FemmGroup.Boundary));
            blocks.Add(new FemmBlock(Rotor.BetweenLobes.Point, BoundaryMaterial, BoundaryMesh, FemmGroup.Boundary));

            var data = new StringBuilder();

            data.AppendLine("[Format]      =  4.0");
            data.AppendLine("[Frequency]   =  0");
            data.AppendLine("[Precision]   =  1e-008");
            data.AppendLine("[MinAngle]    =  30");
            data.AppendLine("[Depth]       = " + Stator.StackLength);
            data.AppendLine("[LengthUnits] =  centimeters");
            data.AppendLine("[ProblemType] =  planar");
            data.AppendLine("[Coordinates] =  cartesian");
            data.AppendLine("[ACSolver]    =  0");
            data.AppendLine("[Comment]     =  \"Auto Generated by QuickMotor\"");
            data.AppendLine("[PointProps]  = 0");
            data.AppendLine("[BdryProps]   = 1");
            data.AppendLine("[BdryProps]   = 1");
            data.AppendLine("  <BeginBdry>");
            data.AppendLine("    <BdryName> = \"A=0\"");
            data.AppendLine("    <BdryType> = 0");
            data.AppendLine("    <A_0> = 0");
            data.AppendLine("    <A_1> = 0");
            data.AppendLine("    <A_2> = 0");
            data.AppendLine("    <Phi> = 0");
            data.AppendLine("    <c0> = 0");
            data.AppendLine("    <c0i> = 0");
            data.AppendLine("    <c1> = 0");
            data.AppendLine("    <c1i> = 0");
            data.AppendLine("    <Mu_ssd> = 0");
            data.AppendLine("    <Sigma_ssd> = 0");
            data.AppendLine("  <EndBdry>");

            data.AppendLine("[BlockProps]  = " + Materials.Count);

            foreach (FemmMaterial material in Materials)
                data.AppendLine(material.ToString());

            data.AppendLine("[CircuitProps] = " + circuits.Count);

            foreach (FemmCircuit circuit in circuits)
                data.AppendLine(circuit.ToString());

            data.AppendLine("[NumPoints] = " + points.Count);

            foreach (FemmPoint point in points)
                data.AppendLine(point.ToString());

            data.AppendLine("[NumSegments] = " + lines.Count);

            foreach (FemmArcLine line in lines)
                data.AppendLine(line.ToString());

            data.AppendLine("[NumArcSegments] = " + arcs.Count);

            foreach (FemmArcLine arc in arcs)
                data.AppendLine(arc.ToString());

            data.AppendLine("[NumHoles] = 0");
            data.AppendLine("[NumBlockLabels] = " + blocks.Count);

            foreach (FemmBlock block in blocks)
                data.AppendLine(block.ToString());

            return data;
        }

        public void WriteFemmFileBitMap(Int64 run)
        {
            StringBuilder data = GetFemmData(false);

            string tempSolution = SolutionFileName;

            using (var writer = new StreamWriter(tempSolution))
                writer.WriteLine(data.ToString());

            tempSolution = tempSolution.Replace("\\", "\\\\");

            var script = new StringBuilder();
            script.AppendLine("open(\"" + tempSolution + "\")");
            script.AppendLine("mi_createmesh()");
            script.AppendLine("mi_analyze(1)");
            script.AppendLine("mi_loadsolution()");
            string temp = OutputTransient.Replace("run", run.ToString());
            temp = temp.Replace("fileLocation", tempSolution);
            script.AppendLine(temp);
            
            script.AppendLine("quit()");

            string tempScript = ScriptFileName + ".lua";

            using (var writer = new StreamWriter(tempScript))
                writer.WriteLine(script.ToString());

            var startInfo = new ProcessStartInfo
                {                    
                    FileName = "\"" + FemmExe + "\"",
                    Arguments = "-lua-script=\"" + tempScript + "\"",                   
                };
            
            startInfo.WindowStyle = ProcessWindowStyle.Minimized;
            Process.Start(startInfo);
        }


        /// <summary>
        /// Writes the femm file.
        /// </summary>
        public void WriteFemmFile(Int64 run, Stack<double> values)
        {
            StringBuilder data = GetFemmData(true);

            string tempSolution = SolutionFileName + run + ".fem";

            using (var writer = new StreamWriter(tempSolution))
                writer.WriteLine(data.ToString());

            var reverse = new Stack<double>();
            var temp = new Stack<double>();

            while (values.Count > 0)
            {
                reverse.Push(values.Peek());
                temp.Push(values.Peek());
                values.Pop();
            }

            while (temp.Count > 0)
            {
                values.Push(temp.Peek());
                temp.Pop();
            }

            tempSolution = tempSolution.Replace("\\", "\\\\");
            string tempResults = ResultsFileName.Replace("\\", "\\\\") + run + ".txt";

            var script = new StringBuilder();
            script.AppendLine("open(\"" + tempSolution + "\")");
            script.AppendLine("mi_createmesh()");
            script.AppendLine("mi_analyze(1)");
            script.AppendLine("mi_loadsolution()");
            script.AppendLine("default_file=openfile(\"" + tempResults + "\", \"w\")");

            while (reverse.Count > 0)
            {
                script.AppendLine("write(default_file, " + "\"" + reverse.Peek() + "\")");
                script.AppendLine("write(default_file, \", \")");
                reverse.Pop();
            }

            List<string> tempCommands = OutputCommands.ToList();

            for(int i = 0; i < tempCommands.Count(); i++)
                tempCommands[i] = tempCommands[i].Replace("run", run.ToString());

            /*
            foreach (DataGridViewRow row in PointBlock.Rows)
            {
                if (row.Cells[0] == null)
                    continue;

                if (row.Cells[0].Value == null)
                    continue;

                string name = row.Cells[0].Value.ToString();
                string type = row.Cells[1].Value.ToString();

                var mode = (FemmGroup) row.Cells[3].Value;
                var index = (int) row.Cells[4].Value;

                if (type == "PointVector")
                {
                    if (mode == FemmGroup.Stator)
                        index += rotorEndIndex;

                    for (int i = 0; i < tempCommands.Count; i++)
                    {
                        if (name != string.Empty)
                        {
                            if (tempCommands[i].Contains(name))
                                tempCommands[i] = tempCommands[i].Replace(name,
                                                                          points[index].PointVector.X + ", " +
                                                                          points[index].PointVector.Y);
                        }
                    }
                }

                if (type == "Block")
                {
                    for (int i = 0; i < tempCommands.Count; i++)
                    {
                        if (name != string.Empty)
                        {
                            if (tempCommands[i].Contains(name))
                                tempCommands[i] = tempCommands[i].Replace(name,
                                                                          blocks[index].Point.X + ", " +
                                                                          blocks[index].Point.Y);
                        }
                    }
                }
            }
             */

            foreach (string line in tempCommands)
                script.AppendLine(line);

            script.AppendLine("closefile(default_file)");
            script.AppendLine("quit()");

            string tempScript = ScriptFileName + run + ".lua";

            using (var writer = new StreamWriter(tempScript))
                writer.WriteLine(script.ToString());


            var startInfo = new ProcessStartInfo
                {
                    FileName = "\"" + FemmExe + "\"",
                    Arguments = "-lua-script=\"" + tempScript + "\"",
                };
            
            startInfo.WindowStyle = ProcessWindowStyle.Minimized;
            Process.Start(startInfo);
        }

        /// <summary>
        /// Writes the femm file.
        /// </summary>
        public void WriteFemmFile()
        {
            StringBuilder data = GetFemmData(true);

            using (var writer = new StreamWriter(SolutionFileName))
                writer.WriteLine(data.ToString());


            var script = new StringBuilder();
            script.AppendLine("open(\"" + SolutionFileName.Replace("\\", "\\\\") + "\")");
            script.AppendLine("mi_createmesh()");
            script.AppendLine("mi_analyze()");
            script.AppendLine("mi_loadsolution()");

            using (var writer = new StreamWriter(ScriptFileName))
                writer.WriteLine(script.ToString());


            var startInfo = new ProcessStartInfo
                {
                    FileName = "\"" + FemmExe + "\"",
                    Arguments = "-lua-script=\"" + ScriptFileName + "\""
                };


            startInfo.WindowStyle = ProcessWindowStyle.Minimized;
            Process.Start(startInfo);
        }

        /// <summary>
        /// Automatically creates the phases.
        /// </summary>
        public List<Phase> AutoPhase()
        {
            int gcd = StaticFunctions.EuclidAlgorithm(Stator.NumTeeth, Rotor.NumLobes);
            int numPhases = Stator.NumTeeth/gcd;

            Phases.Clear();

            int firstIndex = 0;

            while (Stator.Teeth[firstIndex].InRight.PointVector.Direction <
                   Angle.Diff(Rotor.Lobes[0].OuterRight.PointVector.Direction, Rotor.Angle))
                firstIndex++;

            for (int i = 0; i < numPhases; i++)
                Phases.Add(new Phase(numPhases, i + firstIndex, Rotor, Stator));

            int index = 0;

            LinkedListNode<Phase> current = Phases.Head;

            var dir = WindingDirection.In;

            while (current != null)
            {
                current.Value.Index = index;
                index++;

                current.Value.StartDirection = dir;
                dir = (WindingDirection) (((int) dir + 1)%2);

                current = current.Next;
            }

            return Phases.ToList();
        }

        public StatorTooth GetTooth(int index)
        {
            return Stator.Teeth.FirstOrDefault(tooth => tooth.Index == index);
        }

        /// <summary>
        /// Changes the start angle.
        /// </summary>
        /// <param name="phase">The phase.</param>
        public void ChangeStartAngle(Phase phase)
        {
            RemovePhase(phase);
            Phases.Add(phase);
        }

        /// <summary>
        /// Adds the phase.
        /// </summary>
        /// <returns></returns>
        public Phase AddPhase(int index)
        {
            var newPhase = new Phase(Stator, Rotor, index);
            Phases.Add(newPhase);

            return newPhase;
        }

        /// <summary>
        /// Removes the phase.
        /// </summary>
        /// <param name="phase">The phase.</param>
        public void RemovePhase(Phase phase)
        {
            LinkedListNode<Phase> node = Phases.Find(phase);

            if (node != null)
                Phases.Remove(node);
        }

        /// <summary>
        /// Clears the phases.
        /// </summary>
        public void ClearPhases()
        {
            while (Phases.Head != null)
                Phases.Remove(Phases.Head);

            IndexOfWindingInEdit = -1;

            foreach (Winding winding in Windings)
            {
                winding.Phase = null;
            }
        }

        /// <summary>
        /// Recursive Function to run sweep optimization
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="incIndex">Index increment </param>
        public void RunSweep(int index, int incIndex)
        {
            if (index == SweepDataGridView.RowCount - 1)
            {
                if (AnglesChange)
                {
                    Angles = new List<double>();

                    StaticFunctions.SetAngleList2(AngleInc, Angles, Phases.Head.Value.StartAngle,
                                                  Phases.Head.Value.ArcOn + Phases.Head.Value.StartAngle);
                }

                foreach (double angle in Angles)
                {
                    Semaphore.WaitOne();
                    Rotor.SetAngleNoMove(new Angle { AngleInDegrees = (float)angle });
                    Semaphore.Release();

                    StaticFunctions.WaitForProcess("femm", NumProcesses, 50);

                    SweepValues.Push(angle);
                    WriteFemmFile(Run, SweepValues);

                    BackgroundWorker.ReportProgress((int) Run);

                    Run++;
                    SweepValues.Pop();
                }

                return;
            }

            double start =
                double.Parse(SweepDataGridView[1, index].Value.ToString());
            double end =
                double.Parse(SweepDataGridView[2, index].Value.ToString());
            double inc =
                double.Parse(SweepDataGridView[3, index].Value.ToString());

            double current = start;

            if (SweepDataGridView[4, index].Value != null && (bool) (SweepDataGridView[4, index].Value))
            {
                for (int i = 0; i < incIndex; i++)
                    current += inc;

                if ((inc > 0 && current > end) || (inc < 0 && current < end))
                    current = end;

                try
                {
                    Semaphore.WaitOne();

                    Angle temp = Rotor.Angle;

                    if (Controls[index] is IntInputControl)
                        Controls[index].SetValue((int) current);
                    else
                        Controls[index].SetValue(current);

                    SetMotor();
                    Rotor.SetAngleNoMove(temp);

                    Semaphore.Release();

                    if (SweepDataGridView[5, index].Value != null && (bool) (SweepDataGridView[5, index].Value))
                        AutoPhase();

                    SweepValues.Push(current);

                    RunSweep(index + 1, incIndex);

                    SweepValues.Pop();
                }
                catch (ArgumentException ae)
                {
                    MessageBox.Show(ae.Message);
                    Semaphore.Release();
                }
                catch (TeethChanged)
                {
                    Semaphore.Release();
                    if (SweepDataGridView[5, index].Value != null && (bool) (SweepDataGridView[5, index].Value))
                        AutoPhase();

                    SweepValues.Push(current);

                    RunSweep(index + 1, incIndex);
                    SweepValues.Pop();
                }


                return;
            }

            int incCount = 0;

            while ((inc > 0 && current < end) || (inc < 0 && current > end))
            {
                try
                {
                    Semaphore.WaitOne();

                    Angle temp = Rotor.Angle;

                    if (Controls[index] is IntInputControl)
                        Controls[index].SetValue((int) current);
                    else
                        Controls[index].SetValue(current);

                    SetMotor();
                    Rotor.SetAngleNoMove(temp);

                    Semaphore.Release();

                    if (SweepDataGridView[5, index].Value != null && (bool) (SweepDataGridView[5, index].Value))
                        AutoPhase();

                    SweepValues.Push(current);

                    RunSweep(index + 1, incCount);

                    SweepValues.Pop();
                }

                catch (ArgumentException ae)
                {
                    MessageBox.Show(ae.Message);
                    Semaphore.Release();
                }
                catch (TeethChanged)
                {
                    Semaphore.Release();

                    if (SweepDataGridView[5, index].Value != null && (bool) (SweepDataGridView[5, index].Value))
                        AutoPhase();

                    SweepValues.Push(current);

                    RunSweep(index + 1, incCount);
                    SweepValues.Pop();
                }

                current += inc;
                incCount++;
            }
        }

        public void InputChangedSweep(object sender, Events.InputChangedEventArgs e)
        {
            foreach (int key in AllControls.Keys)
            {
                if (key > e.Priority)
                {
                    foreach (IBindingInputInterface control in AllControls[key])
                    {
                        var updateMethod = control.GetType().GetMethod("UpdateSourceFromValue");
                        updateMethod.Invoke(control, null);
                    }
                }
            }
        }
    }
}