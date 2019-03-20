using System;
using System.Drawing;
using System.Windows.Forms;
using QuickMotorV2.Properties;

namespace QuickMotorV2
{
    public partial class MaterialUserControl : UserControl
    {
        public MaterialUserControl()
        {
            InitializeComponent();

            _lblRelPermX.Text = Resources.MaterialUserControl_MaterialUserControl_Relative_μ_x;
            _lblRelPermY.Text = Resources.MaterialUserControl_MaterialUserControl_Relative_μ_y;

            _lblLagAngleX.Text = Resources.MaterialUserControl_MaterialUserControl_ϕ_x___deg;
            _lblLagAngleY.Text = Resources.MaterialUserControl_MaterialUserControl_ϕ_y___deg;

            _lblLagAngleMax.Text = Resources.MaterialUserControl_MaterialUserControl_ϕ_max___deg;

            _lblElectircalConductivity.Text = Resources.MaterialUserControl_MaterialUserControl_σ___MS_m;
        }

        public bool GetMaterial(FemmMaterial material)
        {
            material.Name = _txtName.Text;
            material.LamStrand = (FemmMatrialLamStrand) _cmbLamStrand.SelectedIndex;
            material.LinearBH = _rbtnLinearBH.Checked;

            try
            {
                material.ElectricalConductivity = ReadTxtBoxDouble(_txtElectricalConductivity,
                                                                   _lblElectircalConductivity.Text);
                material.HysteresisLagHorz = new Angle
                    {AngleInDegrees = ReadTxtBoxFloat(_txtLagAngleX, _lblLagAngleX.Text)};
                material.HysteresisLagVert = new Angle
                    {AngleInDegrees = ReadTxtBoxFloat(_txtLagAngleY, _lblLagAngleY.Text)};
                material.HysteresisLagMax = new Angle
                    {AngleInDegrees = ReadTxtBoxFloat(_txtLagAngleMax, _lblLagAngleMax.Text)};
                material.LamFillFactor = ReadTxtBoxDouble(_txtLamFill, _lblLamFillFactor.Text);
                material.LamThickness = ReadTxtBoxDouble(_txtLamThickness, _lblLamThickness.Text);
                material.MagCoercivity = ReadTxtBoxDouble(_txtCoercivity, _lblCoercivity.Text);
                material.NumStrands = ReadTxtBoxInt(_txtNumStrands, _lblNumStrands.Text);
                material.RelPermeabilityHorz = ReadTxtBoxDouble(_txtRelPerX, _lblRelPermX.Text);
                material.RelPermeabilityVert = ReadTxtBoxDouble(_txtRelPermY, _lblRelPermY.Text);
                material.SourceCurrentDensityImag = ReadTxtBoxDouble(_txtSourceCurrentDensityImag,
                                                                     _lblSourceCurrentImag.Text);
                material.SourceCurrentDensityReal = ReadTxtBoxDouble(_txtSourceCurrentDensityReal,
                                                                     _lblSourceCurrentImag.Text);
                material.StrandDia = ReadTxtBoxDouble(_txtStrandDia, _lblStrandDia.Text);
            }
            catch (ArgumentException)
            {
                return false;
            }

            foreach (DataGridViewRow row in _bHDataGridView.Rows)
            {
                if (row.Index == _bHDataGridView.Rows.Count - 1)
                    continue;

                float temp;
                var point = new PointF();

                try
                {
                    if (!float.TryParse(row.Cells[0].Value.ToString(), out temp))
                    {
                        MessageBox.Show("Invalid number as BH point");
                        return false;
                    }

                    point.X = temp;

                    if (!float.TryParse(row.Cells[1].Value.ToString(), out temp))
                    {
                        MessageBox.Show("Invalid number as BH point");
                        return false;
                    }
                }
                catch (NullReferenceException)
                {
                    MessageBox.Show("BH point is missing a value");
                    return false;
                }

                point.Y = temp;

                material.BHPoints.Add(point);
            }

            return true;
        }

        public void SetMaterial(FemmMaterial material)
        {
            _txtName.Text = material.Name;

            if (material.LinearBH)
                RbtnLinearBHClick(this, new EventArgs());

            else
                RbtnNonLinearBHClick(this, new EventArgs());

            _cmbLamStrand.SelectedIndex = Convert.ToInt32(material.LamStrand);
            _txtElectricalConductivity.Text = material.ElectricalConductivity.ToString();
            _txtLagAngleX.Text = material.HysteresisLagHorz.AngleInDegrees.ToString();
            _txtLagAngleY.Text = material.HysteresisLagVert.AngleInDegrees.ToString();
            _txtLagAngleMax.Text = material.HysteresisLagMax.AngleInDegrees.ToString();
            _txtLamFill.Text = material.LamFillFactor.ToString();
            _txtLamThickness.Text = material.LamThickness.ToString();
            _txtCoercivity.Text = material.MagCoercivity.ToString();
            _txtNumStrands.Text = material.NumStrands.ToString();
            _txtRelPerX.Text = material.RelPermeabilityHorz.ToString();
            _txtRelPermY.Text = material.RelPermeabilityVert.ToString();
            _txtSourceCurrentDensityImag.Text = material.SourceCurrentDensityImag.ToString();
            _txtSourceCurrentDensityReal.Text = material.SourceCurrentDensityReal.ToString();
            _txtStrandDia.Text = material.StrandDia.ToString();

            foreach (PointF point in material.BHPoints)
            {
                _bHDataGridView.Rows.Add();
                _bHDataGridView[0, _bHDataGridView.RowCount - 2].Value = point.X;
                _bHDataGridView[1, _bHDataGridView.RowCount - 2].Value = point.Y;
            }
        }

        /// <summary>
        /// Reads the TXT box.
        /// </summary>
        /// <param name="box">The box.</param>
        /// <returns></returns>
        private double ReadTxtBoxDouble(TextBox box, string name)
        {
            double temp;

            if (!double.TryParse(box.Text, out temp))
            {
                MessageBox.Show("Invalid number as " + name);
                throw new ArgumentException();
            }

            return temp;
        }


        /// <summary>
        /// Reads the TXT box.
        /// </summary>
        /// <param name="box">The box.</param>
        /// <returns></returns>
        private float ReadTxtBoxFloat(TextBox box, string name)
        {
            float temp;

            if (!float.TryParse(box.Text, out temp))
            {
                MessageBox.Show("Invalid number as " + name);
                throw new ArgumentException();
            }

            return temp;
        }


        /// <summary>
        /// Reads the TXT box.
        /// </summary>
        /// <param name="box">The box.</param>
        /// <returns></returns>
        private int ReadTxtBoxInt(TextBox box, string name)
        {
            int temp;

            if (!int.TryParse(box.Text, out temp))
            {
                MessageBox.Show("Invalid number as " + name);
                throw new ArgumentException();
            }

            return temp;
        }


        /// <summary>
        /// Handles the Click event of the _rbtnLinearBH control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void RbtnLinearBHClick(object sender, EventArgs e)
        {
            _linearGroupBox.Enabled = true;
            _nonlinearMaterialGroupBox.Enabled = false;

            _rbtnNonLinearBH.Checked = false;
            _rbtnLinearBH.Checked = true;
        }

        /// <summary>
        /// Handles the Click event of the _rbtnNonLinearBH control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void RbtnNonLinearBHClick(object sender, EventArgs e)
        {
            _linearGroupBox.Enabled = false;
            _nonlinearMaterialGroupBox.Enabled = true;

            _rbtnNonLinearBH.Checked = true;
            _rbtnLinearBH.Checked = false;
        }
    }
}