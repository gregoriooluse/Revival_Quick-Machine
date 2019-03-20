using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public abstract class FemmData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FemmData"/> class.
        /// </summary>
        protected FemmData()
        {
            IsConnect = false;
        }
        
        /// <summary>
        /// Gets or sets the node boundary.
        /// </summary>
        /// <value>
        /// The node boundary.
        /// </value>
        public int NodeBoundry { get; set; }

        /// <summary>
        /// Gets or sets the group.
        /// </summary>
        /// <value>
        /// The group.
        /// </value>
        public int Group { get; set; }

        /// <summary>
        /// Gets or sets the local index
        /// The index of point in the local
        /// points list (use for the individual objects
        /// (tooth/lobe/winding area).  
        /// </summary>
        /// <value>
        /// The local index.
        /// </value>
        public int IndexLocal { get; set; }

        /// <summary>
        /// Gets the DataGridViewRow row
        /// </summary>
        /// <remarks></remarks>
        public abstract DataGridViewRow DataRow { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is connect.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is connect; otherwise, <c>false</c>.
        /// </value>
        public bool IsConnect { get; set; }

        /// <summary>
        /// Determines whether the selected path is visible under the transposeMatrix transform
        /// </summary>
        /// <param name="point">The point.</param>
        /// <param name="transposeMatrix">The transpose matrix.</param>
        /// <returns><c>true</c> if the selected path is visible; otherwise, <c>false</c>.</returns>
        /// <remarks></remarks>
        public virtual bool IsVisible(PointF point, Matrix transposeMatrix)
        {
            GraphicsPath sPath = SelectPath(transposeMatrix);
            return sPath.IsVisible(point);
        }

        /// <summary>
        /// Returns the select path for the FemmItem -- for a point this 
        /// will be a circle, and for a line/arc this will be a square.
        /// </summary>
        /// <param name="transposeMatrix">The transpose matrix.</param>
        /// <returns></returns>
        /// <remarks></remarks>
        public abstract GraphicsPath SelectPath(Matrix transposeMatrix);

        /// <summary>
        /// Adds the angle to the femm object
        /// </summary>
        /// <param name="angle">The angle.</param>
        /// <remarks></remarks>
        public abstract void AddAngle(Angle angle);

        /// <summary>
        /// Moves the select point. Returns a boolean value that determines, if the point
        /// can continue to move or if the point has just snapped into place
        /// </summary>
        /// <param name="point">The point.</param>
        /// <returns></returns>
        public abstract bool MovePoint(PointVector point);

        /// <summary>
        /// Clones this instance.
        /// </summary>
        /// <returns></returns>
        public abstract object Clone();

        /// <summary>
        /// Transforms the data
        /// </summary>
        /// <param name="transform">The transform.</param>
        public abstract void Transform(Matrix transform);

        public virtual string Save()
        {
            return Group + " " + IsConnect + " " + NodeBoundry;
        }
    }
}