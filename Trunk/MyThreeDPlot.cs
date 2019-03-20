//*********************************************************************
// ReportGenerator::ThreeDGraph()
// 
// Author - Michael Janes
// 
// Company - Dakota Power
// 
// Date: 1/19/10
//*********************************************************************

using System;
using System.Text;
using Microsoft.Office.Interop.Word;
using QuickMotorV2;

namespace QuickMotorV2
{
    /// <summary>
    /// ThreeDGraph
    /// 
    /// This object contains all the information needed to create
    /// a 3D graph, and has uses matlab to create the 3D graph.
    /// When creating the 3D graph, there are many options to filter
    /// the data in order to make the data look good.  
    /// </summary>
    public class MyThreeDPlot
    {
        #region Private Data

        /// <summary>
        /// mChecked is the check state in the ThreeDGraph DataGridView
        /// </summary>
        private bool mChecked;

        /// <summary>
        /// _mData is the object that holds all the data read in by
        /// the base form
        /// </summary>
        private readonly MyData _mData;

        /// <summary>
        /// mYAxis is a matrix that holds the yAxis data
        /// </summary>
        private double[,] mYAxis;

        /// <summary>
        /// mZAxis is a matrix that holds the zAxis data
        /// </summary>
        private double[,] mZAxis;

        /// <summary>
        /// mXAxis is the matrix that holds the xAxis data
        /// </summary>
        private double[,] mXAxis;

        /// <summary>
        /// name of the column of data that represents the x axis
        /// </summary>
        private string mXAxisName;

        /// <summary>
        /// mName is the user defined name of the graph.
        /// </summary>
        private string mName;

        /// <summary>
        /// mYAxisName is the name of the data column used 
        /// for the y Axis
        /// </summary>
        private string mYAxisName;

        /// <summary>
        /// mZAxisName is the name of the data column used
        /// for the z Axis
        /// </summary>
        private string mZAxisName;

        /// <summary>
        /// mDoFilterOn is a boolean that is set to <c>true</c>
        /// when the user checks the filter on check box
        /// </summary>
        private bool mDoFilterOn;

        /// <summary>
        /// mFilterOn is the name of the data column to do the
        /// filter on
        /// </summary>
        private string mFilterOn;

        /// <summary>
        /// mFilterIncreasing is an integer value that has
        /// three possibilities:
        /// 0 - do nothing
        /// 1 - only read data while <see cref="mFilterOn"/> is increasing
        /// 2 - only read data while <see cref="mFilterOn"/> is decreasing
        /// </summary>
        private int mFilterIncreasing;

        /// <summary>
        /// mFilterSize is an integer value that has 
        /// 6 possibilities
        /// 0 - do nothing
        /// 1 - only read data while mFilterOn is < mFileSizeNum
        /// 2 - only read data while mFilterOn is \<= mFileSizeNum
        /// 3 - only read data while mFilterOn is > mFileSizeNum
        /// 4 - only read data while mFilterOn is >= mFileSizeNum
        /// 5 - only read data while mFilterOn is = mFileSizeNum
        /// </summary>
        private int mFilterSize;

        /// <summary>
        /// mFilterSizeNumber is used by <see cref="mFilterSize"/> to filter the data based on
        /// <see cref="mFilterOn"/>.
        /// </summary>
        private double mFilterSizeNumber;

        /// <summary>
        /// mIgnoreLastPoints defines the number points to ignore at the end
        /// of each speed run
        /// </summary>
        private int mIgnoreLastPoints;

        /// <summary>
        /// Matlab application that is used to create the graph
        /// </summary>
        private readonly MLApp.MLApp mMatlab;
        
        /// <summary>
        /// mListNumber is the location of this graph in the list
        /// </summary>
        private int mListNumber;

        /// <summary>
        /// Input string to matlab that sets contours on contour plot
        /// </summary>
        private string mContours;

        /// <summary>
        /// Type of graph (contour or Surface)
        /// </summary>
        private QuickMotorV2.Constants.GraphType mType;

        /// <summary>
        /// Number of times to do filter on z axis
        /// </summary>
        private int mNumFilter;

