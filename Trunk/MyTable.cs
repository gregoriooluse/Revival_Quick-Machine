///*********************************************************************
/// ReportGenerator::ThreeDGraph()
/// 
/// Author - Michael Janes
/// 
/// Company - Dakota Power
/// 
/// Date: 1/19/10
///*********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Office.Interop.Word;

namespace QuickMotorV2
{
    /// <summary>
    /// MyTable
    /// 
    /// Data object that holds all the information need to create a
    /// table.  The columns of the table will always be runs of speed,
    /// where as the rows can be - max, min, or avg of any data in 
    /// _mData.validDataNames
    /// </summary>
    public class MyTable
    {
        #region Private Data

        /// <summary>
        /// mChecked is the check state in the Tables DataGridView
        /// </summary>
        private bool mChecked;

        /// <summary>
        /// Data object that holds all the data that was read in by the 
        /// base form
        /// </summary>
        private readonly MyData _mData;

        /// <summary>
        /// mRows is a list of rows, with each row being a
        /// list of doubles.
        /// </summary>
        private List<List<double>> mRows;

        /// <summary>
        /// mName is the name of the table.
        /// </summary>
        private string mName;
        
        /// <summary>
        /// mRowNames is the name of each row.  This list is the
        /// first column in the data.
        /// </summary>
        private List<string> mRowNames;

        /// <summary>
        /// mOperators is a list of operators that define how the
        /// data is parsed for each row.
        /// </summary>
        private List<string> mOperators;

        /// <summary>
        /// mNumberOfColumns is the value that the user enters in the
        /// AddTableForm - actual number of columns is mNumberOfColumns + 1
        /// </summary>
        private int mNumberOfColumns;

        /// <summary>
        /// mMaxIndex is the index of the value the user enters into the 
        /// AddTableForm, it is the index of last column of data.pr
        /// </summary>
        private int mMinIndex;

        /// <summary>
        /// mMinIndex is the index of the  value the user enters into the
        /// AddTableForm, it is the index of the first column of data.
        /// </summary>
        private int mMaxIndex;

        /// <summary>
        /// mSkip is the increment that is used while traveling from mMinIndex
        /// to mMaxIndex;
        /// </summary>
        private double mSkip;

        /// <summary>
        /// Location of this table in the list
        /// </summary>
        private int mListNumber;

        /// <summary>
        /// mMax value user enters in the AddTableForm
        /// </summary>
        private double mMax;

        /// <summary>
        /// mMin value user enters in the AddTableForm
        /// </summary>
        private double mMin;

        #endregion

        #region Public Proporties

        /// <summary>
        /// Checked
        /// Sets/Gets the checked state of this graph
        /// </summary>
        public bool Checked
        {
            set { mChecked = value; }
            get { return mChecked; }
        }

        /// <summary>
        /// DataTable
        /// 
        /// Gets a DataGridView of the table
        /// </summary>
        public DataGridView DataTable
        {
            get
            {
                DataGridView table = new DataGridView();

                for (int i = 0; i < mNumberOfColumns + 1; i++)
                    table.Columns.Add(new DataGridViewTextBoxColumn());

                for (int i = 0; i < mRows.Count; i++)
                {
                    table.Rows.Add(new DataGridViewRow());

                    if (i == 0)
                        table[0, i].Value = mRowNames[i];

                    else
                        table[0, i].Value = mOperators[i] + " " + mRowNames[i];

                    for (int j = 1; j < mNumberOfColumns + 1; j++)
                    {
                        table[j, i].Value = mRows[i][j - 1];
                    }
                }

                return table;
            }
        }

        /// <summary>
        /// Name
        /// Sets the name of the table
        /// </summary>
        public string Name
        {
            set { mName = value; }
        }

        /// <summary>
        /// RowNames
        /// 
        /// Gets the list of Row Names
        /// </summary>
        public List<string> RowNames
        {
            get { return mRowNames; }
        }

        /// <summary>
        /// Operators
        /// 
        /// Gets the list of Operators that define
        /// each row.
        /// </summary>
        public List<string> Operators
        {
            get { return mOperators; }
        }

        /// <summary>
        /// Rows
        /// 
        /// Gets the list of data rows
        /// </summary>
        public List<List<double>> Rows
        {
            get { return mRows; }
        }

        /// <summary>
        /// NumberOfColumns
        /// 
        /// Gets the number of columns, but if 
        /// RowNames is the first column this value
        /// should be + 1 to be the true count of columns
        /// </summary>
        public int NumberOfColumns
        {
            get { return mNumberOfColumns; }
        }

