///*********************************************************************
/// ReportGenerator::AddValueForm()
/// 
/// Author - Michael Janes
/// 
/// Company - Dakota Power
/// 
/// Date: 1/19/10
///*********************************************************************

using System;
using System.Windows.Forms;

namespace QuickMotorV2
{
    /// <summary>
    /// TableViewForm
    /// 
    /// This form displays a MyTable in a DataGridView
    /// </summary>
    public partial class TableViewForm : Form
    {
        #region Constructor

        /// <summary>
        /// TableViewForm
        /// 
        /// Constructor for the form, this takes the
        /// MyTable table as a parameter and creates a shallow copy
        /// of the DataGridView table and displays it.
        /// </summary>
        /// <param name="table"></param>
        public TableViewForm(MyTable table)
        {
            InitializeComponent();

            mTable = new DataGridView();

            // create a new DataGridView based on the mTable.rows
            for (int i = 0; i < table.NumberOfColumns + 1; i++)
                mTable.Columns.Add(new DataGridViewTextBoxColumn());

            for (int i = 0; i < table.Rows.Count; i++)
            {
                mTable.Rows.Add(new DataGridViewRow());

                if (i == 0)
                    mTable[0, i].Value = table.RowNames[i];

                else
                    mTable[0, i].Value = table.Operators[i] + " " + table.RowNames[i];

                for (int j = 1; j < table.NumberOfColumns + 1; j++)
                {
                    mTable[j, i].Value = String.Format("{0:0.00}", table.Rows[i][j - 1]);
                }
            }

            mTable.AllowUserToAddRows = false;
            mTable.AllowUserToDeleteRows = false;

            for (int i = 0; i < mTable.Columns.Count; i++)
                mTable.Columns[i].ReadOnly = true;

            mTable.Dock = DockStyle.Fill;

            mTableLayoutPanel1.Controls.Add(mTable, 0, 0);
        }

        #endregion
    }
}