        /// <summary>
        /// Number of Times to do a 2d filter of z axis
        /// </summary>
        private int mNum2DFilters;

        /// <summary>
        /// Level of refinement while interpolating the data, there
        /// is no interpolation when it is equal to 0
        /// </summary>
        private double mInterpData;

        /// <summary>
        /// Determines if the contours or labeled.
        /// </summary>
        private bool mContourLabels;

        /// <summary>
        /// Determines if you can add contour labels manually.
        /// </summary>
        private bool mManualContourLabel;

        /// <summary>
        /// Determines if you use an auto scale or manual on z axis
        /// </summary>
        private bool mAutoScale;
        
        /// <summary>
        /// min value of scale on z axis
        /// </summary>
        private int mColorScaleMin;

        /// <summary>
        /// max value of scale on z axis
        /// </summary>
        private int mColorScaleMax;

        #endregion

        #region Public Properties

        /// <summary>
        /// Sets the manual contour label property
        /// </summary>
        public bool ManualContourLabels
        {
            set { mManualContourLabel = value; }
        }

        /// <summary>
        /// Sets the number of times to filter the z axis
        /// </summary>
        public int Num2DFilters
        {
            set { mNum2DFilters = value; }
        }

        /// <summary>
        /// Sets the level of interpolation
        /// </summary>
        public double InterpData
        {
            set { mInterpData = value; }
        }

        public bool ContourLabels
        {
            set { mContourLabels = value; }
        }

        /// <summary>
        /// NumFilter
        /// Sets the number of iterations of the gaussian filter on the x axis
        /// </summary>
        public int NumFilter
        {
            set { mNumFilter = value; }
        }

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
        /// Name
        /// Sets the name of the graph
        /// </summary>
        public string Name
        {
            set { mName = value; }
        }

        /// <summary>
        /// ListNumber
        /// Gets/Sets <see cref="mListNumber"/>
        /// </summary>
        public int ListNumber
        {
            get { return mListNumber; }
            set { mListNumber = value; }
        }

        /// <summary>
        /// Gets/Sets Autoscale
        /// </summary>
        public bool AutoScale
        {
            get { return mAutoScale; }
            set { mAutoScale = value; }
        }

        /// <summary>
        /// Gets/Sets min value of scale
        /// </summary>
        public int ColorScaleMin
        {
            get { return mColorScaleMin; }
            set { mColorScaleMin = value; }
        }

        /// <summary>
        /// Gets/Sets max value of scale.
        /// </summary>
        public int ColorScaleMax
        {
            get { return mColorScaleMax; }
            set { mColorScaleMax = value; }
        }
        
        #endregion

        #region Constructors

        /// <summary>
        /// ThreeDGraph
        /// 
        /// Creates a graph object
        /// </summary>
        /// <param name="data"></param>
        /// <param name="matlab"></param>
        public MyThreeDPlot(MyData data, MLApp.MLApp matlab)
        {
            _mData = data;
            mMatlab = matlab;

            mDoFilterOn = false;
            mFilterSize = 0;
            mFilterIncreasing = 0;
            mIgnoreLastPoints = 0;
            mChecked = false;
        }

