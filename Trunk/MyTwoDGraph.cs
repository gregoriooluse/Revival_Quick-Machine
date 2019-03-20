using System;
using System.Linq;
using System.Text;


namespace QuickMotorV2
{
    public class MyTwoDGraph
    {
        /// <summary>
        /// _mData is an object that holds all the data
        /// that was read from the base form
        /// </summary>
        private readonly MyData _data;

        /// <summary>
        /// mXAxis is a vector that represents the X Axis of the graph
        /// </summary>
        private double[] _xAxis;

        /// <summary>
        /// mYAxis is a vector that represent the Y Axis of the graph
        /// </summary>
        private double[] _yAxis;

        /// <summary>
        /// mXAxisName is the name of the data column that is used for the
        /// xAxis -Speed or Time
        /// </summary>
        private string _xAxisName;

        /// <summary>
        /// mYAxisName is the name of the data column that is used for
        /// the yAxis
        /// </summary>
        private string _yAxisName;

        /// <summary>
        /// mXOperation is the name of the operation that is to be
        /// used on the xAxis data, this is equal Min, Max, or Avg
        /// </summary>
        private string _xOperation;

        /// <summary>
        /// mYOperation is the name of the operation that is to be
        /// used on the yAxis data, this is equal Min, Max, or Avg
        /// </summary>
        private string _yOperation;

        /// <summary>
        /// mLegend is a string that holds a the description of the
        /// graph that will be displayed on the matlab plot
        /// </summary>
        private string _legend;

        /// <summary>
        /// mColor is the color of the graph that will show up
        /// on the matlab plot.
        /// </summary>
        private string _color;

        /// <summary>
        /// mLineStyle is the line style of the graph as it will
        /// show up on the matlab plot.
        /// </summary>
        private string _lineStyle;
        
        /// <summary>
        /// XAxisName
        /// 
        /// Gets the name of the data of the X-Axis
        /// </summary>
        public string XAxisName
        {
            get { return _xAxisName; }
        }

        /// <summary>
        /// YAxisName
        /// 
        /// Gets the name of the data of the Y-Axis
        /// </summary>
        public string YAxisName
        {
            get { return _yAxisName; }
        }

        /// <summary>
        /// TwoDGraph
        /// Is a single 2D graph
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="xAxis">The executable axis.</param>
        /// <param name="xAxisOpp">The executable axis opp.</param>
        /// <param name="yAxis">The asynchronous axis.</param>
        /// <param name="yAxisOpp">The asynchronous axis opp.</param>
        /// <param name="color">The color.</param>
        /// <param name="lineStyle">The line style.</param>
        /// <param name="legend">The legend.</param>
        public MyTwoDGraph(MyData data, string xAxis, string xAxisOpp, string yAxis, string yAxisOpp, string color,
                         string lineStyle, string legend)
        {
            _data = data;
            
            if (yAxisOpp == "At Point X")
                SetYBasedOnX(xAxis, xAxisOpp, yAxis, yAxisOpp);

            else
            {
                SetXAxis(xAxis, xAxisOpp);
                SetYAxis(yAxis, yAxisOpp);
            }

            _color = color;
            _lineStyle = lineStyle;
            _legend = legend;
        }

        /// <summary>
        /// SetXAxis
        /// This function uses <see cref="_data" /> to create a vector of 'name'
        /// based on 'opp'
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="opp">The opp.</param>
        /// <exception cref="System.ArgumentException">Operation for the XAxis is invalid -  + opp</exception>
        public void SetXAxis(string name, string opp)
        {
            if (_data.Is3D && opp != "Avg" && opp != "Min" && opp != "Max")
                throw new ArgumentException("Operation for the XAxis is invalid - " + opp);

            _xOperation = opp;

            _xAxis = _data.GetVector(name, _xOperation);
            _xAxisName = name;
        }

