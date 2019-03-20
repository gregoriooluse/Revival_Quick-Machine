using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace QuickMotorV2
{
    public class Phase : IComparable
    {
        /// <summary>
        /// Rotor
        /// </summary>
        private readonly Rotor _rotor;

        /// <summary>
        /// Start Tooth
        /// </summary>
        private readonly int _startTooth;

        /// <summary>
        /// Stator
        /// </summary>
        private readonly Stator _stator;

        /// <summary>
        /// angle that the phase is off
        /// </summary>
        private Angle _arcOff;

        /// <summary>
        /// angle that the phase is one
        /// </summary>
        private Angle _arcOn;

        /// <summary>
        /// List of right windings
        /// </summary>
        private List<RightWinding> _endWindings;

        /// <summary>
        /// Index of phase
        /// </summary>
        private int _index;

        /// <summary>
        /// Flag set when phase is in series
        /// </summary>
        private bool _isSeries;

        /// <summary>
        /// Peak current of the phase
        /// </summary>
        private double _peakCurrent;

        /// <summary>
        /// start angle of phase
        /// </summary>
        private Angle _startAngle;

        /// <summary>
        /// Direction of the the first tooth
        /// </summary>
        private WindingDirection _startDirection;

        /// <summary>
        /// List of left windings
        /// </summary>
        private List<LeftWinding> _startWindings;

        /// <summary>
        /// Initializes a new instance of the <see cref="Phase"/> class.
        /// </summary>
        /// <param name="stator">The stator.</param>
        /// <param name="rotor">The rotor.</param>
        /// <param name="index"></param>
        public Phase(Stator stator, Rotor rotor, int index)
        {
            _startAngle = new Angle {AngleInDegrees = 0};
            _arcOff = new Angle {AngleInDegrees = 360};
            _arcOn = new Angle {AngleInDegrees = 0};
            _startWindings = new List<LeftWinding>();
            _endWindings = new List<RightWinding>();
            _startTooth = -1;

            _stator = stator;
            _rotor = rotor;

            _isSeries = true;
            _startDirection = WindingDirection.In;

            _peakCurrent = 20;
            _index = index;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Phase"/> class.
        /// </summary>
        /// <param name="toothInc">The tooth inc.</param>
        /// <param name="startTooth">The start tooth.</param>
        /// <param name="rotor">The rotor.</param>
        /// <param name="stator">The stator.</param>
        public Phase(int toothInc, int startTooth, Rotor rotor, Stator stator)
        {
            _stator = stator;
            _rotor = rotor;
            _peakCurrent = 20;
            _isSeries = true;
            _startTooth = startTooth%_stator.NumTeeth;

            SetTeeth(toothInc, startTooth);
            SetAngles();

            _index = 0;
        }

        /// <summary>
        /// Gets a value indicating whether this instance is on.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is on; otherwise, <c>false</c>.
        /// </value>
        public bool IsOn
        {
            get { return IsAngleInPhase(_rotor.Angle); }
        }

        public string Name
        {
            get { return "Phase" + (char) ('A' + _index); }
        }

        /// <summary>
        /// Gets or sets the peak current.
        /// </summary>
        /// <value>
        /// The peak current.
        /// </value>
        public double PeakCurrent
        {
            get { return _peakCurrent; }
            set { _peakCurrent = value; }
        }

        /// <summary>
        /// Sets the start direction.
        /// </summary>
        /// <value>
        /// The start direction.
        /// </value>
        public WindingDirection StartDirection
        {
            set
            {
                _startDirection = value;
                SetDirection();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is series.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is series; otherwise, <c>false</c>.
        /// </value>
        public bool IsSeries
        {
            get { return _isSeries; }
            set { _isSeries = value; }
        }

        /// <summary>
        /// Gets or sets the start windings.
        /// </summary>
        /// <value>
        /// The start windings.
        /// </value>
        public List<LeftWinding> StartWindings
        {
            set { _startWindings = value; }
            get { return _startWindings; }
        }

        /// <summary>
        /// Gets or sets the end windings.
        /// </summary>
        /// <value>
        /// The end windings.
        /// </value>
        public List<RightWinding> EndWindings
        {
            set { _endWindings = value; }
            get { return _endWindings; }
        }

        /// <summary>
        /// start angle of phase
        /// </summary>
        public Angle StartAngle
        {
            get { return _startAngle; }
            set { _startAngle = value; }
        }

        /// <summary>
        /// angle that the phase is one
        /// </summary>
        public Angle ArcOn
        {
            get { return _arcOn; }
            set { _arcOn = value; }
        }

        /// <summary>
        /// angle that the phase is off
        /// </summary>
        public Angle ArcOff
        {
            get { return _arcOff; }
            set { _arcOff = value; }
        }

        /// <summary>
        /// Index of phase
        /// </summary>
        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }

        #region IComparable Members

        /// <summary>
        /// Compares the current instance with another object of the same type and returns an integer that 
        /// indicates whether the current instance precedes, follows, or occurs in the same position in 
        /// the sort order as the other object.
        /// </summary>
        /// <param name="obj">An object to compare with this instance.</param>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has these 
        /// meanings: Value Meaning Less than zero This instance is less than 
        /// <paramref name="obj"/>. Zero This instance is equal to <paramref name="obj"/>.
        ///  Greater than zero This instance is greater than <paramref name="obj"/>.
        /// </returns>
        /// <exception cref="T:System.ArgumentException">
        ///   <paramref name="obj"/> is not the same type as this instance. </exception>
        public int CompareTo(object obj)
        {
            if (_startAngle.AngleInDegrees < ((Phase) obj).StartAngle.AngleInDegrees)
                return -1;

            if (_startAngle.AngleInDegrees > ((Phase) obj).StartAngle.AngleInDegrees)
                return 1;

            return 0;
        }

        #endregion

        public string Save()
        {
            var phase = new StringBuilder();

            phase.AppendLine(_index.ToString());
            phase.AppendLine(_startAngle.AngleInRadians.ToString());
            phase.AppendLine(_arcOn.AngleInRadians.ToString());
            phase.AppendLine(_arcOff.AngleInRadians.ToString());
            phase.AppendLine(_peakCurrent.ToString());
            phase.AppendLine(_isSeries.ToString());

            phase.AppendLine(_startWindings.Count.ToString());

            foreach (var winding in _startWindings)
                phase.AppendLine(winding.Index.ToString());

            phase.AppendLine(_endWindings.Count.ToString());

            foreach (var winding in _endWindings)
                phase.AppendLine(winding.Index.ToString());

            return phase.ToString();
        }

        /// <summary>
        /// Resets the windings.
        /// </summary>
        public void ResetWindings()
        {
            var tempListLeft = new List<LeftWinding>();
            var tempListRight = new List<RightWinding>();

            for (int i = 0; i < _startWindings.Count; i++)
            {
                tempListLeft.Add((LeftWinding) _stator.Teeth[_startWindings[i].Index].WindingLeft);
                tempListLeft[i].Direction = _startWindings[i].Direction;
                tempListLeft[i].Phase = this;
            }

            for (int i = 0; i < _endWindings.Count; i++)
            {
                tempListRight.Add((RightWinding) _stator.Teeth[_endWindings[i].Index].WindingRight);
                tempListRight[i].Direction = _endWindings[i].Direction;
                tempListRight[i].Phase = this;
            }

            _startWindings = tempListLeft;
            _endWindings = tempListRight;
        }

        /// <summary>
        /// Adds the winding.
        /// </summary>
        /// <param name="winding">The winding.</param>
        public void AddWinding(Winding winding)
        {
            winding.Phase = this;

            if (winding is LeftWinding)
            {
                for (int i = 0; i < _startWindings.Count; i++)
                {
                    if (_startWindings[i].Index == winding.Index)
                    {
                        _startWindings[i] = (LeftWinding) winding;
                        return;
                    }
                }

                _startWindings.Add((LeftWinding) winding);
            }

            else
            {
                for (int i = 0; i < _endWindings.Count; i++)
                {
                    if (_endWindings[i].Index == winding.Index)
                    {
                        _endWindings[i] = (RightWinding) winding;
                        return;
                    }
                }

                _endWindings.Add((RightWinding) winding);
                winding.Phase = this;
            }
        }

        /// <summary>
        /// Removes the winding.
        /// </summary>
        /// <param name="winding">The winding.</param>
        public void RemoveWinding(Winding winding)
        {
            if (winding is LeftWinding)
                _startWindings.Remove((LeftWinding) winding);
            else
                _endWindings.Remove((RightWinding) winding);
        }

        /// <summary>
        /// Determines whether the angle is in the phase.
        /// </summary>
        /// <param name="angle">The angle.</param>
        /// <returns>
        ///   <c>true</c> if the angle is in the phase; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAngleInPhase(Angle angle)
        {
            // ReSharper disable CompareOfFloatsByEqualityOperator
            if (_arcOn.AngleInDegrees == 0)
                return false;
            // ReSharper restore CompareOfFloatsByEqualityOperator

            Angle total = ArcOn + ArcOff;

            if (angle == StartAngle)
                return true;

            if (angle == StartAngle + total)
                return false;

            if (total.AngleInDegrees != 0)
            {
                while ((angle > StartAngle + total) || (angle < StartAngle))
                    angle -= total;
            }

            if (angle == StartAngle + ArcOn)
                return true;

            if (angle > StartAngle && angle < StartAngle + ArcOn)
                return true;

            return false;
        }

        /// <summary>
        /// Gets the femm circuits.
        /// </summary>
        /// <param name="circuits">The circuits.</param>
        public void GetFemmData(List<FemmCircuit> circuits, bool on, bool off)
        {
            if(off)
                circuits.Add(new FemmCircuit(_isSeries, 0, _index + 1, "Phase " + this));

            else if (on)
                circuits.Add(IsAngleInPhase(_rotor.Angle)
                                 ? new FemmCircuit(_isSeries, _peakCurrent, _index + 1, "Phase " + this)
                                 : new FemmCircuit(_isSeries, 0, _index + 1, "Phase " + this));
            else
                circuits.Add(new FemmCircuit(_isSeries, _peakCurrent, _index + 1, "Phase " + this));
        }

        /// <summary>
        /// Sets the teeth.
        /// </summary>
        /// <param name="toothInc">The tooth inc.</param>
        /// <param name="startTooth">The start tooth.</param>
        private void SetTeeth(int toothInc, int startTooth)
        {
            _startWindings = new List<LeftWinding>();
            _endWindings = new List<RightWinding>();

            int currentTooth = startTooth%_stator.NumTeeth;

            for (int i = 0; i < _stator.NumTeeth/toothInc; i++)
            {
                _startWindings.Add((LeftWinding) _stator.Teeth[currentTooth].WindingLeft);
                _endWindings.Add((RightWinding) _stator.Teeth[currentTooth].WindingRight);

                _startWindings[_startWindings.Count - 1].Phase = this;
                _endWindings[_endWindings.Count - 1].Phase = this;

                currentTooth = (currentTooth + toothInc)%_stator.NumTeeth;
            }
        }

        /// <summary>
        /// Sets the angles.
        /// </summary>
        private void SetAngles()
        {
            var lobeHalfArc = new Angle {AngleInDegrees = _rotor.Lobes[0].OuterArc.AngleInDegrees/2};
            var toothHalfArc = new Angle
                {AngleInDegrees = _stator.Teeth[_startTooth].MidArcLine.ArcAngle.AngleInDegrees/2};
            Angle nextLobeLeftEdge = _rotor.Lobes[1].InnerLeft.PointVector.Direction;

            Angle tempStart = _stator.Teeth[_startTooth].CenterVector.Direction - (lobeHalfArc + toothHalfArc);
            nextLobeLeftEdge += tempStart;

            if (_stator.Teeth[_startTooth].ContainsAngle(nextLobeLeftEdge))
                tempStart += Angle.Diff(nextLobeLeftEdge, _stator.Teeth[_startTooth].InRight.PointVector.Direction);

            _arcOn = Angle.Diff(tempStart, _stator.Teeth[_startTooth].CenterVector.Direction);
            _arcOff = (new Angle {AngleInDegrees = 360f/_rotor.NumLobes}) - _arcOn;

            _startAngle.AngleInDegrees = tempStart.AngleInDegrees %= 360f/_rotor.NumLobes;
        }

        /// <summary>
        /// Sets the direction of each tooth;
        /// </summary>
        private void SetDirection()
        {
            WindingDirection current = _startDirection;

            if (_endWindings.Count != _startWindings.Count)
                throw new ArgumentException("EndWindings do not equal StartWindings");

            for (int i = 0; i < _endWindings.Count; i++)
            {
                _startWindings[i].Direction = current;
                current = (WindingDirection) (((int) current + 1)%2);

                _endWindings[i].Direction = current;
            }
        }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            return ((char) ('A' + _index)).ToString(CultureInfo.InvariantCulture);
        }
    }
}