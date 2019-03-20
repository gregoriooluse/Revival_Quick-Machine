using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using LuaInterface;
using MathNet.Numerics.LinearAlgebra.Double;

namespace QuickMotorV2
{    
    public class TransSol
    {
        public enum Fixed
        {
            Speed,
            Toruqe
        };

        private Int64 _runValue;
        private MLApp.MLApp _matlab;
        private List<String> _header;
        private StringBuilder _outputLine;
        private int _outputIndex;
        private double _linearFrictionCoe;
        private double _massMomInerRotor;
        private double _massMomInerLoad;
        private double _resistance;
        private double _speed;
        private double _order;
        private double _timeStep;
        private bool _doReset;
        private readonly Lua _driverControl;
        private readonly int _numPhases;
        private readonly Phase _mainPhase;
        private readonly double _startAngle;
        private readonly double _endAngle;
        private double _j;
        private readonly double _rotorSym;
        private readonly Motor _motor;
        private readonly NeuralNetwork _flux;
        private readonly NeuralNetwork _torque;
        private bool _continueRun;
        private double _loadTorque;
        private double _rate;
        private bool _wait;
        private double _displayRate;
        private bool _updatePic;
        private DateTime _preTime;
        private StreamWriter _fout;
        private StreamWriter _debugFout;
        private double _volts;
        private bool _full;
        private readonly LuaTable _torqueTable;
        private readonly LuaTable _dPhiDiTable;
        private readonly LuaTable _dPhiDThetaTable;
        private readonly LuaTable _xTable;
        private readonly LuaTable _voltTable;
        private Fixed _fixed;
        private bool _recording;
        private bool _recordingPic;
        private StringBuilder _debug;

        public double ElectricTorque
        {
            get
            {
                lock (LockObject)
                {
                    double eT = 0;

                    for (int i = 0; i < _numPhases; i++)
                        eT += Torque[i];

                    return eT;
                }
            }
        }
        
        public Fixed Fix
        {
            get
            {
                lock (LockObject)
                    return _fixed;                
            }

            set
            {
                lock (LockObject)
                    _fixed = value;
            }
        }
        
        public bool UpdatePic
        {
            get
            {
                lock (LockObject)
                    return _updatePic;
            }
            
            set
            {
                lock (LockObject)
                    _updatePic = value;
            }
        }
                
        public double DisplayRate
        {
            get
            {
                lock (LockObject)
                    return _displayRate;
            }
            set
            {
                lock (LockObject)
                    _displayRate = value;
            }
        }

        public string Debug
        {
            get
            {
                lock (LockObject)
                {
                    if (_debug == null)
                        return string.Empty;
                    return _debug.ToString();
                }
            }

            set
            {
                lock (LockObject)
                {
                    if (_debug == null)
                        _debug = new StringBuilder();

                    _debug.Append(value);
                }
            }
        }
        
        public bool Wait
        {
            get
            {
                lock (LockObject)
                    return _wait;
            }
            set
            {
                lock (LockObject)
                    _wait = value;
            }
        }
                        
        public double Rate
        {
            get
            {
                lock (LockObject)
                    return _rate;
            }
            set
            {
                lock (LockObject)
                    _rate = value;
            }
        }
          
        public bool ContinueRun
        {
            get
            {
                lock (LockObject)
                    return _continueRun;
            }
            set
            {
                lock (LockObject)
                    _continueRun = value;
            }
        }
                
        public double LinearFrictionCoe
        {
            get
            {
                lock (LockObject)
                    return _linearFrictionCoe;
            }
            set
            {
                lock (LockObject)
                    _linearFrictionCoe = value;
            }
        }

        public double MassMomInerRotor
        {
            get
            {
                lock (LockObject)
                    return _massMomInerRotor;
            }
            set
            {
                lock (LockObject)
                {
                    _j = _j > _massMomInerRotor ? _j - _massMomInerRotor : 0;
                    _massMomInerRotor = value;
                    _j += value;
                }
            }
        }

        public double MassMomInerLoad
        {
            get
            {
                lock (LockObject)
                    return _massMomInerLoad;
            }

            set
            {
                lock (LockObject)
                {
                    _j = _j > _massMomInerLoad ? _j - _massMomInerLoad : 0;
                    _massMomInerLoad = value;
                    _j += value;
                }
            }
        }

        public double TimeStep
        {
            get
            {
                lock (LockObject)
                    return _timeStep;
            }
            set
            {
                lock (LockObject)
                {
                    _timeStep = value;
                    _driverControl["timeStep"] = value;
                }
            }
        }