        /// <summary>
        /// ThreeDGraph
        /// 
        /// Constructor used for creating a graph object from
        /// a text file.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="matlab"></param>
        /// <param name="yAxis"></param>
        /// <param name="zAxis"></param>
        /// <param name="doFilter"></param>
        /// <param name="filterOn"></param>
        /// <param name="filterIncreasing"></param>
        /// <param name="filterSize"></param>
        /// <param name="filterSizeNumber"></param>
        /// <param name="ignorePoints"></param>
        /// <param name="name"></param>
        /// <param name="listNumber"></param>
        public MyThreeDPlot(MyData data, MLApp.MLApp matlab, string xAxis, string yAxis, string zAxis, 
            string doFilter, string filterOn, string filterIncreasing, string filterSize, 
            string filterSizeNumber, string ignorePoints, string name, string type, string contours, 
            string numFilters, string doLabels, string num2DFilters, string interpData, string autoScale, 
            string min, string max, string listNumber)
        {
            _mData = data;
            mMatlab = matlab;
            mChecked = false;

            if (doFilter == "False")
                mDoFilterOn = false;

            else if (doFilter == "True")
                mDoFilterOn = true;

            else
                throw new ArgumentException("Unable to parse DoFilterOn - " + doFilter);

            mFilterOn = filterOn;

            if (!int.TryParse(filterIncreasing, out mFilterIncreasing))
                throw new ArgumentException("Unable to parse FilterIncreasing - " + filterIncreasing);

            if (!int.TryParse(filterSize, out mFilterSize))
                throw new ArgumentException("Unable to parse FilterSize - " + filterSize);

            if (!double.TryParse(filterSizeNumber, out mFilterSizeNumber))
                throw new ArgumentException("Unable to parse FilterSizeNumber - " + filterSizeNumber);

            if (!int.TryParse(ignorePoints, out mIgnoreLastPoints))
                throw new ArgumentException("Unable to parse IgnoreLastPoints - " + ignorePoints);

            mName = name;

            if (type == "Surface")
                mType = QuickMotorV2.Constants.GraphType.Surface;

            else if (type == "Contour")
                mType = QuickMotorV2.Constants.GraphType.Contour;

            else
                throw new ArgumentException("Unable to parse Type - " + type);

            mContours = contours;

            if (!int.TryParse(listNumber, out mListNumber))
                throw new ArgumentException("Unable to parse ListNumber - " + listNumber);

            if (!int.TryParse(numFilters, out mNumFilter))
                throw new ArgumentException("Unable to parse Number of filters - " + numFilters);

            if (!bool.TryParse(doLabels,out mContourLabels))
                throw new ArgumentException("Unable to parse contour labels - " + doLabels);

            if (!int.TryParse(num2DFilters, out mNum2DFilters)) 
                throw new ArgumentException("Unable to parse Number of 2D filters - " + num2DFilters);

            if (!double.TryParse(interpData, out mInterpData))
                throw new ArgumentException("Unable to parse Interpolate Data Value - " + interpData);

            if (!bool.TryParse(autoScale, out mAutoScale))
                throw new ArgumentException("Unable to parse Interpolate Data Value - " + autoScale);

            if (!int.TryParse(min, out mColorScaleMin))
                throw new ArgumentException("Unable to parse Interpolate Data Value - " + min);

            if (!int.TryParse(max, out mColorScaleMax))
                throw new ArgumentException("Unable to parse Interpolate Data Value - " + max);

            SetXAxis(xAxis);
            SetYAxis(yAxis);
            SetZAxis(zAxis);           
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// GetFileOutput
        /// 
        /// This is function is called when the user presses
        /// the save list button in the base form.  This
        /// for takes all the private data and converts in to
        /// a String Builder to be outputted to the text file.
        /// </summary>
        /// <returns></returns>
        public StringBuilder GetFileOutput()
        {
            StringBuilder fileOutput = new StringBuilder();

            fileOutput.AppendLine(mXAxisName);
            fileOutput.AppendLine(mYAxisName);
            fileOutput.AppendLine(mZAxisName);
            fileOutput.AppendLine(mDoFilterOn.ToString());
            fileOutput.AppendLine(mFilterOn);
            fileOutput.AppendLine(mFilterIncreasing.ToString());
            fileOutput.AppendLine(mFilterSize.ToString());
            fileOutput.AppendLine(mFilterSizeNumber.ToString());
            fileOutput.AppendLine(mIgnoreLastPoints.ToString());
            fileOutput.AppendLine(mName);

            if (mType == QuickMotorV2.Constants.GraphType.Surface)
                fileOutput.AppendLine("Surface");
            else
                fileOutput.AppendLine("Contour");

            fileOutput.AppendLine(mContours);            
            fileOutput.AppendLine(mNumFilter.ToString());
            fileOutput.AppendLine(mContourLabels.ToString());
            fileOutput.AppendLine(mNum2DFilters.ToString());
            fileOutput.AppendLine(mInterpData.ToString());
            fileOutput.AppendLine(mAutoScale.ToString());
            fileOutput.AppendLine(mColorScaleMin.ToString());
            fileOutput.AppendLine(mColorScaleMax.ToString());
            fileOutput.AppendLine(mListNumber.ToString());
            
            return fileOutput;
        }

        /// <summary>
        /// SetFilter
        /// 
        /// This function sets all the information need to filter the data.
        /// </summary>
        /// <param name="doFilterOn"></param>
        /// <param name="filterOn"></param>
        /// <param name="filterIncreasing"></param>
        /// <param name="filterSize"></param>
        /// <param name="filterSizeNum"></param>
        /// <param name="ignoreLastPoints"></param>
        public void SetFilter(bool doFilterOn, string filterOn, int filterIncreasing, 
            int filterSize, double filterSizeNum, int ignoreLastPoints)
        {
            if (filterIncreasing < 0 || filterIncreasing > 2)
                throw new ArgumentException("Invalid FilterIncreasing - " + filterIncreasing);

            if (filterSize < 0 || filterSize > 5)
                throw new ArgumentException("Invalid filterSize - " + filterSize);

            mDoFilterOn = doFilterOn;
            mFilterOn = filterOn;
            mFilterIncreasing = filterIncreasing;
            mFilterSize = filterSize;
            mFilterSizeNumber = filterSizeNum;
            mIgnoreLastPoints = ignoreLastPoints;           
        }

        public void ClearFilter()
        {
            mDoFilterOn = false;
            mIgnoreLastPoints = 0;
        }
        
        /// <summary>
        /// SetZAxis
        /// 
        /// Uses the data object to get a matrix that defines the Z Axis 
        /// </summary>
        /// <param name="name"></param>
        public void SetZAxis(string name)
        {
            mZAxis = _mData.GetMatrix(name, mDoFilterOn, mFilterOn, mFilterIncreasing, mFilterSize,
                                     mFilterSizeNumber, mIgnoreLastPoints);
            mZAxisName = name;
        }

        /// <summary>
        ///  SetYAxis
        /// 
        /// Uses the data object to get a matrix that defines the Y Axis
        /// </summary>
        /// <param name="name"></param>
        public void SetYAxis(string name)
        {
            mYAxis = _mData.GetMatrix(name, mDoFilterOn, mFilterOn, mFilterIncreasing, mFilterSize,
                                     mFilterSizeNumber, mIgnoreLastPoints);
            mYAxisName = name;
        }

        /// <summary>
        /// SetXAxis
        /// Sets the matrix that is the x axis
        /// </summary>
        /// <param name="name"></param>
        public void SetXAxis (string name)
        {
            mXAxis = _mData.GetMatrix(name, mDoFilterOn, mFilterOn, mFilterIncreasing, mFilterSize,
                                     mFilterSizeNumber, mIgnoreLastPoints);

            mXAxisName = name;
        }

        /// <summary>
        /// /// SetType
        /// sets the type of the graph
        /// </summary>
        /// <param name="type"></param>
        public void SetType(QuickMotorV2.Constants.GraphType type)
        {
            mType = type;
        }

        /// <summary>
        /// Sets the contour string
        /// </summary>
        /// <param name="contours"></param>
        public void SetContour(String contours)
        {
            mContours = contours;
        }

        /// <summary>
        /// Graph
        /// 
        /// Uses matlab to create the 3D graph.
        /// </summary>
        public void Graph ()
        {
            double[,] imaginary = new double[_mData.NumberRows, _mData.NumberColumns];
            for (int i = 0; i < _mData.NumberRows; i++)
            {
                for (int j = 0; j < _mData.NumberColumns; j++)
                    imaginary[i, j] = 0;
            }

            for (int f = 0; f < mNumFilter; f++)
            {
                if (_mData.NumberColumns > 4)
                {

                    double[] temp = new double[7];

                    for (int i = 0; i < _mData.NumberRows; i++)
                    {
                        temp[0] = mZAxis[i, 0];
                        temp[1] = mZAxis[i, 0];
                        temp[2] = mZAxis[i, 0];
                        temp[3] = mZAxis[i, 0];
                        temp[4] = mZAxis[i, 1];
                        temp[5] = mZAxis[i, 2];
                        temp[6] = mZAxis[i, 3];

                        for (int j = 0; j < _mData.NumberColumns; j++)
                        {
                            mZAxis[i, j] = (temp[0] * .006) + (temp[1] * .061) + (temp[2] * .242) + (temp[3] * .383)
                                           + (temp[4] * .242) + (temp[5] * .061) + (temp[6] * .006);

                            for (int k = 0; k < 6; k++)
                                temp[k] = temp[k + 1];

                            if (j + 3 < _mData.NumberColumns)
                                temp[6] = mZAxis[i, j + 3];
                        }
                    }
                }
            }

            mMatlab.PutFullMatrix("XAxis", "base", mXAxis, imaginary);
            mMatlab.PutFullMatrix("YAxis", "base", mYAxis, imaginary);
            mMatlab.PutFullMatrix("ZAxis", "base", mZAxis, imaginary);

            if (mInterpData != 0)
            {
                mMatlab.Execute("xtemp = min(min(XAxis)):(max(max(XAxis))-min(min(XAxis)))/" + mInterpData + ":max(max(XAxis))");
                mMatlab.Execute("ytemp = min(min(YAxis)):(max(max(YAxis))-min(min(YAxis)))/" + mInterpData + ":max(max(YAxis))");
                mMatlab.Execute("[x,y] = meshgrid (xtemp, ytemp)");
                mMatlab.Execute("ZAxis = griddata(XAxis, YAxis, ZAxis, x, y)");
                mMatlab.Execute("XAxis = x");
                mMatlab.Execute("YAxis = y");
            }

            mMatlab.Execute("filter = [0, 0, 1, 1, 1, 1, 1, 0, 0; 0, 1, 2, 3, 3, 3, 2, 1, 0; 1, 2, 3, 6, 7, 6, 3, 2, 1; 1, 3, 6, 9, 11, 9, 6, 3, 1; 1, 3, 7, 11, 12, 11, 7, 3, 1; 1, 3, 6, 9, 11, 9, 6, 3, 1; 1, 2, 3, 6, 7, 6, 3, 2, 1; 0, 1, 2, 3, 3, 3, 2, 1, 0; 0, 0, 1, 1, 1, 1, 1, 0, 0]");
            mMatlab.Execute("filter = filter ./256");

            for (int f = 0; f < mNum2DFilters; f++)
                mMatlab.Execute("ZAxis = filter2(filter,ZAxis)");
            
            if (mType == QuickMotorV2.Constants.GraphType.Surface)
                mMatlab.Execute("surf(XAxis, YAxis, ZAxis, 'edgecolor', 'none')");

            else
            {
                if (mContours != "cat (2,)")
                    mMatlab.Execute("[C,h] = contourf(XAxis, YAxis, ZAxis," + mContours + ")");

                else
                    mMatlab.Execute("[C,h] = contourf(XAxis, YAxis, ZAxis, 10)");

                if (mContourLabels)
                {
                    mMatlab.Execute("text_handle = clabel(C,h)");
                    mMatlab.Execute("set(text_handle,'BackgroundColor',[1 1 .6],'Edgecolor',[.7 .7 .7])");
                }

                else if (mManualContourLabel)
                {
                    mMatlab.Execute("text_handle = clabel(C,h, 'manual','BackgroundColor',[1 1 .6],'Edgecolor',[.7 .7 .7])");
                    mMatlab.Execute("set(text_handle,'BackgroundColor',[1 1 .6],'Edgecolor',[.7 .7 .7])");
                }

            }

            mMatlab.Execute("view(2)");
            mMatlab.Execute("xlabel('" + mXAxisName + "')");
            mMatlab.Execute("ylabel('" + mYAxisName + "')");
            mMatlab.Execute("zlabel('" + mZAxisName + "')");

            if(!mAutoScale)
                mMatlab.Execute("set(gca,'Clim',[" + mColorScaleMin + "," + mColorScaleMax + "])");

            mMatlab.Execute("colorbar");
        }

        #endregion

        #region Override Methods

        /// <summary>
        /// ToString
        /// 
        /// Returns the name of the graph
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return mName;
        }

        #endregion
    }
}
