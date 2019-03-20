using System;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class MaterialsForm : Form
    {
        /// <summary>
        /// Material 
        /// </summary>
        private readonly FemmMaterial _material;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaterialsForm"/> class.
        /// </summary>
        /// <param name="material">The material.</param>
        public MaterialsForm(FemmMaterial material)
        {
            InitializeComponent();
            _materialsUserControl.SetMaterial(material);

            _material = new FemmMaterial();
            _material.Index = material.Index;
        }

        /// <summary>
        /// Gets the material.
        /// </summary>
        public FemmMaterial Material
        {
            get { return _material; }
        }

        /// <summary>
        /// Handles the Click event of the _btnOk control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void BtnOkClick(object sender, EventArgs e)
        {
            if (_materialsUserControl.GetMaterial(_material))
            {
                DialogResult = DialogResult.OK;

                Close();
            }
        }

        /// <summary>
        /// Handles the Click event of the _btnCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void BtnCancelClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}