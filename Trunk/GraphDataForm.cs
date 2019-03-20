using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace QuickMotorV2
{
    /// <summary>
    /// GraphDataForm
    /// 
    /// Converts file\s into a file that can be read by the report
    /// generator.
    /// </summary>
    public partial class GraphDataForm : Form
    {
        
        /// <summary>
        /// Matlab application that is used to create the graph
        /// </summary>
        private readonly MLApp.MLApp _matlab;
        
        /// <summary>
        /// File passed into constructor
        /// </summary>
        private readonly string _file;

        /// <summary>
        /// True if the data has been combined and sorted / false otherwise
        /// </summary>
        private bool _combined;

        /// <summary>
        /// Real data - filtered and combined
        /// </summary>
        private List<List<double>> _data; 
        
        /// <summary>
        /// Column Index of the y axis
        /// </summary>
        private int _yIndex;

        /// <summary>
        /// Column Index of the x axis
        /// </summary>
        private int _xIndex;

        /// <summary>
        /// mDataIndex is a mapping of the index to the column name
        /// </summary>
        private Dictionary<string, int> _dataIndex;

        /// <summary>
        /// mDataName is a mapping form the Column name to the index
        /// </summary>
        private Dictionary<int, string> _dataName;

        /// <summary>
        /// Array of Column names
        /// </summary>
        private List<string> _columnNames;

        /// <summary>
        /// Name of the x axis
        /// </summary>
        private string _xAxisName;

        /// <summary>
        /// Initializes a new instance of the <see cref="GraphDataForm"/> class.
        /// </summary>
        /// <param name="file">The file.</param>
        public GraphDataForm(string file)
        {
            InitializeComponent();

            _data = new List<List<double>>();
            _combined = false;

            _dataIndex = new Dictionary<string, int>();
            _dataName = new Dictionary<int, string>();

            _xAxisName = string.Empty;

            _columnNames = null;
            
            _matlab = new MLApp.MLApp();

            _file = file;
        }

        /// <summary>
        /// ReadInDataLine
        /// 
        /// Reads in a line of data, and if that line is not
        /// null it returns it.  If the  data is null then 
        /// the function throws and ArgumentException
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>
        private static string _ReadInDataLine(StreamReader reader)
        {
            string line = reader.ReadLine();
            
            if (line == null)
                throw new ArgumentException("File has no readable data");

            return line;
        }

        /// <summary>
        /// Reads in the data file
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <exception cref="System.ArgumentException">
        /// File header is in a different order
        /// or
        /// File has invalid header - it's different from the rest of the files
        /// or
        /// Unable to parse file
        /// </exception>
        public void _ReadInDataFile(string filePath)
        {
            using (var fileReader = new StreamReader(filePath))
            {
                string line = _ReadInDataLine(fileReader);

                // Read to first non empty line
                while (line == string.Empty)
                    line = _ReadInDataLine(fileReader);
                
                // Split the line on tabs to get the column names
                string[] columnNames = line.Split(new[] {','});

                // Create mDataIndex, and mDataName dictionaries
                // and check to make sure that each file has
                // the correct column names
                for (int i = 0; i < columnNames.Count(); i++)
                {
                    // If the column name is not in the dictionaries either add
                    // it this is the first file processed or trow exception
                    // because the current file has a different header then
                    // the one being processed.
                    if (_dataIndex.Keys.Contains((columnNames[i]).Trim()) && _dataIndex[(columnNames[i]).Trim()] == i) continue;

                    if (_data.Count == 0)
                    {                        
                        _dataIndex.Add(columnNames[i].Trim(), i);
                        _dataName.Add(i, columnNames[i].Trim());
                    }

                    else if (_dataIndex[columnNames[i].Trim()] != i)
                        throw new ArgumentException("File header is in a different order");
                        
                    //Reset the data
                    else if (_combined && columnNames.Last() != "@Test Number")
                        mBtnRestart_Click(this, new EventArgs());              

                    else
                        throw new ArgumentException(
                            "File has invalid header - it's different from the rest of the files");
                }

                if (_columnNames == null)
                {
                    _columnNames = columnNames.ToList();

                    foreach (string value in _columnNames)
                    {
                        var column = new DataGridViewComboBoxColumn {HeaderText = value};
                        column.Items.Add("Avg");
                        column.Items.Add("Max");
                        column.Items.Add("Min");

                        _combineDataGridView.Columns.Add(column);
                    }

                    // Create a row
                    _combineDataGridView.Rows.Add(new DataGridViewRow());

                    // Set default values in row
                    for (int i = 0; i < _columnNames.Count(); i++)
                        _combineDataGridView[i, 0].Value = "Avg";

                    // Set the values in all drop down menus
                    _cmbXAxisData.Items.AddRange(_dataIndex.Keys.ToArray());
                    _cmbYAxisData.Items.AddRange(_dataIndex.Keys.ToArray());
                    _cmbColumn.Items.AddRange(_dataIndex.Keys.ToArray());
                    _cmbFilterOn.Items.AddRange(_dataIndex.Keys.ToArray());

                    // Set defaults for drop down menus
                    _cmbYAxisData.SelectedIndex = 0;
                    _cmbXAxisData.SelectedIndex = 0;
                    _cmbColumn.SelectedIndex = 0;
                    _cmbValue.SelectedIndex = 0;
                    _cmbFilterOn.SelectedIndex = 0;
                    _cmbGreatLess.SelectedIndex = 0;
                    _cmbIncDec.SelectedIndex = 0;

                    if (_columnNames.Last() == @"Test Number")
                        _combined = true;
                }

                // Read in data
                while (!fileReader.EndOfStream)
                {
                    line = _ReadInDataLine(fileReader);

                    if (line == string.Empty)
                        continue;

                    // Add a row to the data
                    _data.Add(new List<double>());

                    string[] strings = line.Split(new []{','});

                    // Add the string to the data;
                    for (int i = 0; i < strings.Count(); i++)
                    {
                        double element;

                        if (Double.TryParse(strings[i], out element))
                            _data.Last().Add(_rbtnAbsoluteValue.Checked ? Math.Abs(element) : element);

                        else if (strings[i] == "Inf" || strings[i] == "Nan")
                            _data.Last().Add(double.MaxValue);

                        else
                            throw new ArgumentException("Unable to parse file");
                    }
                }
            }
        }

        /// <summary>
        /// AddFolderClick
        /// Opens a Folder
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _BtnAddFolderClick(object sender, EventArgs e)
        {
            // Open Folder Dialog
            using (var dialog = new FolderBrowserDialog())
            {
                DialogResult result = dialog.ShowDialog();
                
                if (result == DialogResult.OK)
                {
                    string[] filePaths = Directory.GetFiles(dialog.SelectedPath);

                    foreach (string filePath in filePaths)
                    {
                        // Try to read in files
                        try
                        {
                            _ReadInDataFile(filePath);
                        }

                        catch (ArgumentException exp)
                        {
                            MessageBox.Show(exp.Message);
                            return;
                        }

                        // Add files to DataGridView
                        _dataFilesGridView.Rows.Add(new DataGridViewRow());
                        _dataFilesGridView[0, _dataFilesGridView.Rows.Count - 1].Value = filePath;
                    }             
                }
            }
        }

        /// <summary>
        /// Opens a single file
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _BtnAddFileClick(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    try
                    {
                        _ReadInDataFile(dialog.FileName);
                    }

                    catch (ArgumentException exp)
                    {
                        MessageBox.Show(exp.Message);
                        return;
                    }

                    _dataFilesGridView.Rows.Add(new DataGridViewRow());
                    _dataFilesGridView[0,_dataFilesGridView.Rows.Count - 1].Value = dialog.FileName;
                }
            }
        }

        /// <summary>
        /// Enables Drag/Drop
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DragEventArgs"/> instance containing the event data.</param>
        private void _FileDataGridViewDragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);

            foreach (string filePath in files)
            {
                try
                {
                    _ReadInDataFile(filePath);
                }

                catch (ArgumentException exp)
                {
                    MessageBox.Show(exp.Message);
                    return;
                }

                _dataFilesGridView.Rows.Add(new DataGridViewRow());
                _dataFilesGridView[0, _dataFilesGridView.Rows.Count - 1].Value = filePath;
            }
        }

        /// <summary>
        /// Handles the DragEnter event of the _FileDataGridView control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DragEventArgs"/> instance containing the event data.</param>
        private void _FileDataGridView_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop, false))
                e.Effect = DragDropEffects.All;
        }

        /// <summary>
        /// Clears error provider.
        /// </summary>
        private void _ClearErrorProvider()
        {
            mErrorProvider.SetError(_combineDataGridView, string.Empty);
            mErrorProvider.SetError(_cmbXAxisData, string.Empty);
            mErrorProvider.SetError(_cmbYAxisData, string.Empty);
            mErrorProvider.SetError(_txtXAxisInc, string.Empty);
            mErrorProvider.SetError(_txtYAxisInc, string.Empty);

        }

        /// <summary>
        /// Filters the data
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mBtnApplyFilter_Click(object sender, EventArgs e)
        {
            double value = 0;

            _ClearErrorProvider();

            if (_rbtnOnlyLessGreat.Checked && !double.TryParse(_txtValue.Text, out value))
            {
                mErrorProvider.SetIconAlignment(_txtValue, ErrorIconAlignment.MiddleLeft);
                mErrorProvider.SetError(_txtValue, "Error- Invalid value");
                return;
            }

            if (_rbtnOnlyIncDec.Checked)
                _FilterRowIncDec(_dataIndex[_cmbFilterOn.Text], _cmbIncDec.Text == @"Increasing");

            if (_rbtnOnlyLessGreat.Checked)
                _FilterRowsValues( _dataIndex[_cmbFilterOn.Text], value, _cmbGreatLess.Text);

            MessageBox.Show(@"File(s) Filtered");
        }

        /// <summary>
        /// filter rows values, based on inequalities.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="value">The value.</param>
        /// <param name="comp">The comp.</param>
        private void _FilterRowsValues(int index, double value, string comp)
        {
            var tempData = new List<List<double>>();

            foreach (List<double> row in _data)
            {
                switch (comp)
                {
                    case "<":
                        if (row[index] < value)
                            tempData.Add(row);
                        break;

                    case "<=":
                        if (row[index] <= value)
                            tempData.Add(row);
                        break;

                    case ">":
                        if (row[index] > value)
                            tempData.Add(row);
                        break;

                    case ">=":
                        if (row[index] >= value)
                            tempData.Add(row);
                        break;

                    case "=":
                        if (Math.Abs(row[index] - value) < Constants.EPSILON_DOUBLE)
                            tempData.Add(row);
                        break;
                }
            }

            _data = tempData;
        }

        /// <summary>
        /// Filter row on increasing or decreasing value for certain data column
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="inc">if set to <c>true</c> [inc].</param>
        private void _FilterRowIncDec(int index, bool inc)
        {
            var tempData = new List<List<double>>();
            int testNumber = 0;

            double prev = _data[0][index];

            foreach (List<double> row in _data)
            {
                if (_combined && (int)row.Last() != testNumber)
                {
                    testNumber = (int)(row.Last() + .5);
                    prev = row[index];
                }

                if (inc && prev <= row[index])
                {
                    prev = row[index];
                    tempData.Add(row);
                }

                else if (!inc && prev >= row[index])
                {
                    prev = row[index];
                    tempData.Add(row);
                }
            }

            _data = tempData;
        }

        /// <summary>
        /// Combine data.
        /// </summary>
        /// <param name="xInc">The executable inc.</param>
        /// <param name="yInc">The asynchronous inc.</param>
        /// <param name="xOffset">The executable offset.</param>
        /// <param name="yOffset">The asynchronous offset.</param>
        /// <returns></returns>
        private void _CombineData(double xInc, double yInc, double xOffset, double yOffset)
        {
            if (_columnNames.Last() == @"Test Number")
                _columnNames.RemoveAt(_columnNames.Count - 1);
            
            var dataRuns = new SortedDictionary<int, SortedDictionary<int, List<List<double>>>>();
            var runIndexes = new List<int>();

            // Combine all the data into a sorted dictionary that sorts the
            // key values pair by key
            foreach (List<double> row in _data)
            {
                var runIndex = (int) ((row[_xIndex] + xOffset)/xInc);
                int innerIndex;

                // ReSharper disable once CompareOfFloatsByEqualityOperator
                if (yInc == 0)
                    innerIndex = 0;
                else
                    innerIndex = (int) ((row[_yIndex] + yOffset)/yInc);

                if (!dataRuns.ContainsKey(runIndex))
                    dataRuns.Add(runIndex, new SortedDictionary<int, List<List<double>>>());

                if (!dataRuns[runIndex].ContainsKey(innerIndex))
                    dataRuns[runIndex].Add(innerIndex, new List<List<double>>());

                dataRuns[runIndex][innerIndex].Add(row);
                runIndexes.Add(runIndex);
            }

            var combinedData = new List<List<double>>();

            // Extract data from the dictionaries, and combine the data when there is overlap
            int i = 1;
            foreach (KeyValuePair<int, SortedDictionary<int, List<List<double>>>> run in dataRuns)
            {
                foreach (KeyValuePair<int, List<List<double>>> rows in run.Value)
                {
                    // combine overlapping data
                    combinedData.Add(_CombineRow(rows.Value));

                    // Set Test Number
                    combinedData.Last().Add(i);
                }
                i++;
            }

            _data = combinedData;
            _combined = true;
        }

        /// <summary>
        /// Combine Row
        /// Combines a 2d list into a 1d list as specified by the choose row groupbox or combine row datagridview
        /// </summary>
        /// <param name="rows">The rows.</param>
        /// <returns></returns>
        private List<double> _CombineRow(List<List<double>> rows)
        {
            var combinedRow = new List<double>();

            // find a specific row in the data and return that
            if (_rbtnChooseRow.Checked)
            {
                int columnIndex = _dataIndex[_cmbColumn.Text];

                if (_cmbValue.Text == @"Max")
                {
                    double max = _FindMax(rows, columnIndex);
                    return _FindRow(rows, columnIndex, max );
                }

                if (_cmbValue.Text == @"Avg")
                {
                    double avg = _FindAvg(rows, columnIndex);
                    return _FindRow(rows, columnIndex, avg);
                }

                if (_cmbValue.Text == @"Min")
                {
                    double min = _FindMin(rows, columnIndex);
                    return _FindRow(rows, columnIndex, min);
                }

                double value = double.Parse(_cmbValue.Text);
                return _FindRow(rows, columnIndex, value);
            }

            // Find the avg/max/min of each column and return that
            for (int i = 0; i < rows[0].Count; i++)
            {
                if (_combineDataGridView[i, 0].Value.ToString() == "Avg")
                    combinedRow.Add(_FindAvg(rows, i));

                else if (_combineDataGridView[i, 0].Value.ToString() == "Max")
                    combinedRow.Add(_FindMax(rows, i));

                else if (_combineDataGridView[i, 0].Value.ToString() == "Min")
                    combinedRow.Add(_FindMin(rows, i));
            }

            return combinedRow;
        }

        /// <summary>
        /// Find the average of a column
        /// </summary>
        /// <param name="rows">The rows.</param>
        /// <param name="columnIndex">Index of the column.</param>
        /// <returns></returns>
        private double _FindAvg(List<List<double>> rows, int columnIndex)
        {
            return rows.Sum(row => row[columnIndex]) / rows.Count;
        }


        /// <summary>
        /// Find the max of a column
        /// </summary>
        /// <param name="rows">The rows.</param>
        /// <param name="columnIndex">Index of the column.</param>
        /// <returns></returns>
        private double _FindMax(IEnumerable<List<double>> rows, int columnIndex)
        {
            return rows.Select(row => row[columnIndex]).Concat(new[] {double.MinValue}).Max();
        }

        /// <summary>
        /// Find the min of a column
        /// </summary>
        /// <param name="rows">The rows.</param>
        /// <param name="columnIndex">Index of the column.</param>
        /// <returns></returns>
        private double _FindMin(IEnumerable<List<double>> rows, int columnIndex)
        {
            return rows.Select(row => row[columnIndex]).Concat(new[] {double.MaxValue}).Min();
        }

        /// <summary>
        /// Returns the row that has a value at index 'columnIndex' that is
        /// closest to 'value'
        /// </summary>
        /// <param name="rows"></param>
        /// <param name="columnIndex"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private List<double> _FindRow(List<List<double>> rows, int columnIndex, double value)
        {
            double diff = double.MaxValue;
            int rowIndex = 0;

            for (int i = 0; i < rows.Count; i++ )
            {
                if (Math.Abs(Math.Abs(rows[i][columnIndex]) - Math.Abs(value)) < diff)
                {
                    diff = Math.Abs(Math.Abs(rows[i][columnIndex]) - Math.Abs(value));
                    rowIndex = i;
                }
            }

            var temp = new List<double>();

            for (int i = 0; i < rows[rowIndex].Count; i++)
                temp.Add(rows[rowIndex][i]);
    
            return temp;
        }

        /// <summary>
        /// Handles the Click event of the mRBtnChooseRow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mRBtnChooseRow_Click(object sender, EventArgs e)
        {
            _rbtnChooseRow.Checked = true;
            _rbtnCombineRow.Checked = false;
            _combineRowGroupBox.Enabled = false;
            _chooseTableLayout.Enabled = true;
        }

        /// <summary>
        /// Handles the Click event of the mRBtnCombineRow control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mRBtnCombineRow_Click(object sender, EventArgs e)
        {
            _rbtnChooseRow.Checked = false;
            _rbtnCombineRow.Checked = true;
            _combineRowGroupBox.Enabled = true;
            _chooseTableLayout.Enabled = false;
        }

        /// <summary>
        /// Write the data
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mWriteData_Click(object sender, EventArgs e)
        {
            using (var saveFile = new SaveFileDialog())
            {
                saveFile.InitialDirectory = Path.GetDirectoryName(_file);
                saveFile.FileName = Path.GetFileNameWithoutExtension(_file) + "_Converted" + Path.GetExtension(_file);

                    DialogResult result = saveFile.ShowDialog();

                if (result == DialogResult.OK)
                    WriteFile(saveFile.FileName);
            }

            MessageBox.Show(@"Data Written");
        }

        /// <summary>
        /// Writes the file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        private void WriteFile(string fileName)
        {
            using (var fileWriter = new StreamWriter(fileName))
                    {
                        // Write the column names
                        foreach (string column in _columnNames)
                            fileWriter.Write(column + ", ");

                        fileWriter.WriteLine();

                        // Write the data
                        foreach (List<double> row in _data)
                        {
                            var temp = new StringBuilder();

                            foreach (double point in row)
                                temp.Append(point + ", ");

                            fileWriter.WriteLine(temp.ToString().Trim());
                        }
                    }
        }

        /// <summary>
        /// Handles the Click event of the mRBtnAbsoluteValue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mRBtnAbsoluteValue_Click(object sender, EventArgs e)
        {
            _rbtnAbsoluteValue.Checked = !_rbtnAbsoluteValue.Checked;
        }

        /// <summary>
        /// Handles the Click event of the mBtnClose control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mBtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Handles the Click event of the mBtnRestart control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void mBtnRestart_Click(object sender, EventArgs e)
        {
            _dataIndex = new Dictionary<string, int>();
            _dataName = new Dictionary<int, string>();
            _columnNames = null;
            _combined = false;
            _combineDataGridView.Rows.Clear();
            _combineDataGridView.Columns.Clear();

            _data = new List<List<double>>();

            foreach (DataGridViewRow row in _dataFilesGridView.Rows)
            {
                try
                {
                    _ReadInDataFile(row.Cells[0].Value.ToString());
                }
                catch (ArgumentException exp)
                {
                    MessageBox.Show(@"Error reading file - " + row.Cells[0].Value + @": " + exp.Message);
                    return;
                }
            }

            MessageBox.Show(@"Data Reset");
        }

        /// <summary>
        /// Write temporary file -- to be exported to EXCEL.
        /// </summary>
        private void _WriteTempFile()
        {
            if (File.Exists(Constants.TEMP_EXCEL))
                File.Delete(Constants.TEMP_EXCEL);

            WriteFile(Constants.TEMP_EXCEL);
        }


        /// <summary>
        /// Handles the Click event of the mBtnExportFilt control.
        /// </summary>
        /// <param name="ender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        private void mBtnExportFilt_Click(object ender, EventArgs e)
        {
            if (_data.Count == 0)
                return;
                        
            Cursor = Cursors.WaitCursor;
            
            _WriteTempFile();

            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel._Workbook workBook = app.Workbooks.Add(Type.Missing);

            //workBook.Sheets[2].Delete();
            //workBook.Sheets[1].Delete();

            var newSheet = (Microsoft.Office.Interop.Excel.Worksheet)workBook.ActiveSheet;
            _AddQueryTable(newSheet);
            newSheet.Name = "Filtered Data";

            app.Visible = true;

            Cursor = Cursors.Default;

        }

        /// <summary>
        /// Add query table.
        /// </summary>
        /// <param name="workSheet">The work sheet.</param>
        private void _AddQueryTable(Microsoft.Office.Interop.Excel.Worksheet workSheet)
        {
            Microsoft.Office.Interop.Excel.Range a1 = workSheet.Range["A1", "A1"];
            Microsoft.Office.Interop.Excel.QueryTable queryTable =
                workSheet.QueryTables.Add("TEXT;" + Constants.TEMP_EXCEL, a1, Type.Missing);

            queryTable.Name = _dataFilesGridView[0, 0].Value.ToString();
            queryTable.FieldNames = true;
            queryTable.RowNumbers = false;
            queryTable.FillAdjacentFormulas = false;
            queryTable.PreserveFormatting = true;
            queryTable.RefreshOnFileOpen = false;
            queryTable.RefreshStyle = Microsoft.Office.Interop.Excel.XlCellInsertionMode.xlInsertDeleteCells;
            queryTable.SavePassword = false;
            queryTable.SaveData = false;
            queryTable.AdjustColumnWidth = true;
            queryTable.RefreshPeriod = 0;
            queryTable.TextFilePromptOnRefresh = false;
            queryTable.TextFilePlatform = 437;
            queryTable.TextFileStartRow = 1;
            queryTable.TextFileParseType = Microsoft.Office.Interop.Excel.XlTextParsingType.xlDelimited;
            queryTable.TextFileTextQualifier = Microsoft.Office.Interop.Excel.XlTextQualifier.xlTextQualifierDoubleQuote;
            queryTable.TextFileConsecutiveDelimiter = false;
            queryTable.TextFileTabDelimiter = true;
            queryTable.TextFileCommaDelimiter = true;
            queryTable.TextFileSpaceDelimiter = false;
            queryTable.TextFileSemicolonDelimiter = false;          

            queryTable.Refresh(true);
        }

        /// <summary>
        /// Handles the Load event of the FileConverterForm control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void FileConverterForm_Load(object sender, EventArgs e)
        {
            try
            {
                _ReadInDataFile(_file);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }

            _dataFilesGridView.Rows.Add(new DataGridViewRow());
            _dataFilesGridView[0, _dataFilesGridView.Rows.Count - 1].Value = _file;

        }

        /// <summary>
        /// Handles the Click event of the _btnCombineSort control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void _btnCombineSort_Click(object sender, EventArgs e)
        {
            double xOffset;
            double yOffset;
            double xInc;
            double yInc;
            double temp;

            // Parse the user set data, and find errors
            if (!double.TryParse(_txtXAxisInc.Text, out xInc))
            {
                mErrorProvider.SetIconAlignment(_txtXAxisInc, ErrorIconAlignment.MiddleLeft);
                mErrorProvider.SetError(_txtXAxisInc, "Error- Invalid Number");
                return;
            }

            if (_txtYAxisInc.Text == string.Empty)
                yInc = 0;
         

            else if (!double.TryParse(_txtYAxisInc.Text, out yInc))
            {
                mErrorProvider.SetIconAlignment(_txtYAxisInc, ErrorIconAlignment.MiddleLeft);
                mErrorProvider.SetError(_txtYAxisInc, "Error- Invalid Number");
                return;
            }

            if (!double.TryParse(_txtXOffset.Text, out xOffset))
            {
                mErrorProvider.SetIconAlignment(_txtXOffset, ErrorIconAlignment.MiddleLeft);
                mErrorProvider.SetError(_txtXOffset, "Error- Invalid value");
                return;
            }

            if (!double.TryParse(_txtYOffset.Text, out yOffset))
            {
                mErrorProvider.SetIconAlignment(_txtYOffset, ErrorIconAlignment.MiddleLeft);
                mErrorProvider.SetError(_txtYOffset, "Error- Invalid value");
                return;
            }

            if (_rbtnChooseRow.Checked && (_cmbValue.Text != @"Max" && _cmbValue.Text != @"Min" && _cmbValue.Text != @"Avg" && !double.TryParse(_cmbValue.Text, out temp)))
            {
                mErrorProvider.SetIconAlignment(_cmbXAxisData, ErrorIconAlignment.MiddleLeft);
                mErrorProvider.SetError(_cmbValue, "Error- Invalid value");
                return;
            }

            _ClearErrorProvider();
            
            _xIndex = _dataIndex[_cmbXAxisData.Text];
            _yIndex= _dataIndex[_cmbYAxisData.Text];

            _CombineData(xInc, yInc, xOffset, yOffset);
            _combined = true;

            _xAxisName = _cmbXAxisData.Text;

            if (!_columnNames.Contains(@"Test Number"))
                _columnNames.Add(@"Test Number");

            MessageBox.Show(@"Combine and Sort Finished");
        }

        /// <summary>
        /// Handles the Click event of the _rbtnOnlyIncDec control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _rbtnOnlyIncDec_Click(object sender, EventArgs e)
        {
            _rbtnOnlyIncDec.Checked = !_rbtnOnlyIncDec.Checked;
        }

        /// <summary>
        /// Handles the Click event of the _rbtnOnlyLessGreat control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _rbtnOnlyLessGreat_Click(object sender, EventArgs e)
        {
            _rbtnOnlyLessGreat.Checked = !_rbtnOnlyLessGreat.Checked;
        }

        /// <summary>
        /// Handles the Click event of the _btn2DPlot control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _btn2DPlot_Click(object sender, EventArgs e)
        {
            var data = new MyData(_columnNames.ToArray(), _data, _combined, _xAxisName);

            using (var form = new AddTwoDPlotForm(data, _matlab))
            {
                form.ShowDialog();
            }
        }

        /// <summary>
        /// Handles the Click event of the _btn3DPlot control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _btn3DPlot_Click(object sender, EventArgs e)
        {
            if (!_combined)
            {
                MessageBox.Show(@"Improper format, try combining and sorting the data");
                return;
            }

            var data = new MyData(_columnNames.ToArray(), _data, true, _xAxisName);

            using (var form = new AddThreeDPlotForm(data, _matlab))
            {
                form.ShowDialog();
            }
        }

        /// <summary>
        /// Handles the Click event of the _btnFindValue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _btnFindValue_Click(object sender, EventArgs e)
        {            
            var data = new MyData(_columnNames.ToArray(), _data, _combined, _xAxisName);

            using (var form = new AddValueForm(data))
                form.ShowDialog();
        }
    }
}
