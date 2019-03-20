using System;
using System.Globalization;
using MathNet.Numerics.LinearAlgebra.Double;

namespace QuickMotorV2
{
    public struct Angle : IComparable<Angle>
    {
        /// <summary>
        ///  Zero Degrees
        /// </summary>
        public static readonly Angle Zero = new Angle {AngleInRadians = 0};

        /// <summary>
        /// 180 Degrees
        /// </summary>
        public static readonly Angle Pi = new Angle {AngleInRadians = (float) Math.PI};

        /// <summary>
        /// Angle in radians
        /// </summary>
        private float _angle;

        /// <summary>
        /// Gets or sets the angle, makes sure the angle remains
        /// between 0 and 2Pi
        /// </summary>
        /// <value>
        /// The angle value.
        /// </value>
        private float AngleValue
        {
            get { return _angle; }

            set
            {
                if (Double.IsInfinity(value) || Double.IsNaN(value))
                {
                    _angle = 0;
                    return;
                }

                _angle = value;

                // Can't do mod on floats
                while (_angle >= 2*Math.PI)
                    _angle -= 2*(float) Math.PI;

                while (_angle < 0)
                    _angle += 2*(float) Math.PI;
            }
        }

        /// <summary>
        /// Gets/Sets the angle (in degrees)
        /// </summary>
        public float AngleInDegrees
        {
            get { return AngleValue*180/(float) Math.PI; }

            set { AngleValue = value*(float) Math.PI/180; }
        }

        /// <summary>
        /// Gets/Sets the angle (in radians);
        /// </summary>
        public float AngleInRadians
        {
            get { return _angle; }

            set { AngleValue = value; }
        }

        #region IComparable<Angle> Members

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>A 32-bit signed integer that indicates the relative order of the objects being compared. The return value has the following meanings:
        /// Value
        /// Meaning
        /// Less than zero
        /// This object is less than the <paramref name="other"/> parameter.
        /// Zero
        /// This object is equal to <paramref name="other"/>.
        /// Greater than zero
        /// This object is greater than <paramref name="other"/>.</returns>
        /// <remarks></remarks>
        public int CompareTo(Angle other)
        {
            if (this < other)
                return -1;

            if (this == other)
                return 0;

            return 1;
        }

        #endregion

        /// <summary>
        /// Returns the difference between two angles,
        /// the angle is always less then or equal to 180
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Angle Diff(Angle left, Angle right)
        {
            var x = new DenseMatrix(1, 1);
            x[0, 0] = 1;
            
            var temp = new Angle {AngleInRadians = left.AngleInRadians - right.AngleInRadians};

            if (temp.AngleInRadians > Math.PI)
                temp.AngleInRadians = Math.Abs((2*(float) Math.PI - temp.AngleInRadians));

            return temp;
        }

        /// <summary>
        /// Scale the angle
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Angle operator /(Angle left, double right)
        {
            return new Angle {AngleInDegrees = left.AngleInDegrees/(float) right};
        }

        /// <summary>
        /// Scale the angle
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Angle operator *(Angle left, double right)
        {
            return new Angle {AngleInDegrees = left.AngleInDegrees*(float) right};
        }

        /// <summary>
        /// Scale the angle
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Angle operator *(double left, Angle right)
        {
            return new Angle {AngleInDegrees = right.AngleInDegrees*(float) left};
        }

        /// <summary>
        /// Returns the addition of two angles
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Angle operator +(Angle left, Angle right)
        {
            return new Angle {AngleInRadians = (left.AngleInRadians + right.AngleInRadians)};
        }

        /// <summary>
        /// Returns the difference of two angles.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Angle operator -(Angle left, Angle right)
        {
            return new Angle {AngleInRadians = (left.AngleInRadians - right.AngleInRadians)};
        }

        /// <summary>
        /// Implements the operator -.
        /// </summary>
        /// <param name="angle">The angle.</param>
        /// <returns>The result of the operator.</returns>
        /// <remarks></remarks>
        public static Angle operator -(Angle angle)
        {
            return new Angle {AngleInRadians = -angle.AngleInRadians};
        }

        /// <summary>
        /// Returns true if left is within 180 deg counter-clockwise of right
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator <(Angle left, Angle right)
        {
            var leftUnit = new PointVector(1, left);
            var rightUnit = new PointVector(1, right);

            return PointVector.CrossProduct(leftUnit, rightUnit) < 0;
        }

        /// <summary>
        /// Determines if left is within 180 deg clockwise of right
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator >(Angle left, Angle right)
        {
            var leftUnit = new PointVector(1, left);
            var rightUnit = new PointVector(1, right);

            return PointVector.CrossProduct(leftUnit, rightUnit) > 0;
        }

        /// <summary>
        /// Determines if the right angle equals the left angle
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator ==(Angle left, Angle right)
        {
            return Math.Abs(left.AngleInRadians - right.AngleInRadians) < Constants.EPSILON;
        }

        /// <summary>
        /// Determines if the right angle does not equal the left angle
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static bool operator !=(Angle left, Angle right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Auto Generated
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(Angle other)
        {
            return other._angle.Equals(_angle);
        }

        /// <summary>
        /// Auto Generator
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (obj.GetType() != typeof (Angle)) return false;
            return Equals((Angle) obj);
        }

        /// <summary>
        /// Auto Generator
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            // ReSharper disable NonReadonlyFieldInGetHashCode
            return _angle.GetHashCode();
            // ReSharper restore NonReadonlyFieldInGetHashCode
        }

        public override string ToString()
        {
            return AngleInDegrees.ToString(CultureInfo.InvariantCulture);
        }
    }
}