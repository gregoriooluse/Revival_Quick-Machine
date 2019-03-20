using System;
using System.Drawing;
using System.Text;

namespace QuickMotorV2
{
    public class FemmBlock
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FemmBlock"/> class.
        /// </summary>
        /// <param name="point">The point.</param>
        /// <param name="material">The material.</param>
        /// <param name="mesh">The mesh</param>
        /// <param name="group">The group.</param>
        public FemmBlock(PointF point, FemmMaterial material, double mesh, FemmGroup group)
        {
            External = false;
            MeshSize = mesh;
            Turns = 1;
            Group = group;
            MagDirection = 0;
            Circuit = 0;

            Point = new PointF(point.X, -point.Y);
            Material = material;
        }

        /// <summary>
        /// Gets or sets the group.
        /// </summary>
        /// <value>
        /// The group.
        /// </value>
        public FemmGroup Group { get; set; }

        /// <summary>
        /// Gets or sets the point.
        /// </summary>
        /// <value>
        /// The point.
        /// </value>
        public PointF Point { get; set; }

        /// <summary>
        /// Gets or sets the material.
        /// </summary>
        /// <value>
        /// The material.
        /// </value>
        public FemmMaterial Material { get; set; }

        /// <summary>
        /// Gets or sets the size of the mesh.
        /// </summary>
        /// <value>
        /// The size of the mesh.
        /// </value>
        public double MeshSize { get; set; }

        /// <summary>
        /// Gets or sets the mag direction.
        /// </summary>
        /// <value>
        /// The mag direction.
        /// </value>
        public double MagDirection { get; set; }

        /// <summary>
        /// Gets or sets the turns.
        /// </summary>
        /// <value>
        /// The turns.
        /// </value>
        public int Turns { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="FemmBlock"/> is external.
        /// </summary>
        /// <value>
        ///   <c>true</c> if external; otherwise, <c>false</c>.
        /// </value>
        public bool External { get; set; }

        /// <summary>
        /// Gets or sets the circuit.
        /// </summary>
        /// <value>
        /// The circuit.
        /// </value>
        public int Circuit { get; set; }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var pointString = new StringBuilder();

            pointString.Append(Point.X);
            pointString.Append('\t');
            pointString.Append(Point.Y);
            pointString.Append('\t');
            pointString.Append(Material.Index + 1);
            pointString.Append('\t');
            pointString.Append(MeshSize);
            pointString.Append('\t');
            pointString.Append(Circuit);
            pointString.Append('\t');
            pointString.Append(MagDirection);
            pointString.Append('\t');
            pointString.Append(Convert.ToInt32(Group));
            pointString.Append('\t');
            pointString.Append(Turns);
            pointString.Append('\t');
            pointString.Append(Convert.ToInt32(External));

            return pointString.ToString();
        }
    }
}