        public double Resistance
        {
            get
            {
                lock (LockObject)
                    return _resistance;
            }
            set
            {
                lock (LockObject)
                    _resistance = value;
            }
        }

        public double LoadTorque
        {
            get
            {
                lock (LockObject)
                    return X[2];
            }
            set
            {
                lock (LockObject)
                {
                    X[2] = value;
                    _xTable[2] = value;
                    _loadTorque = value;
                    _driverControl["loadTorque"] = value;
                }
            }
        }
        
        public double Order
        {
            get
            {
                lock (LockObject)
                    return _order;
            }
            set
            {
                lock (LockObject)
                    _order = value;
            }
        }

        public double Speed
        {
            get
            {
                lock (LockObject)
                    return _speed;
            }
            set
            {
                lock (LockObject)
                {
                    _driverControl["speed"] = value;
                    _speed = value*(2*Math.PI)/60;
                    X[1] = value*(2*Math.PI)/60;
                    _xTable[1] = X[1];
                }
            }
        }

        public double Volts
        {
            get
            {
                lock (LockObject)
                    return _volts;
            }
            set
            {
                lock (LockObject)
                {
                    _volts = value;
                    _driverControl["v"] = value;
                }
            }
        }

        public bool DoReset
        {
            get
            {
                lock (LockObject)
                    return _doReset;
            }

            set
            {
                lock (LockObject)
                    _doReset = value;
            }
        }

        public bool Recording
        {
            set
            {
                lock (LockObject)
                {
                    if (value)
                    {
                        _fout = new StreamWriter(OutputFile);
                        _header = new List<string>();
                        _recording = true;
                        _outputLine = new StringBuilder();
                        _outputIndex = 0;
                    }
                    else
                    {
                        _fout.Close();
                        _continueRun = false;
                        _recording = false;
                    }
                }
            }
        }

        public bool RecordingPic
        {
            set
            {
                lock (LockObject)
                {
                    _recordingPic = value;
                    _runValue = 0;
                }
            }
        }
        
        public Object LockObject { get; set; }
        public String MotorControlScrip { get; set; }
        public String DriverControlScrip { get; set; }
        public String OutputScript { get; set; }
        public BackgroundWorker BackgroundWorker { get; set; }  
        public string OutputFile { get; set; }
                
        /// <summary>
        /// Get/set the torque array -- stores the current electric torque of 
        /// each phase
        /// *****WARNING******
        /// Make sure you own the lock before calling
        /// </summary>
        public double[] Torque { get; set; }

        /// <summary>
        /// Get/set the torqueDPhiDi array -- stores the current DPhiDi of 
        /// each phase
        /// *****WARNING******
        /// Make sure you own the lock before calling
        /// </summary>
        public double[] DPhiDi { get; set; }
        
        /// <summary>
        /// Get/set the DPhiDTheta array -- stores the DPhiDTheta of 
        /// each phase
        /// *****WARNING******
        /// Make sure you own the lock before calling
        /// </summary>
        public double[] DPhiDTheta { get; set; }
        
        /// <summary>
        /// Get/set the state vector
        /// *****WARNING******
        /// Make sure you own the lock before calling
        /// </summary>
        public Vector X { get; set; }
        
        /// <summary>
        /// Get/set the current time
        /// *****WARNING******
        /// Make sure you own the lock before calling
        /// </summary>
        public double Time { get; set; }

        /// <summary>
        /// Get/set the voltage table
        /// *****WARNING******
        /// Make sure you own the lock before calling
        /// </summary>
        public LuaTable VoltsTable
        {
            get { return _voltTable; }
        }