        /// <summary>
        /// ListNumber
        /// 
        /// Gets/Sets the location of this table in the list
        /// </summary>
        public int ListNumber
        {
            get { return mListNumber; }
            set { mListNumber = value; }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// MyTable
        /// 
        /// Default constructor
        /// </summary>
        /// <param name="data"></param>
        public MyTable(MyData data)
        {
            _mData = data;
            mRows = new List<List<double>>();
            mRowNames = new List<string>();
            mChecked = false;
        }

        /// <summary>
        /// MyTable
        /// 
        /// Constructor used for building a table from a saved text file.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="rowNames"></param>
        /// <param name="rowOperators"></param>
        /// <param name="minValue"></param>
        /// <param name="maxValue"></param>
        /// <param name="numberOfColumns"></param>
        /// <param name="name"></param>
        /// <param name="listNumber"></param>
        public MyTable (MyData data, string[] rowNames, 
            string [] rowOperators, string minValue, string maxValue, 
            string numberOfColumns, string name, string listNumber)
        {
            _mData = data;
            mRows = new List<List<double>>();
            mName = name;
            mChecked = false;

            if (!int.TryParse(listNumber, out mListNumber))
                throw new ArgumentException("Unable to parse ListNumber - " + listNumber);

            int numColumns;
            if (!int.TryParse(numberOfColumns, out numColumns))
                throw new ArgumentException("Unable to parse Number of Columns - " + numberOfColumns);

            double min;
            if (!double.TryParse(minValue, out min))
                throw new ArgumentException("Unable to parse Min Value - " + minValue);

            double max;
            if (!double.TryParse(maxValue, out max))
                throw new ArgumentException("Unable to parse Max Value - " + max);

            SetColumns(min, max, numColumns, rowNames[0]);

            for (int i = 1; i < rowNames.Count(); i++ )
                AddRow(rowNames[i], rowOperators[i]);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// SetColumns
        /// 
        /// This function sets the columns of the table.  
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <param name="numColumns"></param>
        /// <param name="dataName"></param>
        public void SetColumns (double min, double max, int numColumns, string dataName)
        {
            mMax = max;
            mMin = min;
            mNumberOfColumns = numColumns;

            mMinIndex = _mData.TestNumber.Count - 1;
            mMaxIndex = 0;

            double minMaxDifference = double.MaxValue;
            double minMinDifference = double.MaxValue;

            double[] tempVector = _mData.GetVector(dataName, "Avg");

            // if mMin or mMax <= 0 then they are set the extreme values
            // so if the user leave the Max and Min feilds blank then 
            // min and max will both be -1, and mMin and mMax will be
            // minSpeed and maxSpeed respectivly. 
            if (mMin < 0)
                mMin = tempVector[0];

            if (mMax <= 0)
                mMax = tempVector[tempVector.Count() - 1];

            // Loop trough the data to find the speed run that has an average speed
            // closest to the mMin and mMax
            for (int j = 0; j < tempVector.Count(); j++)
            {
                if (Math.Abs(tempVector[j] - mMin) < minMinDifference)
                {
                    minMinDifference = Math.Abs(tempVector[j] - mMin);
                    mMinIndex = j;
                }

                if (Math.Abs(tempVector[j] - mMax) < minMaxDifference)
                {
                    minMaxDifference = Math.Abs(tempVector[j] - mMax);
                    mMaxIndex = j;
                }
            }

            // If the data is ordered the other way (Fastest speed first - slowest speed lastt)
            // this swap will take care of it.
            if (mMinIndex > mMaxIndex )
            {
                int temp = mMinIndex;
                mMinIndex = mMaxIndex;
                mMaxIndex = temp;
            }

            // Calculate the number of indexes it takes to skip to get from mMinIndex to mMaxIndex
            // in numColumns iterations.
            mSkip = Math.Abs(mMaxIndex - mMinIndex) / ((double)numColumns - 1);

            // if mSkip is 0 then there is not enough data to output 'numCoumns' between the speeds 
            // mMax and mMin.
            if (mSkip < 1)
                throw new ArgumentException("Max number of columns = " + (mMaxIndex - mMinIndex + 1));
            
            mRows = new List<List<double>>();
            mRows.Add(new List<double>());

            // Fill the first row
            int i = mMinIndex;
            double tempI = i;

            for (int j = 0; j < mNumberOfColumns; j++ )
            {
                mRows[0].Add(tempVector[i]);
                tempI += mSkip;
                i = (int)tempI;
            }

            mRowNames = new List<string>();
            mRowNames.Add(dataName);

            mOperators = new List<string>();
            mOperators.Add("Avg");
        }

        /// <summary>
        /// AddRow
        /// 
        /// This function adds a row to the table.  The data
        /// depends on the <paramref name="dataName"/> (columnName of the data) and the 
        /// <paramref name="dataOperation"/> = Min, Max, or Avg.
        /// </summary>
        /// <param name="dataName"></param>
        /// <param name="dataOperation"></param>
        public void AddRow (string dataName, string dataOperation)
        {
            List<double> tempVector = _mData.GetVector(dataName, dataOperation).ToList();
            List<double> row = new List<double>();

            if (mRowNames.Count == 0)
                throw new ArgumentException("Please set the columns before adding a row.");

            int i = mMinIndex;
            double tempI = i;
            for (int j = 0; j < mNumberOfColumns; j++ )
            {
                row.Add(tempVector[i]);
                tempI += mSkip;
                i = (int) tempI;
            }

            mRows.Add(row);
            mRowNames.Add(dataName);
            mOperators.Add(dataOperation);
        }

        /// <summary>
        /// GetFileOutput
        /// 
        /// Function used to save this table object to a text file.
        /// </summary>
        /// <returns></returns>
        public StringBuilder GetFileOutput ()
        {
            StringBuilder fileOutput = new StringBuilder();

            for (int i = 0; i < mRowNames.Count; i++ )
            {
                fileOutput.Append(mRowNames[i]);

                if (i != mRowNames.Count - 1)
                    fileOutput.Append("$n$");
            }

            fileOutput.AppendLine();

            for (int i = 0; i < mOperators.Count; i++ )
            {
                fileOutput.Append(mOperators[i]);

                if (i != mOperators.Count - 1)
                    fileOutput.Append("$n$");
            }

            fileOutput.AppendLine();

            fileOutput.AppendLine(mMin.ToString());
            fileOutput.AppendLine(mMax.ToString());
            fileOutput.AppendLine(mNumberOfColumns.ToString());
            fileOutput.AppendLine(mName);
            fileOutput.AppendLine(mListNumber.ToString());

            return fileOutput;
        }

        /// <summary>
        /// _BuildDataTable
        /// 
        /// This function is used to create a table that comes from the mTables list.
        /// </summary>
        /// <param name="oDoc"></param>
        /// <param name="oWord"></param>
        public void BuildWordDataTable(_Document oDoc, _Application oWord)
        {
            if (!mChecked)
                return;

            object oEndOfDoc = "\\endofdoc"; /* \endofdoc is a predefined bookmark */
            object oMissing = Type.Missing;
            Range wrdRng = oDoc.Bookmarks.get_Item(ref oEndOfDoc).Range;
            int r, c;

            DataGridView table = DataTable;
            Table oTable = oDoc.Tables.Add(wrdRng, table.Rows.Count - 1, table.Columns.Count, ref oMissing,
                                           ref oMissing);
            oTable.Range.ParagraphFormat.SpaceAfter = 6;

            for (r = 0; r < table.Rows.Count - 1; r++)
                for (c = 0; c < table.Columns.Count; c++)
                {
                    oTable.Cell(r + 1, c + 1).Range.Text = String.Format("{0:0.00}", table[c, r].Value);
                }

            oTable.Borders[WdBorderType.wdBorderTop].Visible = true;
            oTable.Borders[WdBorderType.wdBorderBottom].Visible = true;
            oTable.Borders[WdBorderType.wdBorderLeft].Visible = true;
            oTable.Borders[WdBorderType.wdBorderRight].Visible = true;
            oTable.Borders[WdBorderType.wdBorderVertical].Visible = true;
            oTable.Borders[WdBorderType.wdBorderHorizontal].Visible = true;

            oTable.AutoFitBehavior(WdAutoFitBehavior.wdAutoFitContent);

            oTable.Range.Cut();

            Range tmpRange = oWord.ActiveDocument.Content;

            tmpRange.Find.Text = "/T" + mListNumber + "/T";

            tmpRange.Find.Replacement.Text = "^c";

            // Set the Find.Wrap property to continue (so it doesn't
            // prompt the user or stop when it hits the end of
            // the section)
            tmpRange.Find.Wrap = WdFindWrap.wdFindContinue;

            // Declare an object to pass as a parameter that sets
            // the Replace parameter to the "wdReplaceAll" enum
            object replaceAll = WdReplace.wdReplaceAll;


            // Execute the Find and Replace -- notice that the
            // 11th parameter is the "replaceAll" enum object
            tmpRange.Find.Execute(ref oMissing, ref oMissing, ref oMissing,
                                  ref oMissing, ref oMissing, ref oMissing, ref oMissing,
                                  ref oMissing, ref oMissing, ref oMissing, ref replaceAll,
                                  ref oMissing, ref oMissing, ref oMissing, ref oMissing);
        }

        #endregion

        #region Override Method

        /// <summary>
        /// ToString
        /// 
        /// return the name of the table
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return mName;
        }

        #endregion
    }
}
