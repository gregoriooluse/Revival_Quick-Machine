using System;
using System.Drawing;

namespace QuickMotorV2
{
    public class Events
    {
        #region Delegates
                
        public delegate void FilterChangedHandler(object sender, EventArgs e);

        public static event FilterChangedHandler FilterChanged;

        public static void FireFilterChanged(object sender, EventArgs e)
        {
            if (FilterChanged != null)
                FilterChanged(sender, e);
        }

        public delegate void InputChanged(object sender, InputChangedEventArgs e);

        public delegate void MotorClicked(object sender, MotorClickEventArgs e);

        public delegate void NormEvent(object sender, EventArgs e);

        public delegate void NumTurns(object sender, NumChangedArgs e);

        public delegate void WindingSelect(object sender, WindingSelectEventArgs e);

        #endregion

        public static event MotorClicked MotorClickedEvent;

        public static void FireMotorClicked(object sender, MotorClickEventArgs e)
        {
            if (MotorClickedEvent != null)
                MotorClickedEvent(sender, e);
        }

        public static event InputChanged InputChangedEvent;

        public static void FireInputChanged(object sender, InputChangedEventArgs e)
        {
            if (InputChangedEvent == null) return;

            InputChangedEvent(sender, e);
            FireInputChangeFinished(new object(), new EventArgs());
        }

        public static event InputChanged ShapeInputChangedEvent;

        public static void FireShapeInputChanged(object sender, InputChangedEventArgs e)
        {
            if (ShapeInputChangedEvent == null) return;

            ShapeInputChangedEvent(sender, e);
        }

        public static event InputChanged InputChangedSweep;

        public static void FireInputChangedSweep(object sender, InputChangedEventArgs e)
        {
            if (InputChangedSweep != null)
                InputChangedSweep(sender, e);
        }

        public static event NormEvent InputChangeFinished;

        public static void FireInputChangeFinished(object sender, EventArgs e)
        {
            if (InputChangeFinished != null)
                InputChangeFinished(sender, e);
        }

        public static event NormEvent MotorReadyToDraw;

        public static void FireMotorReadyToDraw(object sender, EventArgs e)
        {
            if (MotorReadyToDraw != null)
                MotorReadyToDraw(sender, e);
        }

        public static event NormEvent RotorMoved;

        public static void FireRotorMoved(object sender, EventArgs e)
        {
            if (RotorMoved != null)
                RotorMoved(sender, e);
        }

        public static event WindingSelect WindingSelected;

        public static void FireWindingSelected(object sender, WindingSelectEventArgs e)
        {
            if (WindingSelected != null)
                WindingSelected(sender, e);
        }

        public static event WindingSelect WindingUnSelected;

        public static void FireWindingUnSelected(object sender, WindingSelectEventArgs e)
        {
            if (WindingUnSelected != null)
                WindingUnSelected(sender, e);
        }

        public static event NumTurns NumTurnsChanged;

        public static void FireNumTurnsChanged(object sender, NumChangedArgs e)
        {
            if (NumTurnsChanged != null)
                NumTurnsChanged(sender, e);
        }

        public static event NumTurns NumTurnsNonUniformChanged;

        public static void FireNumTurnsNonUniformChanged(object sender, NumChangedArgs e)
        {
            if (NumTurnsNonUniformChanged != null)
                NumTurnsNonUniformChanged(sender, e);
        }

        #region Nested type: InputChangedEventArgs

        public class InputChangedEventArgs : EventArgs
        {
            private readonly string _name;
            private readonly int _priority;

            /// <summary>
            /// Initializes a new instance of the <see cref="InputChangedEventArgs"/> class.
            /// </summary>
            /// <param name="priority">The priority.</param>
            /// <param name="name">Name of input</param>
            public InputChangedEventArgs(int priority, string name)
            {
                _priority = priority;
                _name = name;
            }

            /// <summary>
            /// Gets the priority.
            /// </summary>
            public int Priority
            {
                get { return _priority; }
            }

            public string Name
            {
                get { return _name; }
            }
        }

        #endregion

        #region Nested type: MotorClickEventArgs

        public class MotorClickEventArgs : EventArgs
        {
            private readonly FemmGroup _group;
            private readonly int _index;
            private readonly PointF _point;
            private readonly SelectMode _selectMode;

            public MotorClickEventArgs(PointF point, SelectMode mode, FemmGroup group, int index)
            {
                _point = point;
                _selectMode = mode;
                _group = group;
                _index = index;
            }

            public FemmGroup Group
            {
                get { return _group; }
            }

            public int Index
            {
                get { return _index; }
            }

            public PointF Point
            {
                get { return _point; }
            }

            public SelectMode SelectMode
            {
                get { return _selectMode; }
            }
        }

        #endregion

        #region Nested type: NumChangedArgs

        public class NumChangedArgs : EventArgs
        {
            private readonly bool _isZero;

            /// <summary>
            /// Initializes a new instance of the <see cref="WindingSelectEventArgs"/> class.
            /// </summary>
            /// <param name="isZero">if set to <c>true</c> [is zero].</param>
            public NumChangedArgs(bool isZero)
            {
                _isZero = isZero;
            }

            /// <summary>
            /// Gets the winding.
            /// </summary>
            public bool IsZero
            {
                get { return _isZero; }
            }
        }

        #endregion

        #region Nested type: WindingSelectEventArgs

        public class WindingSelectEventArgs : EventArgs
        {
            private readonly Winding _winding;

            /// <summary>
            /// Initializes a new instance of the <see cref="WindingSelectEventArgs"/> class.
            /// </summary>
            /// <param name="winding">The winding.</param>
            public WindingSelectEventArgs(Winding winding)
            {
                _winding = winding;
            }

            /// <summary>
            /// Gets the winding.
            /// </summary>
            public Winding Winding
            {
                get { return _winding; }
            }
        }

        #endregion
    }
}