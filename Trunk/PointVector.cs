using System;
using System.Drawing;

namespace QuickMotorV2
{
    /// <summary>
    /// PointVector a point that can be referenced as a point, or as a vector.
    /// </summary>
    public struct PointVector
    {
        /// <summary>
        /// The PointVector
        /// </summary>
        private PointF _point;

        /// <summary>
        /// Create a complex point from a PointF
        /// </summary>
        /// <param name="point"></param>
        public PointVector(PointF point)
        {
            _point = point;
        }

        /// <summary>
        /// Create a point from x and y
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public PointVector(float x, float y)
        {
            _point = new PointF(x, y);
        }

        /// <summary>
        /// Create a point from its direction and magnitude
        /// </summary>
        /// <param name="magnitude"></param>
        /// <param name="direction"></param>
        public PointVector(double magnitude, Angle direction)
        {
            _point = new PointF((float) (magnitude*Math.Cos(direction.AngleInRadians)),
                                (float) (magnitude*Math.Sin(direction.AngleInRadians)));
        }

        /// <summary>
        /// Gets / sets the X coordinate
        /// </summary>
        /// <value>
        /// The X.
        /// </value>
        public float X
        {
            get { return Point.X; }
            set { _point.X = value; }
        }

        /// <summary>
        /// Gets / sets the Y coordinate
        /// </summary>
        public float Y
        {
            get { return Point.Y; }
            set { _point.Y = value; }
        }

        /// <summary>
        /// Get the direction of the point
        /// </summary>
        public Angle Direction
        {
            get { return new Angle {AngleInRadians = (float) Math.Atan2(Point.Y, Point.X)}; }
        }

        /// <summary>
        /// Get or sets the magnitude
        /// </summary>
        /// <value>
        /// The magnitude.
        /// </value>
        public double Magnitude
        {
            get { return Math.Sqrt(Point.X*Point.X + Point.Y*Point.Y); }
            set { this = new PointVector(value, Direction); }
        }

        /// <summary>
        /// Get the point
        /// </summary>
        public PointF Point
        {
            get { return _point; }
        }

        /// <summary>
        /// Transforms a vector toTransform into the space of transformTo one of its orthogonal vectors
        /// transformTo = [x y]T then we transform to the space [x  y]T
        ///                                                     [-y x]
        /// </summary>
        /// <param name="transformTo"></param>
        /// <param name="toTransform"></param>
        /// <returns></returns>
        public static PointVector ToSpace(PointVector transformTo, PointVector toTransform)
        {
            // Create an orthogonal vector to transferTo
            var orthogonal = new PointVector(-transformTo.Point.Y, transformTo.Point.X);

            // Now transform toTransform to the space defined by the transformTo and its orthogonal vector
            return new PointVector(transformTo.X*toTransform.X + orthogonal.X*toTransform.Y,
                                   transformTo.Y*toTransform.X + orthogonal.Y*toTransform.Y);
        }

        /// <summary>
        /// Subtract two complex points
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static PointVector operator -(PointVector left, PointVector right)
        {
            return new PointVector(left.Point.X - right.Point.X, left.Point.Y - right.Point.Y);
        }

        /// <summary>
        /// Rotate the pointVector
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static PointVector operator -(PointVector left, Angle right)
        {
            return new PointVector(left.Magnitude, left.Direction - right);
        }

        /// <summary>
        /// Adds two complex points
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static PointVector operator +(PointVector left, PointVector right)
        {
            return new PointVector(left.Point.X + right.Point.X, left.Point.Y + right.Point.Y);
        }

        /// <summary>
        /// Rotate the pointVector
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static PointVector operator +(PointVector left, Angle right)
        {
            return new PointVector(left.Magnitude, left.Direction + right);
        }

        /// <summary>
        /// Computes the inner product between two points
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static float operator *(PointVector left, PointVector right)
        {
            return left.Point.X*right.Point.X + left.Point.Y*right.Point.Y;
        }

        /// <summary>
        /// Scale the vector
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static PointVector operator *(PointVector left, double right)
        {
            return new PointVector(left.Point.X*(float) right, left.Point.Y*(float) right);
        }

        /// <summary>
        /// Scale the vector
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static PointVector operator *(double left, PointVector right)
        {
            return new PointVector(right.Point.X*(float) left, right.Point.Y*(float) left);
        }

        /// <summary>
        /// Scale the vector
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static PointVector operator /(PointVector left, double right)
        {
            return new PointVector(left.Point.X/(float) right, left.Point.Y/(float) right);
        }

        /// <summary>
        /// Implements the operator ==.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The result of the operator.</returns>
        /// <remarks></remarks>
        public static bool operator ==(PointVector left, PointVector right)
        {
            return Math.Abs(left.X - right.X) < Constants.EPSILON && Math.Abs(left.Y - right.Y) < Constants.EPSILON;
        }

        /// <summary>
        /// Implements the operator !=.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The result of the operator.</returns>
        /// <remarks></remarks>
        public static bool operator !=(PointVector left, PointVector right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Compute the distance between two complex points
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static double Distance(PointVector left, PointVector right)
        {
            return (left - right).Magnitude;
        }

        /// <summary>
        /// Computers the dot product between the two vectors (you could also just use *)
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static double InnerProduct(PointVector left, PointVector right)
        {
            return left*right;
        }

        /// <summary>
        /// Computes the cross product between two vectors.  If the return value is 
        /// positive then left is clockwise of right, else left is counterclockwise
        /// of right with respect to the origin.  
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static double CrossProduct(PointVector left, PointVector right)
        {
            return left.Point.X*right.Point.Y - left.Point.Y*right.Point.X;
        }

        /// <summary>
        /// Determines is this instance equals the specified other.
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool Equals(PointVector other)
        {
            return other == this;
        }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object"/> is equal to this instance.
        /// </summary>
        /// <param name="obj">Another object to compare to.</param>
        /// <returns><c>true</c> if the specified <see cref="System.Object"/> is equal to this instance; otherwise, <c>false</c>.</returns>
        /// <remarks></remarks>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (obj.GetType() != typeof (PointVector)) return false;
            return Equals((PointVector) obj);
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <returns>A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table.</returns>
        /// <remarks></remarks>
        public override int GetHashCode()
        {
            // ReSharper disable NonReadonlyFieldInGetHashCode
            return _point.GetHashCode();
            // ReSharper restore NonReadonlyFieldInGetHashCode
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <returns></returns>
        public string Save()
        {
            return X + " " + Y;
        }
    }
}