using System.Collections.Generic;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class FEAInput : UserControl
    {
        public FEAInput()
        {
            InitializeComponent();
            _txtMesh.Text = "-1";
        }

        /// <summary>
        /// Sets the index of the selected.
        /// </summary>
        /// <value>
        /// The index of the selected.
        /// </value>
        public int SelectedIndex
        {
            set
            {
                if (value <= _cmbMaterial.Items.Count)
                    _cmbMaterial.SelectedIndex = -1;
                else
                    _cmbMaterial.SelectedIndex = value;
            }
            get { return _cmbMaterial.SelectedIndex; }
        }

        public string SelectedItem
        {
            set { _cmbMaterial.SelectedItem = value.Trim(); }
            get
            {
                if (_cmbMaterial.SelectedItem == null)
                    return string.Empty;

                return _cmbMaterial.SelectedItem.ToString();
            }
        }

        public double Mesh
        {
            get { return double.Parse(_txtMesh.Text); }
            set { _txtMesh.Text = value.ToString(); }
        }

        /// <summary>
        /// Sets the material.
        /// </summary>
        /// <param name="materials">The materials.</param>
        public void SetMaterial(List<FemmMaterial> materials)
        {
            int index = _cmbMaterial.SelectedIndex;

            _cmbMaterial.Items.Clear();

            foreach (FemmMaterial femmMaterial in materials)
                _cmbMaterial.Items.Add(femmMaterial.Name);

            if (materials.Count == 0)
                return;

            if (index >= materials.Count)
                return;

            _cmbMaterial.SelectedIndex = index;
        }

        /// <summary>
        /// Gets the data.
        /// </summary>
        /// <param name="mesh">The mesh.</param>
        /// <param name="materialIndex">Index of the material.</param>
        /// <returns></returns>
        public bool GetData(out double mesh, out int materialIndex)
        {
            materialIndex = 0;

            if (!double.TryParse(_txtMesh.Text, out mesh))
                return false;

            materialIndex = _cmbMaterial.SelectedIndex;

            return true;
        }
    }
}