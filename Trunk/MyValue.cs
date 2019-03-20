using System;
using System.Drawing;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace QuickMotorV2
{
   
    /// <summary>
    /// Value
    /// 
    /// Description:  The value class contains all the information that
    /// defines a value for the <see cref="AddValueForm"/>.  First the data is narrowed
    /// down to a specific speed run, a point in the run is then found,
    /// and the final value is determined depending on what column is passed in.
    /// 
    /// For example if: speed = "All", filterData = "torque", filterValue = "Max",
    /// and finalData = "Efficiency" then all the data3D is search for the max torque
    /// and then the efficiency at the max torque is returned.
    /// </summary>
    public class MyValue
    {
        /// <summary>
        /// _mData contains all the data from the Sakor test
        /// </summary>
        private readonly MyData _data;

        /// <summary>
        /// mSpeed Contains the criteria to pick the speed run,
        /// the possibilities are: min, max, avg, all, or a specific value
        /// if all is chosen then all the data is searched, else
        /// only a specific run is searched.
        /// </summary>
        private string _speed;

        /// <summary>
        /// mFilterData contains the name of the data to filter on -
        /// to narrow it down to a point in a run.
        /// </summary>
        private string _filterData;

        /// <summary>
        /// mFilterValue contains the criteria to filter the speed run
        /// the possibilities are: min, max, avg or a specific value.
        /// </summary>
        private string _filterValue;

        /// <summary>
        /// mFinalData holds the the last criteria to find a specific value in the
        /// data.  It is a column name of the data.
        /// </summary>
        private string _finalData;

        /// <summary>
        /// mValue holds the value being searched
        /// </summary>
        private double _value;

        private bool _is3D;

        /// <summary>
        /// Checked
        /// Sets/Gets the checked state of this graph
        /// </summary>
        public bool Checked { get; set; }
               
        /// <summary>
        /// DataValue
        /// 
        /// Gets the value being searched for.
        /// </summary>
        public double DataValue
        {
            get { return _value; }
        }

        /// <summary>
        /// Value
        /// Constructor - sets the data object
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="is3D">if set to <c>true</c> [is3 command].</param>
        public MyValue(MyData data, bool is3D)
        {
            _is3D = is3D;
            _data = data;
            Checked = false;
        }

        /// <summary>
        /// Value
        /// Constructor - used when list is loaded from file
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="speed">The speed.</param>
        /// <param name="filterData">The filter data.</param>
        /// <param name="filterValue">The filter value.</param>
        /// <param name="dataString">The data string.</param>
        /// <param name="listNumberString">The list number string.</param>
        /// <param name="is3D">if set to <c>true</c> [is3 command].</param>
        /// <exception cref="System.ArgumentException">a 'Value' contains a non integer value for list Number</exception>
        /// <exception cref="ArgumentException">a 'Value' contains a non integer value for list Number</exception>
        public MyValue(MyData data, string speed, string filterData, string filterValue, string dataString,
                     string listNumberString, bool is3D)
        {
            _is3D = is3D;
            _data = data;

            SetValue(speed, filterData, filterValue, dataString);

            int listNumber;

            if (!int.TryParse(listNumberString, out listNumber))
                throw new ArgumentException("a 'Value' contains a non integer value for list Number");
            
            Checked = false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MyValue"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="value">The value.</param>
        public MyValue (MyData data, MyValue value)
        {
            _data = data;
            SetValue(value._speed, value._filterData, value._filterValue, value._finalData);
            Checked = false;
        }

        ///*********************************************************************
        /// <summary>
        /// SetValue
        /// 
        /// Function call sets all the private variables and uses the data
        /// object to find the specific value, and calls the private functions
        /// to find the speed index, then the index within the specific speed
        /// run
        /// </summary>
        /// <param name="speed"></param>
        /// <param name="filterData"></param>
        /// <param name="filterValue"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public double SetValue(string speed, string filterData, string filterValue, string data)
        {
            _speed = speed;
            _filterData = filterData;
            _filterValue = filterValue;
            _finalData = data;
            
            if (!_is3D)
                return _data.GetValue2D(filterData, filterValue, data);
            
            // List of speed runs to search
            var speedIndexes = new List<int>();

            if (_speed == string.Empty)
                _speed = "All";

            if (_finalData == string.Empty)
                _finalData = _filterData;

            // If mSpeed = "All" then search all the speed runs
            if (_speed == "All")
            {
                for (int i = 0; i < _data.TestNumber.Count; i++)
                    speedIndexes.Add(i);
            }

            else
                speedIndexes.Add(_GetSpeedIndex());

            // The final data will require two indexes one for the speed run, and
            // one for the point within the speed run
            Point location = _GetPoint(speedIndexes);

            // get a 2D matrix that holds the final data
            double[,] finalData = _data.GetMatrix(_finalData);

            _value = finalData[location.X, location.Y];

            return _value;
        }

        ///*********************************************************************
        /// <summary>
        /// _GetSpeedIndex
        /// 
        /// This function finds a specific speed run based on the value
        /// in <see cref="_speed"/>. For example is <see cref="_speed"/> = "1000" this
        /// function finds the index of the speed run that has an average speed closed
        /// to 1000 RPMs
        /// </summary>
        /// <returns></returns>
        private int _GetSpeedIndex()
        {
            double[] speedArray = _data.GetVector(_data.XAxisData, "Avg");

            // Find the index of the speed run with the max average speed 
            // - normally this will be the last run, but i check them all
            if (_speed == "Max")
            {
                double max = double.MinValue;
                int index = -1;
                for (int i = 0; i < speedArray.Count(); i++)
                {
                    if (speedArray[i] > max)
                    {
                        max = speedArray[i];
                        index = i;
                    }
                }

                return index;
            }

            // Find the index of the speed run with the min average speed 
            // - normally this will be the first run, but i check them all
            if (_speed == "Min")
            {
                double min = double.MaxValue;
                int index = -1;
                for (int i = 0; i < speedArray.Count(); i++)
                {
                    if (speedArray[i] < min)
                    {
                        min = speedArray[i];
                        index = i;
                    }
                }

                return index;
            }

            // Finds the average of all the speeds then places that value
            // into mSpeed - the next if statement finds the actual index.
            if (_speed == "Avg")
            {
                double sum = 0;

                for (int i = 0; i < speedArray.Count(); i++)
                    sum += speedArray[i];

                sum /= speedArray.Count();

                _speed = sum.ToString(CultureInfo.InvariantCulture);
            }

            double speedNum;

            // Finds the index of the speed if mSpeed is a valid number;
            if (double.TryParse(_speed, out speedNum))
            {
                int index = -1;
                double minDifference = double.MaxValue;
                for (int i = 0; i < speedArray.Count(); i++)
                {
                    if (Math.Abs(speedArray[i] - speedNum) < minDifference)
                    {
                        minDifference = Math.Abs(speedArray[i] - speedNum);
                        index = i;
                    }
                }

                return index;
            }

            // Throw an exception if mSpeed is not either "Max", "Min", "Avg"
            // or a number.
            throw new ArgumentException("The speed argument is invalid");
        }

        /// <summary>
        /// _GetPoint
        /// 
        /// This function searches the data in the speed runs with indexes in
        /// <see cref="indexes"/> to find the <see cref="_filterValue"/> of <see cref="_filterData"/>
        /// </summary>
        /// <param name="indexes"></param>
        /// <returns></returns>
        Point _GetPoint(IList<int> indexes)
        {
            Point location;

            double[,] temp = _data.GetMatrix(_filterData);
            var data = new double[indexes.Count][];

            // Create a 2D array of the data that has speed runs in the indexes list
            for (int i = 0; i < indexes.Count; i++)
            {
                data[i] = new double[_data.NumberColumns];

                for (int j = 0; j < _data.NumberColumns; j++)
                    data[i][j] = temp[indexes[i], j];
            }

            double valueNum;

            if (_filterValue == "Max")
                location = _FindMaxIndex(data, indexes.Count);

            else if (_filterValue == "Min")
                location = _FindMinIndex(data, indexes.Count);

            else if (_filterValue == "Avg")
                location = _FindAvgIndex(data, indexes.Count);

            // if mFilterValue != "Max", "Min" or "Avg" then it should be a number that was typed in
            else if (double.TryParse(_filterValue, out valueNum))
                location = _FindValueIndex(data, indexes.Count, valueNum);

            else
                throw new ArgumentException("Filter value is invalid");

            location.X = indexes[location.X];

            return location;
        }

        /// <summary>
        /// _FindMaxIndex
        /// 
        /// Returns the 2D coordinate of the max value in data
        /// </summary>
        /// <param name="data"></param>
        /// <param name="rowCount"></param>
        /// <returns></returns>
        private Point _FindMaxIndex(double[][] data, int rowCount)
        {
            int rowIndex = 0;
            int columnIndex = 0;
            double max = double.MinValue;

            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < _data.NumberColumns; j++)
                {
                    if (data[i][j] > max)
                    {
                        max = data[i][j];
                        rowIndex = i;
                        columnIndex = j;
                    }
                }
            }

            return new Point(rowIndex, columnIndex);
        }

        /// <summary>
        /// _FindMinIndex
        /// 
        /// Returns the 2D coordinate of the min value in data
        /// </summary>
        /// <param name="data"></param>
        /// <param name="rowCount"></param>
        /// <returns></returns>
        private Point _FindMinIndex(double[][] data, int rowCount)
        {
            int rowIndex = 0;
            int columnIndex = 0;
            double min = double.MaxValue;

            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < _data.NumberColumns; j++)
                {
                    if (data[i][j] < min)
                    {
                        min = data[i][j];
                        rowIndex = i;
                        columnIndex = j;
                    }
                }
            }

            return new Point(rowIndex, columnIndex);
        }

        /// <summary>
        /// _FindAvgIndex
        /// 
        /// This function computes the average of all the data in data
        /// and then calls <see cref="_FindValueIndex"/> to find the index 
        /// of the average
        /// </summary>
        /// <param name="data"></param>
        /// <param name="rowCount"></param>
        /// <returns></returns>
        private Point _FindAvgIndex(double[][] data, int rowCount)
        {
            double avg = 0;

            for (int i = 0; i < rowCount; i++)
                for (int j = 0; j < _data.NumberColumns; j++)
                    avg += (data[i][j] / (rowCount * _data.NumberColumns));


            return _FindValueIndex(data, rowCount, avg);
        }

        /// <summary>
        /// _FindValueIndex
        /// 
        /// Searches the data array for value and returns
        /// a 2D coordinate of that value.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="rowCount"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private Point _FindValueIndex(double[][] data, int rowCount, double value)
        {
            int rowIndex = 0;
            int columnIndex = 0;
            double minDifference = double.MaxValue;

            //search data for the value closest to value
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < _data.NumberColumns; j++)
                {
                    if (Math.Abs(data[i][j] - value) < minDifference)
                    {
                        rowIndex = i;
                        columnIndex = j;
                        minDifference = Math.Abs(data[i][j] - value);
                    }
                }
            }

            return new Point(rowIndex, columnIndex);
        }
    }
}