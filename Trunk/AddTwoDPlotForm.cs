using System;
using System.Text;
using System.Windows.Forms;
using Microsoft.Office.Interop.Word;
using MLApp;

namespace QuickMotorV2
{
    /// <summary>
    /// AddTwoDPlotForm
    /// 
    /// This form lets the user create a 2D graph of the
    /// data.
    /// </summary>
    public partial class AddTwoDPlotForm : Form
    {
        private readonly MyData _data;
        private readonly MLApp.MLApp _matalb;

        /// <summary>
        /// mGraph
        /// 
        /// Graph object that holds all the information to create a
        /// 2D graph.
        /// </summary>
        private readonly MyTwoDPlot _graph;

        /// <summary>
        /// mClose is a bool value that is used to indicate if the
        /// form should cancel the close event.  it is used
        /// by the OK button event handler and the form closing 
        /// event handler
        /// </summary>
        private bool _close;

        /// <summary>
        /// AddTwoDGraphForm
        /// Constructor - fills the combo boxes with the data name
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="matlab">The matlab.</param>
        public AddTwoDPlotForm(MyData data, MLApp.MLApp matlab)
        {            
            InitializeComponent();

            _data = data;
            _matalb = matlab;
            
            _close = true;

            if (!data.Is3D)
            {
                mCmbXOperator.Enabled = false;
                mCmbYOperator.Enabled = false;
            }
            else
                mCmbXOperator.SelectedItem = "Avg";

            mCmbXData.Items.AddRange(data.ValidDataNames);
            mCmbYData.Items.AddRange(data.ValidDataNames);

            _graph = new MyTwoDPlot(data, matlab);

            mCmbXData.SelectedItem = data.XAxisData;

            mCmbColor.SelectedItem = "blue";
            mCmbLineStyle.SelectedItem = "solid";
        }

        /// <summary>
        /// _BtnOK_Click
        /// 
        /// Event Handler is called when the OK button is selected,
        /// this handler fills the graph object and closes the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _BtnOK_Click(object sender, EventArgs e)
        {
            _close = true;

            if (mTwoDGraphDataGridView.RowCount == 0)
            {
                MessageBox.Show("Must add at least one graph", "ERROR", MessageBoxButtons.OK,
                              MessageBoxIcon.Error);

                _close = false;
            }
        }

        /// <summary>
        /// _BtnView_Click
        /// 
        /// Event Handler is called when the view button is pressed,
        /// this handler fills the graph object and calls it's graph function.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _BtnView_Click(object sender, EventArgs e)
        {
            if (mTwoDGraphDataGridView.RowCount == 0)
                MessageBox.Show("Must add at least one graph", "ERROR", MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            else
                _graph.Graph();
        }

        /// <summary>
        /// Handles the Click event of the mBtnAdd control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mBtnAdd_Click(object sender, EventArgs e)
        {
            mTwoDGraphDataGridView.Rows.Add(new DataGridViewRow());

            int rowCount = mTwoDGraphDataGridView.RowCount;
            var legend = new StringBuilder();

            mTwoDGraphDataGridView[0, rowCount - 1].Value = mCmbColor.Text;
            mTwoDGraphDataGridView[1, rowCount - 1].Value = mCmbLineStyle.Text;

            legend.Append(mCmbXOperator.Text);
            legend.Append(" ");
            legend.Append(mCmbXData.Text);
            legend.Append(" Vs ");
            legend.Append(mCmbYOperator.Text);
            legend.Append(" ");
            legend.Append(mCmbYData.Text);

            mTwoDGraphDataGridView[2, rowCount - 1].Value = legend.ToString();

            try
            {
                string color = mCmbColor.Text[0].ToString();
                string lineStyle = string.Empty;

                if (mCmbColor.Text == "black")
                    color = "k";

                switch (mCmbLineStyle.Text)
                {
                    case "solid":
                        lineStyle = "-";
                        break;
                       
                    case "dashed":
                        lineStyle = "--";
                        break;
                        
                    case "dotted":
                        lineStyle = ":";
                        break;
                        
                    case "dash-dot":
                        lineStyle = ".-";
                        break;
                }

                var graph = new MyTwoDGraph(_data, mCmbXData.Text, mCmbXOperator.Text, mCmbYData.Text, mCmbYOperator.Text, color, lineStyle, legend.ToString());
                mTwoDGraphDataGridView[graphDataGridViewColumn.Index, rowCount - 1].Value = graph;

                _graph.AddGraph(graph);

            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(exception.Message, "ERROR", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                mTwoDGraphDataGridView.Rows.RemoveAt(rowCount - 1);

                return;
            }
        }

        /// <summary>
        /// _AddThreeDGraphForm_FormClosing
        /// 
        /// If an exception occurs don't exit the form.  If the user presses the OK button and
        /// an Argument exception is throw then mClose is set to false, and the form.close event
        /// is canceled.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _AddTwoDGraphForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_close)
                e.Cancel = true;

            _close = true;
        }

        private void mTwoDGraphDataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            _graph.EditGraph(e.RowIndex, (Constants.TwoDGraphProperty) e.ColumnIndex,
                             mTwoDGraphDataGridView[e.ColumnIndex, e.RowIndex].Value.ToString());
        }

        private void _contextMenu_Click(object sender, EventArgs e)
        {
            int count = mTwoDGraphDataGridView.SelectedRows.Count;

            for (int i = count - 1; i >= 0; i--)
            {
                _graph.RemoveGraph((MyTwoDGraph)mTwoDGraphDataGridView.SelectedRows[i].Cells[graphDataGridViewColumn.Index].Value);
                mTwoDGraphDataGridView.Rows.Remove(mTwoDGraphDataGridView.SelectedRows[i]);
            }

        }
     }
}