        /// <summary>
        /// SetYAxis
        /// This function uses <see cref="_data" /> to create a vector of 'name'
        /// based on 'opp'
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="opp">The opp.</param>
        /// <exception cref="System.ArgumentException">Operation for the YAxis is invalid -  + opp</exception>
        public void SetYAxis(string name, string opp)
        {
            if (_data.Is3D && opp != "Avg" && opp != "Min" && opp != "Max" && opp != "At Point X")
                throw new ArgumentException("Operation for the YAxis is invalid - " + opp);

            _yOperation = opp;

            _yAxis = _data.GetVector(name, _yOperation);
            _yAxisName = name;
        }

        /// <summary>
        /// SetXAndYAxis
        /// Is a special case, where the y axis is filled based on the index of the XAxis,
        /// by calling this function you guarantee that the X Axis is filled before filling
        /// the Y axis.
        /// </summary>
        /// <param name="xName">Name of the executable.</param>
        /// <param name="xOpp">The executable opp.</param>
        /// <param name="yName">Name of the asynchronous.</param>
        /// <param name="yOpp">The asynchronous opp.</param>
        /// <exception cref="System.ArgumentException">The yOpp input for the SetXAndYAxis function should be At Point X, not -  + yOpp</exception>
        public void SetYBasedOnX(string xName, string xOpp, string yName, string yOpp)
        {
            SetXAxis(xName, xOpp);

            if (yOpp != "At Point X")
                throw new ArgumentException("The yOpp input for the SetXAndYAxis function should be At Point X, not - " + yOpp);

            _yOperation = yOpp;

            // fill the Y array with the data at the same indexes that where used to fill the X Array.
            _yAxis = _data.FillSecondArray(_xAxis, xName, yName);
            _yAxisName = yName;
        }

        /// <summary>
        /// SetGraph
        /// Sets the Matlab matrices, and appends the Matlab graph plot to the plotString, as
        /// well as the legendString.
        /// </summary>
        /// <param name="matlab">The matlab.</param>
        /// <param name="num">The number.</param>
        /// <param name="plotString">The plot string.</param>
        /// <param name="legendString">The legend string.</param>
        public void SetGraph(MLApp.MLApp matlab, int num, ref StringBuilder plotString, ref StringBuilder legendString)
        {
            var imaginary = new double[_xAxis.Count()];

            for (int i = 0; i < _xAxis.Count(); i++)
                imaginary[i] = 0;

            string xAxis = "XAxis" + num;
            string yAxis = "YAxis" + num;

            matlab.PutFullMatrix(xAxis, "base", _xAxis, imaginary);
            matlab.PutFullMatrix(yAxis, "base", _yAxis, imaginary);

            plotString.Append(xAxis + "," + yAxis + ", \'" + _color + _lineStyle + "\'" + ",");
            legendString.Append("\'" + _legend + "\',");
        }

        /// <summary>
        /// GetFileOutput
        /// Appends to the fileOutput the data for this graph.
        /// </summary>
        /// <param name="fileOutput">The file output.</param>
        public void GetFileOutput(ref StringBuilder fileOutput)
        {
            fileOutput.AppendLine(_xAxisName);
            fileOutput.AppendLine(_xOperation);
            fileOutput.AppendLine(_yAxisName);
            fileOutput.AppendLine(_yOperation);
            fileOutput.AppendLine(_color);
            fileOutput.AppendLine(_lineStyle);
            fileOutput.AppendLine(_legend);
        }

        /// <summary>
        /// Edit Graph
        /// 
        /// Edits the Color, LineStyle, or Legend for this graph
        /// </summary>
        /// <param name="property"></param>
        /// <param name="change"></param>
        public void EditGraph (Constants.TwoDGraphProperty property, string change)
        {
            switch (property)
            {
                case Constants.TwoDGraphProperty.Color:
                    _color = change;
                    break;
                   
                case Constants.TwoDGraphProperty.LineStyle:
                    switch (change)
                    {
                        case "solid":
                            _lineStyle = "-";
                            break;

                        case "dashed":
                            _lineStyle = "--";
                            break;

                        case "dotted":
                            _lineStyle = ":";
                            break;

                        case "dash-dot":
                            _lineStyle = ".-";
                            break;
                    }

                    break;

                case  Constants.TwoDGraphProperty.Legend:
                    _legend = change;
                    break;
            }
        }
    }
}
