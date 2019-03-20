using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace QuickMotorV2
{
    public class FemmMaterial
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FemmMaterial"/> class.
        /// </summary>
        /// <remarks></remarks>
        public FemmMaterial()
        {
            FileName = string.Empty;
            Name = string.Empty;
            LinearBH = true;
            RelPermeabilityHorz = 1;
            RelPermeabilityVert = 1;
            HysteresisLagMax = new Angle {AngleInDegrees = 0};
            HysteresisLagHorz = new Angle {AngleInDegrees = 0};
            HysteresisLagVert = new Angle {AngleInDegrees = 0};
            MagCoercivity = 0;
            ElectricalConductivity = 0;
            SourceCurrentDensityReal = 0;
            LamStrand = FemmMatrialLamStrand.Non;
            LamThickness = 0;
            LamFillFactor = 1;
            NumStrands = 1;
            StrandDia = 0;

            BHPoints = new List<PointF>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmMaterial"/> class.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        public FemmMaterial(string fileName)
        {
            FileName = fileName;
            CreateFromFile(fileName);
        }

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        /// <value>The name of the file.</value>
        /// <remarks></remarks>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the index.
        /// </summary>
        /// <value>
        /// The index.
        /// </value>
        public int Index { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [linear BH].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [linear BH]; otherwise, <c>false</c>.
        /// </value>
        public bool LinearBH { get; set; }

        /// <summary>
        /// Gets or sets the relative permeability in y direction.
        /// </summary>
        /// <value>
        /// The relative permeability vert.
        /// </value>
        public double RelPermeabilityVert { get; set; }

        /// <summary>
        /// Gets or sets the relative permeability in x direction.
        /// </summary>
        /// <value>
        /// The relative permeability vert.
        /// </value>
        public double RelPermeabilityHorz { get; set; }

        /// <summary>
        /// Gets or sets the hysteresis lag angle in y direction.
        /// </summary>
        /// <value>
        /// The hysteresis lag angle.
        /// </value>
        public Angle HysteresisLagVert { get; set; }

        /// <summary>
        /// Gets or sets the hysteresis lag angle in x direction.
        /// </summary>
        /// <value>
        /// The hysteresis lag angle.
        /// </value>
        public Angle HysteresisLagHorz { get; set; }

        /// <summary>
        /// Gets or sets the magnet's coercivity.
        /// </summary>
        /// <value>
        /// The magnet's coercivity.
        /// </value>
        public double MagCoercivity { get; set; }

        /// <summary>
        /// Gets or sets the electrical conductivity.
        /// </summary>
        /// <value>
        /// The electrical conductivity.
        /// </value>
        public double ElectricalConductivity { get; set; }

        /// <summary>
        /// Gets or sets the source current density - real 
        /// </summary>
        /// <value>
        /// The source current density.
        /// </value>
        public double SourceCurrentDensityReal { get; set; }

        /// <summary>
        /// Gets or sets the lamination/strand value.
        /// </summary>
        /// <value>
        /// The lamination/strand value.
        /// </value>
        public FemmMatrialLamStrand LamStrand { get; set; }

        /// <summary>
        /// Gets or sets the lamination thickness.
        /// </summary>
        /// <value>
        /// The lamination thickness.
        /// </value>
        public double LamThickness { get; set; }

        /// <summary>
        /// Gets or sets the lamination fill factor.
        /// </summary>
        /// <value>
        /// The lamination fill factor.
        /// </value>
        public double LamFillFactor { get; set; }

        /// <summary>
        /// Gets or sets the number strands.
        /// </summary>
        /// <value>
        /// The number strands.
        /// </value>
        public int NumStrands { get; set; }

        /// <summary>
        /// Gets or sets the strand diameter.
        /// </summary>
        /// <value>
        /// The strand diameter.
        /// </value>
        public double StrandDia { get; set; }

        /// <summary>
        /// Gets or sets the BH points.
        /// </summary>
        /// <value>
        /// The BH points.
        /// </value>
        public List<PointF> BHPoints { get; set; }

        /// <summary>
        /// Gets or sets the hysteresis lag angle max - for nonlinear bh.
        /// </summary>
        /// <value>
        /// The hysteresis lag angle max 
        /// </value>
        public Angle HysteresisLagMax { get; set; }

        /// <summary>
        /// Gets or sets the source current density - imaginary
        /// </summary>
        /// <value>
        /// The source current density.
        /// </value>
        public double SourceCurrentDensityImag { get; set; }

        /// <summary>
        /// Creates from array.
        /// </summary>
        /// <param name="lines">The lines.</param>
        /// <remarks></remarks>
        public void CreateFromArray(string[] lines)
        {
            FileName = string.Empty;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim() == string.Empty)
                    continue;

                string propName = GetPropName(lines[i]);

                switch (propName)
                {
                    case "BlockName":
                        Name = lines[i].Substring(lines[i].IndexOf("\"") + 1,
                                                  lines[i].LastIndexOf("\"") - lines[i].IndexOf("\"") - 1);
                        break;

                    case "Mu_x":
                        RelPermeabilityHorz = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "Mu_y":
                        RelPermeabilityVert = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "H_c":
                        MagCoercivity = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "J_re":
                        SourceCurrentDensityReal = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "J_im":
                        SourceCurrentDensityReal = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "Sigma":
                        ElectricalConductivity = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "d_lam":
                        LamThickness = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "Phi_h":
                        HysteresisLagMax = new Angle
                            {
                                AngleInDegrees =
                                    float.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString())
                            };
                        break;

                    case "Phi_hx":
                        HysteresisLagHorz = new Angle
                            {
                                AngleInDegrees =
                                    float.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString())
                            };
                        break;

                    case "Phi_hy":
                        HysteresisLagVert = new Angle
                            {
                                AngleInDegrees =
                                    float.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString())
                            };
                        break;

                    case "LamType":
                        LamStrand = (FemmMatrialLamStrand) int.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "LamFill":
                        LamFillFactor = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "NStrands":
                        NumStrands = int.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "WireD":
                        StrandDia = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "BHPoints":
                        BHPoints = new List<PointF>();

                        int numPoints = int.Parse(Regex.Match(lines[i], "[0-9.]+").ToString());

                        LinearBH = numPoints == 0;

                        for (int j = 0; j < numPoints; j++)
                        {
                            i++;
                            BHPoints.Add(GetPoint(lines[i]));
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Creates from file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <remarks></remarks>
        public void CreateFromFile(string fileName)
        {
            FileName = fileName;
            string[] lines;

            using (var reader = new StreamReader(fileName.Trim()))
                lines = reader.ReadToEnd().Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim() == string.Empty)
                    continue;

                string propName = GetPropName(lines[i]);

                switch (propName)
                {
                    case "BlockName":
                        Name = lines[i].Substring(lines[i].IndexOf("\"") + 1,
                                                  lines[i].LastIndexOf("\"") - lines[i].IndexOf("\"") - 1);
                        break;

                    case "Mu_x":
                        RelPermeabilityHorz = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "Mu_y":
                        RelPermeabilityVert = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "H_c":
                        MagCoercivity = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "J_re":
                        SourceCurrentDensityReal = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "J_im":
                        SourceCurrentDensityReal = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "Sigma":
                        ElectricalConductivity = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "d_lam":
                        LamThickness = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "Phi_h":
                        HysteresisLagMax = new Angle
                            {
                                AngleInDegrees =
                                    float.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString())
                            };
                        break;

                    case "Phi_hx":
                        HysteresisLagHorz = new Angle
                            {
                                AngleInDegrees =
                                    float.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString())
                            };
                        break;

                    case "Phi_hy":
                        HysteresisLagVert = new Angle
                            {
                                AngleInDegrees =
                                    float.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString())
                            };
                        break;

                    case "LamType":
                        LamStrand = (FemmMatrialLamStrand) int.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "LamFill":
                        LamFillFactor = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "NStrands":
                        NumStrands = int.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "WireD":
                        StrandDia = double.Parse(Regex.Match(lines[i], "[0-9.-]+").ToString());
                        break;

                    case "BHPoints":
                        BHPoints = new List<PointF>();

                        int numPoints = int.Parse(Regex.Match(lines[i], "[0-9.]+").ToString());

                        LinearBH = numPoints == 0;

                        for (int j = 0; j < numPoints; j++)
                        {
                            i++;
                            BHPoints.Add(GetPoint(lines[i]));
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Gets the name of the property out the line read in from file
        /// </summary>
        /// <param name="line">The line.</param>
        /// <returns></returns>
        private string GetPropName(string line)
        {
            int start = line.IndexOf('<');
            int end = line.IndexOf('>');

            return line.Substring(start + 1, end - start - 1);
        }

        /// <summary>
        /// Gets a point from a line that was read in from a file
        /// </summary>
        /// <param name="line">The line.</param>
        /// <returns></returns>
        private PointF GetPoint(string line)
        {
            string[] nums = line.Trim().Split('\t');

            return new PointF(float.Parse(nums[0].Trim()), float.Parse(nums[1].Trim()));
        }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var material = new StringBuilder();

            material.AppendLine("  <BeginBlock>");
            material.AppendLine("    <BlockName> = \"" + Name + "\"");
            material.AppendLine("    <Mu_x> = " + RelPermeabilityHorz);
            material.AppendLine("    <Mu_y> = " + RelPermeabilityHorz);
            material.AppendLine("    <H_c> = " + MagCoercivity);
            material.AppendLine("    <H_cAngle> = 0");
            material.AppendLine("    <J_re> = " + SourceCurrentDensityReal);
            material.AppendLine("    <J_im> = " + SourceCurrentDensityImag);
            material.AppendLine("    <Sigma> = " + ElectricalConductivity);
            material.AppendLine("    <d_lam> = " + LamThickness);
            material.AppendLine("    <Phi_h> = " + HysteresisLagMax);
            material.AppendLine("    <Phi_hy> = " + HysteresisLagVert);
            material.AppendLine("    <Phi_hx> = " + HysteresisLagHorz);
            material.AppendLine("    <LamType> = " + Convert.ToInt32(LamStrand));
            material.AppendLine("    <LamFill> = " + LamFillFactor);
            material.AppendLine("    <NStrands> = " + NumStrands);
            material.AppendLine("    <WireD> = " + StrandDia);
            material.AppendLine("    <BHPoints> = " + BHPoints.Count);

            foreach (PointF bhPoint in BHPoints)
                material.AppendLine("      " + bhPoint.X + "\t" + bhPoint.Y);

            material.AppendLine("  <EndBlock>");
            return material.ToString();
        }
    }
}