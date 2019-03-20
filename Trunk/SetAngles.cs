using System.Collections.Generic;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class SetAngles<T> : Form
    {
        /// <summary>
        /// List of objects that have angles
        /// </summary>
        private SymmetricFemmObjectShared<T> [] _objectList;

        public SetAngles()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Gets or sets the string id.
        /// </summary>
        /// <value>
        /// The string id.
        /// </value>
        public string StringId { get; set; }

        /// <summary>
        /// Gets or sets the angles.
        /// </summary>
        /// <value>
        /// The angles.
        /// </value>
        public List<Angle> Angles { get; set; } 

        /// <summary>
        /// Gets or sets the object list.
        /// </summary>
        /// <value>
        /// The object list.
        /// </value>
        public SymmetricFemmObjectShared<T> [] ObjectList
        {
            get { return _objectList; }

            set { _objectList = value;
                
                _angleDataGridView.Rows.Clear();

                for (var index = 0; index < _objectList.Length; index++)
                {
                    var row = new DataGridViewRow();
                    row.Cells.Add(new DataGridViewTextBoxCell());
                    row.Cells.Add(new DataGridViewTextBoxCell());

                    row.Cells[0].Value = StringId + " " + index;
                    row.Cells[1].Value = _objectList[index].CenterTheta.AngleInDegrees;

                    _angleDataGridView.Rows.Add(row);
                }
            }
        }

        /// <summary>
        /// Handles button ok click -- sets the angles list for the list of objects.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void BtnOkClick(object sender, System.EventArgs e)
        {
            Angles = new List<Angle>();

            for(var i = 0; i < _angleDataGridView.Rows.Count; i++)
                Angles.Add(new Angle {AngleInDegrees = float.Parse(_angleDataGridView[1, i].Value.ToString())});            

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Handles the Validating event of the _angleDataGridView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.ComponentModel.CancelEventArgs"/> instance containing the event data.</param>
        private void AngleDataGridViewValidating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            foreach (DataGridViewRow row in _angleDataGridView.Rows)
            {
                float temp;

                if (!float.TryParse(row.Cells[1].Value.ToString(), out temp))
                {
                    _errorProvider.SetError(_angleDataGridView, "Invalid Entry");
                    e.Cancel = true;
                    return;
                }
            }

            _errorProvider.SetError(_angleDataGridView, string.Empty);
        }

    }
}
