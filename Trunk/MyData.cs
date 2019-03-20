using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace QuickMotorV2
{
    /// <summary>
    /// Data
    /// 
    /// This object parses the data file, and provides vectors and matrices of
    /// the data.
    /// </summary>
    public class MyData
    {
        #region Private Data

        private readonly string[] _header;

        /// <summary>
        /// mTestNumber is a list of test numbers - which represent each speed run
        /// for each speed run there will be a number of data points this list holds
        /// the count of points for each speed run
        /// </summary>
        private List<int> _testNumber;

        /// <summary>
        /// mDataIndex is a mapping of the index to the column name
        /// </summary>
        private readonly Dictionary<string, int> _dataIndex;

        /// <summary>
        /// mDataName is a mapping form the Column name to the index
        /// </summary>
        private readonly Dictionary<int, string> _dataName;

        /// <summary>
        /// mData 2D list of data, only doubles and the time are parsed in to this
        /// list.
        /// </summary>
        private List<List<double>> _data;
        
        /// <summary>
        /// mMaxSpeedSize is the size of the longest speed run
        /// </summary>
        private int _maxSpeedSize;
        

        #endregion

        #region Public Properties
        
        public string XAxisData { get; set; }

        /// <summary>
        /// TestNumber
        /// Gets the list of test numbers
        /// </summary>
        public List<int> TestNumber
        {
            get { return _testNumber; }
        }

        /// <summary>
        /// NumberRows
        /// Gets the number of rows
        /// </summary>
        public int NumberRows
        {
            get { return _testNumber.Count; }
        }

        /// <summary>
        /// NumberColumns
        /// Gets the number of Columns
        /// </summary>
        public int NumberColumns
        {
            get { return _maxSpeedSize; }
        }

        /// <summary>
        /// ValidDataNames
        /// Gets a List of valid data names
        /// </summary>
        public string[] ValidDataNames
        {
            get
            {
                var vNames = new string[_header.Length - 1];

                for (int i = 0; i < _header.Length - 1; i++)
                    vNames[i] = _header[i];

                return vNames;
            }
        }

        public bool Is3D { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Data
        /// Constructor takes a fileName, and parses it.
        /// </summary>
        /// <param name="columnNames">The column names.</param>
        /// <param name="data">The data.</param>
        /// <param name="is3D">if set to <c>true</c> [is3 command].</param>
        /// <param name="xAxisData">The executable axis data.</param>
        public MyData(string[] columnNames, List<List<double>> data, bool is3D, string xAxisData)
        {
            SetData(data);
            _header = columnNames;

            Is3D = is3D;
            XAxisData = xAxisData;

            _dataIndex = new Dictionary<string, int>();
            _dataName = new Dictionary<int, string>();

            _SetIndexes();

            if(Is3D)
                _FillTestNum();
        }

        /// <summary>
        /// Sets the data.
        /// </summary>
        /// <param name="data">The data.</param>
        private void SetData(List<List<double>> data)
        {
            _data = new List<List<double>>();
            
            for (int i = 0; i < data[0].Count; i++)
            {
                var row = data.Select(t => t[i]).ToList();
                _data.Add(row);
            }
        }

        /// <summary>
        /// Set indexes.
        /// </summary>
        private void _SetIndexes()
        {
            for (int i = 0; i < _header.Length; i++)
            {
                _dataIndex[_header[i]] = i;
                _dataName[i] = _header[i];
            }
        }
                                
        /// <summary>
        /// _FillTestNum
        /// 
        /// Fill the list of speed numbers 
        /// </summary>
        private void _FillTestNum()
        {
            _testNumber = new List<int>();
            int testNumberIndex = _dataIndex[@"Test Number"];
            int count = 0;
            int j = 0;

            _maxSpeedSize = 0;
            while (j < _data[testNumberIndex].Count)
            {
                var testNumber = (int)(_data[testNumberIndex][j] + .5);

                while (j < _data[testNumberIndex].Count && (int)(_data[testNumberIndex][j] + .5) == testNumber)
                {
                    count++;
                    j++;
                }

                if (count > _maxSpeedSize)
                    _maxSpeedSize = count;

                _testNumber.Add(count);
                count = 0;
            }
        }

        /// <summary>
        /// _FindAvg
        /// 
        /// Finds the avg of an array from the starting index to the end index
        /// </summary>
        /// <param name="data"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        private static double _FindAvg(double[] data, int start, int end)
        {
            double sum = 0;
            double diff = double.MaxValue;
            double avgReturn = data[0];
           
            try
            {
                for (int i = start; i < end; i++)
                    sum += data[i];
            }
            catch (IndexOutOfRangeException)
            {
                return double.NaN;
            }

            double avg = sum/(end - start);

            for (int i = 0; i < data.Count(); i++)
            {
                if (Math.Abs(data[i] - avg) < diff)
                {
                    avgReturn = data[i];
                    diff = Math.Abs(data[i] - avg);
                }
            }

            return avgReturn;
        }

        /// <summary>
        /// _FindMax
        /// 
        /// Finds the max of an array from the starting index to the end index
        /// </summary>
        /// <param name="data"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        private static double _FindMax(double[] data, int start, int end)
        {
            double max = double.MinValue;

            try
            {
                for (int i = start; i < end; i++)
                    if (data[i] > max)
                        max = data[i];
            }
            catch (IndexOutOfRangeException)
            {
                if (Math.Abs(max - double.MinValue) < Constants.EPSILON_DOUBLE)
                    return double.NaN;

                return max;
            }

            return max;
        }

        /// <summary> 
        /// _FindMin
        /// 
        /// Finds the Min of an array from the starting index to the end index
        /// </summary>
        /// <param name="data"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        private static double _FindMin(double[] data, int start, int end)
        {
            double min = double.MaxValue;

            try
            {
                for (int i = start; i < end; i++)
                    if (data[i] < min)
                        min = data[i];

            }
            catch (IndexOutOfRangeException)
            {
                if (Math.Abs(min - double.MaxValue) < Constants.EPSILON_DOUBLE)
                    return double.NaN;

                return min;
            }

            return min;
        }

        /// <summary>
        /// _Filter
        /// 
        /// This function determines if a data points meets the filtering criteria
        /// </summary>
        /// <param name="currIndex"></param>
        /// <param name="prevValue"></param>
        /// <param name="filterIncreasing"></param>
        /// <param name="filterOn"></param>
        /// <param name="filterSize"></param>
        /// <param name="filterSizeNum"></param>
        /// <returns></returns>
        private bool _Filter(int currIndex, double prevValue, int filterIncreasing,
            string filterOn, int filterSize, double filterSizeNum)
        {
            switch (filterIncreasing)
            {
                case 1:

                    if (prevValue > _data[_dataIndex[filterOn]][currIndex])
                        return false;
                    break;

                case 2:

                    if (prevValue < _data[_dataIndex[filterOn]][currIndex])
                        return false;
                    break;
            }

            switch (filterSize)
            {
                case 1:
                    if (_data[_dataIndex[filterOn]][currIndex] >= filterSizeNum)
                        return false;
                    break;

                case 2:
                    if (_data[_dataIndex[filterOn]][currIndex] > filterSizeNum)
                        return false;
                    break;

                case 3:
                    if (_data[_dataIndex[filterOn]][currIndex] <= filterSizeNum)
                        return false;
                    break;

                case 4:
                    if (_data[_dataIndex[filterOn]][currIndex] < filterSizeNum)
                        return false;
                    break;

                case 5:
                    if (Math.Abs(_data[_dataIndex[filterOn]][currIndex] - filterSizeNum) > Constants.EPSILON_DOUBLE)
                        return false;
                    break;
            }

            return true;
        }

        #endregion

        #region Public Methods

        public double GetValue2D(string filterData, string filterOpp, string ouputName)
        {
            if (Is3D)
                throw new ArgumentException("Data needs to be in 2D form before calling GetValue2D");

            double[] vec = GetVector(filterData, string.Empty);
            double result;

            if (filterOpp == "Avg")
                result = _FindAvg(vec, 0, vec.Length);

            else if (filterOpp == "Min")
                result = _FindMin(vec, 0, vec.Length);

            else
                result = _FindMax(vec, 0, vec.Length);

            double min = Double.MaxValue;
            int index = 0;

            for (int i = 0; i < vec.Length; i++)
            {
                if (Math.Abs(vec[i] - result) < min)
                {
                    index = i;
                    min = Math.Abs(vec[i] - result);
                }
            }

            double[] resVec = GetVector(ouputName, string.Empty);

            return resVec[index];
        }
                
        /// <summary>
        /// GetVector
        /// 
        /// This function returns a vector of data points with an opp = Min, Max, Avg.
        /// The operations are used to pick the points out of each speed run.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="opp"></param>
        /// <returns></returns>
        public double[] GetVector(string name, string opp)
        {
            if (!_dataIndex.Keys.Contains(name))
                throw new ArgumentException("Invalid Data Name - " + name);

            if (!Is3D)
                return _data[_dataIndex[name]].ToArray();

            var vector = new List<double>();            
            int start = 0;
            
            foreach (int t in _testNumber)
            {
                if (opp == "Avg")
                    vector.Add(_FindAvg(_data[_dataIndex[name]].ToArray(), start, start + t));

                else if (opp == "Max")
                    vector.Add(_FindMax(_data[_dataIndex[name]].ToArray(), start, start + t));

                else if (opp == "Min")
                    vector.Add(_FindMin(_data[_dataIndex[name]].ToArray(), start, start + t));

                else
                    throw new ArgumentException("Invalid operation - " + opp);

                start += t;
            }

            return vector.ToArray();
        }

        /// <summary>
        /// FillSecondArray
        /// 
        /// Creates an array that is filled with the data at the same index as the first array.
        /// That is, both the first and second array will contain one value for each speed run,
        /// and the second array will be filled with the data in the same row as the first array data,
        /// but at column secondName.
        /// </summary>
        /// <param name="firstArray"></param>
        /// <param name="firstName"></param>
        /// <param name="secondName"></param>
        /// <returns></returns>
        public double[] FillSecondArray(double[] firstArray, string firstName, string secondName)
        {
            if (!_dataIndex.Keys.Contains(firstName))
                throw new ArgumentException("Invalid Data Name - " + firstName);
            
            if (!_dataIndex.Keys.Contains(secondName))
                throw new ArgumentException("Invalid Data Name - " + secondName);

            var secondArray = new List<double>();

            for (int i = 0; i < firstArray.Count(); i++ )
            {
                int indexInFirstArray = _data[_dataIndex[firstName]].IndexOf(firstArray[i]);
                secondArray.Add(_data[_dataIndex[secondName]][indexInFirstArray]);
            }

            return secondArray.ToArray();
        
        }

        /// <summary>
        /// GetMatrix
        /// 
        /// This function returns a 2D matrix of name - the columns
        /// are the different speed runs.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public double[,] GetMatrix(string name)
        {
            if (!_dataIndex.Keys.Contains(name))
                throw  new ArgumentException("Data name is invalid - " + name);

            var matrix = new double[_testNumber.Count,_maxSpeedSize];

            int k = 0;
           
            for ( int i = 0; i < _testNumber.Count; i++ )
            {
                int j;

                for ( j = 0; j < _testNumber[i]; j++ )
                {
                    matrix[i, j] = _data[_dataIndex[name]][k];

                    if (matrix[i, j] < 0)
                        matrix[i, j] = 0;

                     k++;
                }

                j = j - 1;

                if (j < 0)
                    j = 0;
                
                int m = j;
                
                while (j < _maxSpeedSize)
                {
                    matrix[i, j] = matrix[i,m];
                    j++;
                }
            }

            return matrix;
        }

        /// <summary>
        /// GetMatrix
        /// 
        /// Returns a 2D Matrix of name that is filtered on the provided criteria
        /// </summary>
        /// <param name="name"></param>
        /// <param name="doFilterOn"></param>
        /// <param name="filterOn"></param>
        /// <param name="filterIncreasing"></param>
        /// <param name="filterSize"></param>
        /// <param name="filterSizeNum"></param>
        /// <param name="ignoreLastPoints"></param>
        /// <returns></returns>
        public double[,] GetMatrix(string name, bool doFilterOn, string filterOn, int filterIncreasing,
            int filterSize, double filterSizeNum, int ignoreLastPoints)
        {
            if (!_dataIndex.Keys.Contains(name))
                throw new ArgumentException("Data name is invalid - " + name);

            if (doFilterOn && !_dataIndex.Keys.Contains(filterOn))
                throw new ArgumentException("Filter on name is invalid - " + filterOn);

            if (filterIncreasing < 0 || filterIncreasing > 2)
                throw new ArgumentException("Invalid FilterIncreasing - " + filterIncreasing);

            if (filterSize < 0 || filterSize > 5)
                throw new ArgumentException("Invalid filterSize - " + filterSize);

            var matrix = new double[_testNumber.Count, _maxSpeedSize];

            int k = 0;
            int nextK = 0;

            for (int i = 0; i < _testNumber.Count; i++)
            {
                int j;
                double prevFilter = 0;
                nextK += _testNumber[i];

                for (j = 0; j < _testNumber[i]; j++)
                {
                    if (doFilterOn)
                    {
                        while ((k < _data[_dataIndex[name]].Count && k < nextK) && 
                                !_Filter(k, prevFilter, filterIncreasing, filterOn, 
                                filterSize, filterSizeNum))
                            k++;
                    }

                    if (k >= _data[_dataIndex[name]].Count || k >= nextK)
                        break;

                    matrix[i, j] = _data[_dataIndex[name]][k];

                    if (matrix[i, j] < 0)
                        matrix[i, j] = 0;

                    if (doFilterOn)
                        prevFilter = _data[_dataIndex[filterOn]][k];

                    k++;
                }

                j = j - ignoreLastPoints - 1;

                if (j < 0)
                    j = 0;

                int m = j;

                k = nextK;

                while (j < _maxSpeedSize)
                {
                    matrix[i, j] = matrix[i, m];
                    j++;
                }
            }

            return matrix;
        }

        /// <summary>
        /// Filters the data.
        /// </summary>
        /// <param name="doFilterOn">if set to <c>true</c> [document filter configuration].</param>
        /// <param name="filterOn">The filter configuration.</param>
        /// <param name="filterIncreasing">The filter increasing.</param>
        /// <param name="filterSize">Size of the filter.</param>
        /// <param name="filterSizeNum">The filter size number.</param>
        /// <param name="ignoreLastPoints">The ignore last points.</param>
        /// <exception cref="System.ArgumentException">
        /// Filter on name is invalid -  + filterOn
        /// or
        /// Invalid FilterIncreasing -  + filterIncreasing
        /// or
        /// Invalid filterSize -  + filterSize
        /// </exception>
        public void FilterData(bool doFilterOn, string filterOn, int filterIncreasing,
            int filterSize, double filterSizeNum, int ignoreLastPoints)
        {
            if (doFilterOn && !_dataIndex.Keys.Contains(filterOn))
                throw new ArgumentException("Filter on name is invalid - " + filterOn);

            if (filterIncreasing < 0 || filterIncreasing > 2)
                throw new ArgumentException("Invalid FilterIncreasing - " + filterIncreasing);

            if (filterSize < 0 || filterSize > 5)
                throw new ArgumentException("Invalid filterSize - " + filterSize);

            var temp = new List<List<double>>();

            int k = 0;
            int nextK = 0;

            for (int i = 0; i < _testNumber.Count; i++)
            {
                int j;
                double prevFilter = 0;
                nextK += _testNumber[i];

                for (j = 0; j < _testNumber[i] - ignoreLastPoints; j++)
                {
                    if (doFilterOn)
                    {
                        while ((k < _data[_dataIndex[filterOn]].Count && k < (nextK - ignoreLastPoints)) &&
                                !_Filter(k, prevFilter, filterIncreasing, filterOn,
                                filterSize, filterSizeNum))
                            k++;
                    }

                    if ((doFilterOn && k >= _data[_dataIndex[filterOn]].Count) || k >= (nextK - ignoreLastPoints))
                        break;

                    var tempList = _data.Select(t => k < t.Count ? t[k] : 0).ToList();

                    temp.Add(tempList);

                    if (doFilterOn)
                        prevFilter = _data[_dataIndex[filterOn]][k];

                    k++;
                }
                k += ignoreLastPoints;
                _testNumber[i] = j;
            }

            _data = new List<List<double>>();

            int max = temp.Select(t => t.Count).Concat(new[] {0}).Max();

            for ( int i = 0; i < max; i++ )
                _data.Add(new List<double>());

            foreach (List<double> t in temp)
            {
                for ( int j = 0; j < t.Count; j++ )
                {
                    _data[j].Add(t[j]);
                }
            }
        }

        /// <summary>
        /// Outputs the data.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        public void OutputData(string fileName)
        {
            using (var file = new StreamWriter(fileName))
            {
                file.WriteLine(_header);               

                for ( int j = 0; j < _data[0].Count; j++ )
                {
                    string temp = _data.Aggregate(string.Empty, (current, t) => current + (t[j].ToString(CultureInfo.InvariantCulture) + ", "));

                    file.WriteLine(temp);
                }
            }
        }

        #endregion
    }
}