        public TransSol(NeuralNetwork flux, NeuralNetwork torque, Motor motor, Object lockObject)
        {
            LockObject = lockObject;
            _flux = flux;
            _torque = torque;
            _motor = motor;

            _fixed = Fixed.Toruqe;
            _preTime = DateTime.Now;
            _wait = false;
            _recording = false;
            _recordingPic = false;
            _runValue = 0;
            _rate = 50;
            _header = new List<string>();
            _outputIndex = 0;
            _outputLine = new StringBuilder();

            _startAngle = torque.StartAngle;
            _endAngle = torque.EndAngle;

            if (_startAngle > _endAngle)
                _endAngle += 360;

            _mainPhase = null;
            var node = _motor.Phases.Head;
            while (node != null)
            {
                if (node.Value.ToString() == _torque.Phase.ToString(CultureInfo.InvariantCulture))
                {
                    _mainPhase = node.Value;
                    break;
                }

                node = node.Next;
            }

            if (_mainPhase == null)
                throw (new ArgumentException("Selected Phase was not found"));

            _numPhases = _motor.Phases.Count;
            _rotorSym = 360.0/_motor.Rotor.NumLobes;
            
            _driverControl = new Lua();
            _driverControl.RegisterFunction("isOn", this, typeof (TransSol).GetMethod("IsInPhase"));
            _driverControl.RegisterFunction("update", this, typeof (TransSol).GetMethod("UpdateFull"));
            _driverControl.RegisterFunction("reset", this, typeof (TransSol).GetMethod("ResetX"));
            _driverControl.RegisterFunction("output", this, typeof (TransSol).GetMethod("Print"));
            _driverControl.RegisterFunction("write", this, typeof (TransSol).GetMethod("Write"));
            _driverControl.RegisterFunction("putMat", this, typeof (TransSol).GetMethod("PutMat"));
            _driverControl.RegisterFunction("getMat", this, typeof (TransSol).GetMethod("GetMat"));
            _driverControl.RegisterFunction("excMat", this, typeof (TransSol).GetMethod("ExcMat"));
            _driverControl.RegisterFunction("printDebug", this, typeof (TransSol).GetMethod("PrintDebug"));
            _driverControl["numPhases"] = _numPhases;
            _driverControl.NewTable("x");
            _xTable = _driverControl.GetTable("x");
            _driverControl.NewTable("volts");
            _voltTable = _driverControl.GetTable("volts");
            _driverControl.NewTable("dPhiDi");
            _dPhiDiTable = _driverControl.GetTable("dPhiDi");
            _driverControl.NewTable("dPhiDTheta");
            _dPhiDThetaTable = _driverControl.GetTable("dPhiDTheta");
            _driverControl.NewTable("torque");
            _torqueTable = _driverControl.GetTable("torque");

            X = new DenseVector(_numPhases + 3);
            for (int i = 0; i < _numPhases + 3; i++)
                X[i] = 0;

            DPhiDTheta = new double[_numPhases];
            DPhiDi = new double[_numPhases];
            Torque = new double[_numPhases];
        }
        
        public void PutMat(LuaTable table, string name, int x, int y)
        {
            if (_matlab == null)
                _matlab = new MLApp.MLApp();

            double[,] mat = new double[x, y];
            double[,] imag = new double[x, y];

            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    if (x == 1)
                        mat[i, j] = (double)table[j];
                    else if (y == 1)
                        mat[i, j] = (double)table[i];
                    else
                        mat[i, j] = (double)((LuaTable)table[i])[j];
                    
                    imag[i, j] = 0;
                }
            }

