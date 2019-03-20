using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public class FemmPoint : FemmData, ICloneable, IEquatable<FemmPoint>
    {
        /// <summary>
        /// Point vector
        /// </summary>
        private PointVector _pointVector;

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmPoint"/> class.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <param name="indexLocal">The index local.</param>
        public FemmPoint(PointVector point, int indexLocal)
        {
            PointVector = point;
            IndexLocal = indexLocal;
            Group = 0;
            NodeBoundry = 0;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmPoint"/> class.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <param name="indexLocal">The index local.</param>
        /// <param name="isShared">if set to <c>true</c> [is shared].</param>
        public FemmPoint(PointVector point, int indexLocal, bool isShared)
        {
            PointVector = point;
            IndexLocal = indexLocal;
            Group = 0;
            NodeBoundry = 0;
            IsConnect = isShared;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmPoint"/> class.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <param name="indexLocal">The index.</param>
        public FemmPoint(PointF point, int indexLocal)
        {
            PointVector = new PointVector(point);
            Group = 0;
            NodeBoundry = 0;
            IndexLocal = indexLocal;
        }      

        /// <summary>
        /// Initializes a new instance of an FemmPoint
        /// Sets the PointVector to (0,0);
        /// </summary>
        /// <param name="indexLocal"></param>
        public FemmPoint(int indexLocal)
        {
            PointVector = new PointVector(0, 0);
            Group = 0;
            NodeBoundry = 0;
            IndexLocal = indexLocal;
        }

        /// <summary>
        /// Gets or sets the index.
        /// </summary>
        /// <value>
        /// The index.
        /// </value>
        public int Index { get; set; }

        /// <summary>
        /// Gets or sets the X.
        /// </summary>
        /// <value>
        /// The X.
        /// </value>
        public double X
        {
            get { return PointVector.X; }
            set { _pointVector.X = (float)value; }
        }

        public double Y
        {
            get { return PointVector.Y; }
            set { _pointVector.Y = (float)value; }
        }


        /// <summary>
        /// Gets or sets the point.
        /// </summary>
        /// <value>
        /// The point.
        /// </value>
        public PointVector PointVector
        {
            get { return _pointVector; }
            set { _pointVector = value; }
        }

        /// <summary>
        /// Gets a DataGridViewRow description of the point.
        /// </summary>
        public override DataGridViewRow DataRow
        {
            get
            {
                var row = new DataGridViewRow();
                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells[0].Value = "PointVector" + IndexLocal;

                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells[1].Value = PointVector.X;

                row.Cells.Add(new DataGridViewTextBoxCell());
                row.Cells[2].Value = PointVector.Y;

                return row;
            }
        }

        #region ICloneable Members

        /// <summary>
        /// Creates a new object that is a copy of the current instance.
        /// Does a shallow copy, but every field is a value type
        /// </summary>
        /// <returns>A new object that is a copy of this instance.</returns>
        /// <remarks></remarks>
        public override Object Clone()
        {
            return MemberwiseClone();
        }

        #endregion

        #region IEquatable<FemmPoint> Members

        /// <summary>
        /// Determines if this equals the specified other.
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public bool Equals(FemmPoint other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return other.PointVector == PointVector;
        }

        #endregion

        /// <summary>
        /// Rotates the point
        /// </summary>
        /// <param name="angle">The angle.</param>
        /// <remarks></remarks>
        public override void AddAngle(Angle angle)
        {
            PointVector = PointVector + angle;
        }

        /// <summary>
        /// The select path for a point is a circle of radius 5 that surrounds
        /// the point.  The select path is what the user clicks if they wish to move
        /// the point.  
        /// </summary>
        /// <param name="transformMatrix">The transform matrix.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public override GraphicsPath SelectPath(Matrix transformMatrix)
        {
            var path = new GraphicsPath();
            var p = new[] {PointVector.Point};

            transformMatrix.TransformPoints(p);

            path.AddEllipse(new RectangleF(p[0].X - 5, p[0].Y - 5, 10, 10));
            return path;
        }

        /// <summary>
        /// Moves the point.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <returns></returns>
        public override bool MovePoint(PointVector point)
        {
            PointVector = point;

            return true;
        }

        /// <summary>
        /// Transforms the point
        /// </summary>
        /// <param name="transform">The transform.</param>
        public override void Transform(Matrix transform)
        {
            PointF[] point = new[] {PointVector.Point};
            transform.TransformPoints(point);

            PointVector = new PointVector(point[0]);
        }

        /// <summary>
        /// Returns the point symmetric to this one with respect to a center vector
        /// </summary>
        /// <param name="center"></param>
        /// <returns></returns>
        public PointVector SymmetricPoint(Angle center)
        {
            PointVector symPoint = PointVector;

            if (symPoint.Direction < center)
                symPoint = symPoint - 2*(symPoint.Direction - center);

            else
                symPoint = symPoint + 2*(center - symPoint.Direction);

            return symPoint;
        }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var pointString = new StringBuilder();

            pointString.Append(PointVector.Point.X);
            pointString.Append('\t');
            pointString.Append(-PointVector.Point.Y);
            pointString.Append('\t');
            pointString.Append(Group);
            pointString.Append('\t');
            pointString.Append(NodeBoundry);

            return pointString.ToString();
        }

        /// <summary>
        /// Implements the operator ==.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The result of the operator.</returns>
        /// <remarks></remarks>
        public static bool operator ==(FemmPoint left, FemmPoint right)
        {
            if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
                   return true;

            if (ReferenceEquals(null, left)) return false;
            return left.Equals(right);
        }

        /// <summary>
        /// Implements the operator !=.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>The result of the operator.</returns>
        /// <remarks></remarks>
        public static bool operator !=(FemmPoint left, FemmPoint right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object"/> is equal to this instance.
        /// </summary>
        /// <param name="obj">The <see cref="T:System.Object"/> to compare with the current <see cref="T:System.Object"/>.</param>
        /// <returns><c>true</c> if the specified <see cref="System.Object"/> is equal to this instance; otherwise, <c>false</c>.</returns>
        /// <remarks></remarks>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != typeof (FemmPoint)) return false;
            return Equals((FemmPoint) obj);
        }

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <returns>A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table.</returns>
        /// <remarks></remarks>
        public override int GetHashCode()
        {
            return PointVector.GetHashCode();
        }

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <returns></returns>
        public override string Save()
        {
            return base.Save() + " " + PointVector.Save() + " " + IndexLocal + " " + Index;
        }

        public FemmPoint (string point)
        {
            string[] data = point.Split(new [] {' '});

            Group = int.Parse(data[0]);
            IsConnect = bool.Parse(data[1]);
            NodeBoundry = int.Parse(data[2]);

            float x = float.Parse(data[3]);
            float y = float.Parse(data[4]);

            PointVector = new PointVector(x, y);

            IndexLocal = int.Parse(data[5]);
            Index = int.Parse(data[6]);
        }
    }
}