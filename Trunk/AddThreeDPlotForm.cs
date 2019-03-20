using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace QuickMotorV2
{
    /// <summary>
    /// AddThreeDPlothForm
    /// 
    /// This Form allows the user to create a 3D graph of the
    /// data
    /// </summary>
    public partial class AddThreeDPlotForm : Form
    {        
        /// <summary>
        /// mGraph is the object that contains all the data 
        /// that defines the 3D graph.
        /// </summary>
        private readonly MyThreeDPlot _graph;

        /// <summary>
        /// AddThreeDGraphForm
        /// Constructor fills the combo boxes
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="matlab">The matlab.</param>
        public AddThreeDPlotForm(MyData data, MLApp.MLApp matlab)
        {
            InitializeComponent();
            _graph = new MyThreeDPlot(data, matlab);
            
            _cmbXData.Items.AddRange(data.ValidDataNames);
            _cmbZData.Items.AddRange(data.ValidDataNames);
            _cmbYData.Items.AddRange(data.ValidDataNames);

            _cmbXData.SelectedItem = data.XAxisData;

            _filterCount.SelectedIndex = 15;
            _twoDFilterCount.SelectedIndex = 15;
        }
        
        /// <summary>
        /// m2DFilterCount_SelectedItemChanged
        /// 
        /// Event fired when the number of 2D filters is changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void m2DFilterCount_SelectedItemChanged(object sender, EventArgs e)
        {
            if (_twoDFilterCount.SelectedItem.ToString() != "0")
                _rbtnInterpData.Checked = true;
        }

        /// <summary>
        /// mRBtnInterpData_Click
        /// 
        /// Event fired when the InterpData button is pressed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mRBtnInterpData_Click(object sender, EventArgs e)
        {
            if (_rbtnInterpData.Checked && _twoDFilterCount.SelectedItem.ToString() != "0")
            {
                MessageBox.Show(@"You must interpolate the data in order to do a 2D filter");
                return;
            }

            _rbtnInterpData.Checked = !_rbtnInterpData.Checked;
        }

        /// <summary>
        /// mRbtnManScale_Click
        /// 
        /// Event that fires when the enable manual scale button is pressed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mRbtnManScale_Changed(object sender, EventArgs e)
        {
            _txtMinScale.Enabled = _rbtnManScale.Checked;
            _txtMaxScale.Enabled = _rbtnManScale.Checked;
        }

        /// <summary>
        /// mRbtnAutoScale_Click
        /// 
        /// Event that firest when the enable auto scale button is pressed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mRbtnAutoScale_Changed(object sender, EventArgs e)
        {
            _txtMinScale.Enabled = _rbtnManScale.Checked;
            _txtMaxScale.Enabled = _rbtnManScale.Checked;

        }       

        /// <summary>
        /// _ContextMenu_ItemClicked 
        /// 
        /// Deletes the items in the list box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _ContextMenu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            List<object> items = _contourListBox.SelectedItems.Cast<object>().ToList();

            foreach (object item in items)
                _contourListBox.Items.Remove(item);
        }

        /// <summary>
        /// When you hit enter while in the add contour text box it will add the contour to the list
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mTxtContourAdd_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                _BtnContourAdd_Click(this, new EventArgs());
        }

        /// <summary>
        /// _BtnContourAdd_Click
        /// 
        /// Add a contour to the contour list box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _BtnContourAdd_Click(object sender, EventArgs e)
        {
            String contour = _txtContourAdd.Text.Trim();
            double temp;

            if (contour == String.Empty)
                return;

            if (Double.TryParse(contour, out temp))
            {
                contour = "[" + contour;
                contour = contour + "]";
            }

            _contourListBox.Items.Add(contour);
        }

        /// <summary>
        /// _GetContours
        /// 
        /// converts the contour list into a string for matlab
        /// </summary>
        /// <returns></returns>
        private String _GetContours()
        {
            String contours = "cat (2,";

            for (int i = 0; i < _contourListBox.Items.Count; i++)
            {
                contours += _contourListBox.Items[i];

                if (i != _contourListBox.Items.Count - 1)
                    contours += ",";
            }

            contours += ")";
            return contours;
        }
        
          /// <summary>
        /// _BtnView_Click
        /// 
        /// This handler is called when the view button is clicked
        /// it sets the graph objects filter, yAxis zAxis and then
        /// calls the graph objects graph function that uses matlab
        /// to graph the object.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _btnView_Click(object sender, EventArgs e)
        {
            try
            {
                _graph.ClearFilter();
                _graph.SetXAxis(_cmbXData.Text);
                _graph.SetYAxis(_cmbYData.Text);
                _graph.SetZAxis(_cmbZData.Text);
                _graph.SetType(_rbtnCtPlot.Checked ? Constants.GraphType.Contour : Constants.GraphType.Surface);
                _graph.SetContour(_GetContours());
                _graph.NumFilter = int.Parse(_filterCount.SelectedItem.ToString());
                _graph.Num2DFilters = int.Parse(_twoDFilterCount.SelectedItem.ToString());
                _graph.ManualContourLabels = _rbtnManualLabel.Checked;
                _graph.InterpData = !_rbtnInterpData.Checked ? 0 : _interpRefinement.Value;
                _graph.AutoScale = _rbtnAutoScale.Checked;

                if (_rbtnManScale.Checked)
                {
                    int temp;

                    if (!int.TryParse(_txtMinScale.Text, out temp))
                    {
                        return;
                    }

                    _graph.ColorScaleMin = temp;

                    if (!int.TryParse(_txtMaxScale.Text, out temp))
                    {
                        return;
                    }

                    _graph.ColorScaleMax = temp;
                }

                _graph.ContourLabels = _rbtnContourLabels.Checked;                

                _graph.Graph();
            }
            catch (ArgumentException exception)
            {

                MessageBox.Show(exception.Message, @"ERROR", MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void _rbtnCtPlot_CheckedChanged(object sender, EventArgs e)
        {
            mContourGroupBox.Enabled = _rbtnCtPlot.Checked;
        }
    }
}