            _matlab.PutFullMatrix(name, "base", mat, imag);
        }

        public void GetMat(string name, ref LuaTable t)
        {
            _matlab.Execute("temp167 = size(" + name + ")");
            Array dim = new double[2];
            Array imag2 = new double[2];            

            _matlab.GetFullMatrix("temp167", "base", ref dim, ref imag2);

            int x = (int)((double[])dim)[0];
            int y = (int)((double[])dim)[1];

            Array mat = new double[x, y];
            Array imag = new double[x, y];

            _matlab.GetFullMatrix(name, "base", ref mat, ref imag);

            if (_matlab == null)
                throw new ArgumentException("Invalid call to MATLAB");

            try
            {
                for (int i = 0; i < x; i++)
                {
                    for (int j = 0; j < y; j++)
                    {
                        if (x == 1)
                            t[j] = ((double[,])mat)[i, j];
                        else if (y == 1)
                            t[i] = ((double[,])mat)[i, j];
                        else
                            ((LuaTable)t[i])[j] = ((double[,])mat)[i, j];
                    }
                }
            }
            catch (NullReferenceException ex)
            {
                throw new LuaException("getMat called with a matrix without proper dimensions");
            }
        }

        public void ExcMat(string exc)
        {
            if (_matlab == null)
                throw new ArgumentException("Invalid call to MATLAB");

            _matlab.Execute(exc);
            
        }

        public void PrintDebug(string debug)
        {
            Debug = debug;

            if (_debugFout == null)
                _debugFout = new StreamWriter(Constants.DEBUG_TXT);

            _debugFout.Write(debug);
        }

        public void PrintDebugLine(string debug)
        {
            PrintDebug(debug + "\n");
        }

        /// <summary>
        /// DO NOT CALL WITHOUT LOCK
        /// </summary>
        /// <param name="i"></param>
        /// <returns></returns>
        public bool IsInPhase(int i)
        {
            var a = new Angle {AngleInRadians = (float) X[0]};
            
            _motor.Rotor.SetAngleNoMove(a);            

            LinkedListNode<Phase> current = _motor.Phases.Head;

            while (current != null && i >= 0)
            {
                if (i == 0)
                    return current.Value.IsOn;

                i--;
                current = current.Next;
            }

            return false;
        }

        public void CloseFile()
        {
            if (_fout == null)
                return;

            _fout.Close();

            if (_debugFout == null)
                return;
            _debugFout.Close();

            lock (LockObject)
                _debug = new StringBuilder();
        }
        
        /// <summary>
        /// DO NOT CALL WITHOUT LOCK
        /// </summary>
        private void Update()
        {
            if (_full)
            {
                X[2] = (double) _xTable[2];
                _volts = (double) _driverControl["v"];
            }

            var phase = _motor.Phases.Head;
            if (phase == null)
                throw new ArgumentException("Motor has no phases");

            System.Console.WriteLine(X[0] * 180 / Math.PI);
            for (int i = 0; i < _motor.Phases.Count; i++)
            {
                double angle = X[0]*180/Math.PI;

                if (phase == null)
                    throw new ArgumentException("Null phase found during transient solution");

                double diff =
                    (Angle.Diff(phase.Value.StartAngle, _mainPhase.StartAngle)).AngleInDegrees;
                diff *= (phase.Value.StartAngle < _mainPhase.StartAngle) ? -1 : 1;

                angle += diff;

                while (angle <= _startAngle)
                    angle += _rotorSym;

                while (angle >= _startAngle)
                    angle -= _rotorSym;

                angle += _rotorSym;

                bool neg = false;
                if (angle > _endAngle)
                {
                    angle = _endAngle - (angle - _endAngle);
                    neg = true;
                }

                System.Console.WriteLine(phase.Value.ToString() + ", " + angle + ", " + neg);

                double[] inputs = {X[i + 3], angle};

                Torque[i] = _torque.Run(inputs)*(neg ? -1 : 1);
                DPhiDi[i] = _flux.DRun(inputs, 0);
                DPhiDTheta[i] = _flux.DRun(inputs, 1);

                phase = phase.Next;
            }

            var matA = new DenseMatrix(3 + _numPhases, 3 + _numPhases);
            var matGamma = new DenseMatrix(3 + _numPhases, 3 + _numPhases);
            var matPhi = new DenseMatrix(3 + _numPhases, 3 + _numPhases);
            var matPsi = new DenseMatrix(3 + _numPhases, 3 + _numPhases);
            var matB = new DiagonalMatrix(3 + _numPhases);
            var vectorU = new DenseVector(3 + _numPhases);

            var id = DiagonalMatrix.Identity(3 + _numPhases);

            _driverControl["v"] = _volts;
            try
            {
                _driverControl.DoString(MotorControlScrip);
            }
            catch (LuaException ex)
            {
                throw new LuaScriptExpection("Error in Motor Control Script: " + ex.Message);
            }

            matA[0, 1] = 1;
            matA[1, 1] = _fixed == Fixed.Toruqe ? -_linearFrictionCoe/_j : 0;
            matA[1, 2] = _fixed == Fixed.Toruqe ? -1/_j : 0;

            for (int i = 0; i < _numPhases; i++)
            {
                vectorU[i + 3] = (double) _voltTable[i];

                if (Math.Abs(X[i + 3]) < Constants.EPSILON_DOUBLE)
                    matA[1, i + 3] = 0;
                else
                    matA[1, i + 3] = _fixed == Fixed.Toruqe ? Torque[i]/(_j*X[i + 3]) : 0;

                if (Math.Abs(DPhiDi[i]) > Constants.EPSILON_DOUBLE)
                {
                    matA[i + 3, 1] = -DPhiDTheta[i]/DPhiDi[i];
                    matA[i + 3, i + 3] = -_resistance/DPhiDi[i];
                    matB[i + 3, i + 3] = 1/DPhiDi[i];
                }

                else
                {
                    matA[i + 3, 1] = 0;
                    matA[i + 3, i + 3] = 0;
                    matB[i + 3, i + 3] = 0;
                }
            }

            matPsi.Add(id, matPsi);

            for (var j = _order; j >= 2; j--)
                id.Add(matPsi.Multiply(matA.Multiply(_timeStep/j)), matPsi);

            matPsi.Multiply(matB.Multiply(_timeStep), matGamma);
            id.Add(matA.Multiply(_timeStep).Multiply(matPsi), matPhi);

            matPhi.Multiply(X, X);
            X.Add(matGamma.Multiply(vectorU), X);

            X[0] = X[0]%(Math.PI*2);

            if (_fixed == Fixed.Speed)
            {
                X[2] = X[1]*_linearFrictionCoe;

                for (int i = 0; i < _numPhases; i++)
                    X[2] += Torque[i];
            }

            Time += _timeStep;

            UpdateControlers();
            try
            {
                if (_recording)
                    _driverControl.DoString(OutputScript);
            }
            catch (LuaException ex)
            {
                throw new LuaScriptExpection("Error in Output Script: " + ex.Message);
            }
        }

        /// <summary>
        /// DO NOT CALL WITHOUT LOCK
        /// </summary>
        private void UpdateControlers()
        {
            _xTable[0] = X[0];
            _xTable[1] = X[1];
            _xTable[2] = X[2];

            for (int i = 0; i < _numPhases; i++)
            {
                _xTable[i + 3] = X[i + 3];
                _torqueTable[i] = Torque[i];
                _dPhiDiTable[i] = DPhiDi[i];
                _dPhiDThetaTable[i] = DPhiDTheta[i];
            }

            _driverControl["time"] = Time;
        }

        public void Write(String output, String header)
        {
            lock (LockObject)
            {
                if(!_header.Contains(header))
                {
                    if (_header.Count == 0)
                    {
                        _fout.Write(header);
                        _outputLine.Append(output);
                    }
                    else
                    {
                        _fout.Write(", " + header);
                        _outputLine.Append(", " + output);
                    }

                    _header.Add(header);
                    _outputIndex++;
                }

                else
                {
                    if (_outputIndex == _header.Count)
                    {
                        _fout.WriteLine();
                        _fout.Write(_outputLine.ToString());
                        _outputLine.Clear();
                        _outputIndex = 0;
                    }

                    if (_outputIndex == 0)
                        _outputLine.Append(output);
                    else
                        _outputLine.Append(", " + output);

                    _outputIndex++;
                }
            }
        }

        public void ResetX()
        {
            lock (LockObject)
            {
                double timeTemp = Time;
                Reset();
                Time = timeTemp;
            }
        }

        public void Print()
        {
            try
            {
                _driverControl.DoString(OutputScript);
            }
            catch (LuaException ex)
            {
                throw new LuaScriptExpection("Error in Output Script: " + ex.Message);
            }
        }

        /// <summary>
        /// DO NOT CALL WITHOUT LOCK
        /// </summary>
        private void Reset()
        {
            Time = 0;
            X[0] = 0;
            X[1] = _speed;
            X[2] = _loadTorque;

            for (int i = 0; i < _numPhases; i++)
                X[i + 3] = IsInPhase(i) ? _volts : 0;

            UpdateControlers();
        }

        public void UpdateFull()
        {
            bool wait;
            double rate;
            double displayRate;
            bool recordPic;
            lock (LockObject)
            {
                if (_doReset)
                    Reset();

                _doReset = false;

                Update();

                if (!_continueRun)
                    throw new AbortException();

                rate = _rate;
                wait = _wait;
                displayRate = _displayRate;
                recordPic = _recordingPic;
            }

            while (wait && !_full)
            {
                System.Threading.Thread.Sleep(100);
                lock (LockObject)
                    wait = _wait;
            }

            var now = DateTime.Now;
            var span = now - _preTime;

            if (span.TotalSeconds > displayRate)
            {
                BackgroundWorker.ReportProgress(0);

                if (recordPic)
                {
                    lock (LockObject)
                    {
                        LinkedListNode<Phase> current = _motor.Phases.Head;

                        int i = 3;
                        while (current != null)
                        {
                            current.Value.PeakCurrent = X[i];

                            i++;
                            current = current.Next;
                        }

                        _motor.WriteFemmFileBitMap(_runValue);
                        _runValue++;
                    }

                    StaticFunctions.WaitForProcess("femm", 1, 50);
                }
                
                _preTime = DateTime.Now;
            }

            if(!_full)
                System.Threading.Thread.SpinWait((int) rate*10000);
        }

        public void Run()
        {
            _full = false;
            lock (LockObject)
            {
                Reset();
                _wait = false;
            }

            while (_continueRun)
                UpdateFull();
        }

        public void RunScript()
        {
            _fout = new StreamWriter(OutputFile);
            _header = new List<string>();
            _outputLine = new StringBuilder();
            _outputIndex = 0;
            double voltsTemp;

                _full = true;

                lock (LockObject)
                {
                    voltsTemp = _volts;
                    _rate = 0;
                    Reset();
                    _wait = false;
                    _continueRun = true;                    
                }

            try
            {
                _driverControl.DoString(DriverControlScrip);
            }
            catch (LuaException ex)
            {
                throw new LuaScriptExpection("Error in Driver Control Script: " + ex.Message);
            }

            lock (LockObject)
            {
                Volts = voltsTemp;
                Reset();
                _fout.Close();
            }
        }
    }
}