using System;
using System.Text;
using System.Collections.Generic;

namespace QuickMotorV2
{
    /// <summary>
    /// TwoDPlot
    /// 
    /// This class contains all the information need to create
    /// a 2D graph of the data. This class will also have the ability to use
    /// matlab to display the graph.
    /// </summary>
    public class MyTwoDPlot
    {
        /// <summary>
        /// mGraphList is a list of graphs that will be plotted on on the
        /// final matlab plot. Each graph will be plotted on the same axis
        /// but each graph will have a color and line style to identify it
        /// </summary>
        private readonly List<MyTwoDGraph> _graphList;

        /// <summary>
        /// _mData is an object that holds all the data
        /// that was read from the base form
        /// </summary>
        private readonly MyData _data;
        
        /// <summary>
        /// Matlab application used to create the graphs
        /// </summary>
        private readonly MLApp.MLApp _matlab;
                
        #region Constructors

        /// <summary>
        /// TwoDGraph
        /// 
        /// Creates an object that is used to build a 2D graph
        /// </summary>
        /// <param name="data"></param>
        /// <param name="matlab"></param>
        public MyTwoDPlot(MyData data, MLApp.MLApp matlab)
        {
            _data = data;
            _matlab = matlab;

            _graphList = new List<MyTwoDGraph>();
        }

        /// <summary>
        /// TwoDGraph
        /// Constructor used to create object from a saved text file
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="matlab">The matlab.</param>
        /// <param name="xAxisNames">The executable axis names.</param>
        /// <param name="xAxisOpps">The executable axis opps.</param>
        /// <param name="yAxisNames">The asynchronous axis names.</param>
        /// <param name="yAxisOpps">The asynchronous axis opps.</param>
        /// <param name="colors">The colors.</param>
        /// <param name="lineStyles">The line styles.</param>
        /// <param name="legends">The legends.</param>
        /// <exception cref="System.ArgumentException">Unable to parse 2D plot</exception>
        public MyTwoDPlot(MyData data, MLApp.MLApp matlab, List<string> xAxisNames, List<string> xAxisOpps,
                        List<string> yAxisNames, List<string> yAxisOpps, List<string> colors, List<string> lineStyles,
                        List<string> legends)
        {
            _data = data;
            _matlab = matlab;
            
            _graphList = new List<MyTwoDGraph>();

            try
            {
                for (int i = 0; i < xAxisNames.Count; i++)
                    _graphList.Add(new MyTwoDGraph(data, xAxisNames[i], xAxisOpps[i], yAxisNames[i], yAxisOpps[i],
                                                 colors[i], lineStyles[i], legends[i]));
            }

            catch (ArgumentOutOfRangeException)
            {
                throw new ArgumentException("Unable to parse 2D plot");
            }
        }

        #endregion       

        /// <summary>
        /// Graph
        /// Uses matlab to create the 2D Graph
        /// </summary>
        public void Graph()
        {
            var plotString = new StringBuilder();
            var legendString = new StringBuilder();

            plotString.Append("plot(");
            legendString.Append("legend(");

            for (int i = 0; i < _graphList.Count; i++ )
                _graphList[i].SetGraph(_matlab, i, ref plotString, ref legendString);

            plotString.Remove(plotString.Length - 1, 1);
            plotString.Append(")");

            legendString.Remove(legendString.Length - 1, 1);
            legendString.Append(")");

            _matlab.Execute(plotString.ToString());

            if (_graphList.Count == 1)
            {
                _matlab.Execute("xlabel('" + _graphList[0].XAxisName + "')");
                _matlab.Execute("ylabel('" + _graphList[0].YAxisName + "')");
            }

            else
            {
                _matlab.Execute(legendString.ToString());
            }
        }

        /// <summary>
        /// AddGraph
        /// Adds a 2D graph to the GraphList.
        /// </summary>
        /// <param name="graph">The graph.</param>
        public void AddGraph(MyTwoDGraph graph)
        {
            _graphList.Add(graph);
        }

        public void RemoveGraph(MyTwoDGraph graph)
        {
            _graphList.Remove(graph);
        }

        /// <summary>
        /// EditGraph
        /// 
        /// Edits the Color, LineStyle, or Legend of the graph.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="property"></param>
        /// <param name="change"></param>
        public void EditGraph(int graph, Constants.TwoDGraphProperty property, string change)
        {
            _graphList[graph].EditGraph(property, change);
        }
    }
}
