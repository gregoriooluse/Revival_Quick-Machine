using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class PlotForm : Form
    {
        public String Name { get; set; }
        public NeuralNetwork Net
        {
            get { return _net; }
            set
            {
                _net = value;

                double[][] inputs = _net.Data.Input;
                double[] current = new double[inputs.Length];
                double[] angle = new double[inputs.Length];

                for (int i = 0; i < inputs.Length; i++)
                {
                    current[i] = inputs[i][0];
                    angle[i] = inputs[i][1];
                }

                _txtMaxCurrent.Text = current.Max().ToString();
                _txtMinCurrent.Text = current.Min().ToString();
                _txtMaxAngle.Text = angle.Max().ToString();
                _txtMinAngle.Text = angle.Min().ToString();
                _txtIncCurrent.Text = ".7";
                _txtIncAngle.Text = ".7";
            }
        }
        
        /// <summary>
        /// Matlab application that is used to create the graph
        /// </summary>
        private readonly MLApp.MLApp _matlab;

        private NeuralNetwork _net;

        public PlotForm()
        {
            InitializeComponent();
            _matlab = new MLApp.MLApp();
        }

        private void _btnExportOrig_Click(object sender, EventArgs e)
        {
            var input = Net.Data.Input;
            var output = Net.Data.Output;
            
            var m = new double[input.Length][];
            
            for (int i = 0; i < input.Length; i++)
                m[i] = new [] {input[i][0], input[i][1], output[i][0]};

            Plot(m, input.Length);
            _matlab.Execute(@"xlabel('Current')");
            _matlab.Execute(@"ylabel('Angle')");
            if (_net.IsFlux)
                _matlab.Execute(@"zlabel('Flux')");
            else
                _matlab.Execute(@"zlabel('Torque')");
        }

        private void _btnExportNN_Click(object sender, EventArgs e)
        {
            double minCurrent;
            double maxCurrent;
            double incCurrent;
            double minAngle;
            double maxAngle;
            double incAngle;

            if (!double.TryParse(_txtMinCurrent.Text, out minCurrent))
            {
                _errorProvider.SetError(_txtMinCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMaxCurrent.Text, out maxCurrent))
            {
                _errorProvider.SetError(_txtMaxCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtIncCurrent.Text, out incCurrent))
            {
                _errorProvider.SetError(_txtIncCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMinAngle.Text, out minAngle))
            {
                _errorProvider.SetError(_txtMinAngle, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMaxAngle.Text, out maxAngle))
            {
                _errorProvider.SetError(_txtMaxAngle, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtIncAngle.Text, out incAngle))
            {
                _errorProvider.SetError(_txtIncAngle, "Please enter a valid number");
                return;
            }

            _errorProvider.SetError(_txtMinCurrent, "");
            _errorProvider.SetError(_txtMaxCurrent, "");
            _errorProvider.SetError(_txtIncCurrent, "");
            _errorProvider.SetError(_txtMaxAngle, "");
            _errorProvider.SetError(_txtMinAngle, "");
            _errorProvider.SetError(_txtIncAngle, "");

            var m = new List<double[]>();

            for (double i = minCurrent; i < maxCurrent; i += incCurrent)
            {
                for (double j = minAngle; j < maxAngle; j += incAngle)
                    m.Add(new [] {i, j, Net.Run(new[] {i, j})});
            }

            Plot(m.ToArray(), m.Count);
            _matlab.Execute(@"xlabel('Current')");
            _matlab.Execute(@"ylabel('Angle')");

            if(_net.IsFlux)
            _matlab.Execute(@"zlabel('Flux')");
            else
            _matlab.Execute(@"zlabel('Torque')");
        }

        private void Plot(double[][] m, int length)
        {
            List<double> x = new List<double>();
            List<double> xImag = new List<double>();

            List<double> y = new List<double>();
            List<double> yImag = new List<double>();
            
            x.Add(m[0][0]);
            xImag.Add(0);
            int j = 1;

            for (int i = 1; i < length; i++)
            {
                if (m[i-1][0] != m[i][0])
                {
                    x.Add(m[i][0]);
                    xImag.Add(0);
                    j = j + 1;
                }
            }

            for (int i = 0; i < length/x.Count; i++)
            {
                y.Add(m[i][1]);
                yImag.Add(0);            
            }

            double[,] test = new double[length,3];
            double[,] imag = new double[length,3];
            for (int i = 0; i < length; i++)
            {
                test[i, 0] = m[i][0];
                test[i, 1] = m[i][1];
                test[i, 2] = m[i][2];
                
                imag[i, 0] = 0;
                imag[i, 1] = 0;
                imag[i, 2] = 0;
            }
            
            _matlab.PutFullMatrix("M", "base", test, imag);
            _matlab.PutFullMatrix("X", "base", x.ToArray(), xImag.ToArray());
            _matlab.PutFullMatrix("Y", "base", y.ToArray(), yImag.ToArray());

            _matlab.Execute("Z = reshape(M(:,3), length(Y), length(X))");
            _matlab.Execute("surf(X,Y,Z)");
        }

        private void _btnPlotBoth_Click(object sender, EventArgs e)
        {
            double minCurrent;
            double maxCurrent;
            double incCurrent;
            double minAngle;
            double maxAngle;
            double incAngle;

            if (!double.TryParse(_txtMinCurrent.Text, out minCurrent))
            {
                _errorProvider.SetError(_txtMinCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMaxCurrent.Text, out maxCurrent))
            {
                _errorProvider.SetError(_txtMaxCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtIncCurrent.Text, out incCurrent))
            {
                _errorProvider.SetError(_txtIncCurrent, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMinAngle.Text, out minAngle))
            {
                _errorProvider.SetError(_txtMinAngle, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtMaxAngle.Text, out maxAngle))
            {
                _errorProvider.SetError(_txtMaxAngle, "Please enter a valid number");
                return;
            }
            if (!double.TryParse(_txtIncAngle.Text, out incAngle))
            {
                _errorProvider.SetError(_txtIncAngle, "Please enter a valid number");
                return;
            }

            _errorProvider.SetError(_txtMinCurrent, "");
            _errorProvider.SetError(_txtMaxCurrent, "");
            _errorProvider.SetError(_txtIncCurrent, "");
            _errorProvider.SetError(_txtMaxAngle, "");
            _errorProvider.SetError(_txtMinAngle, "");
            _errorProvider.SetError(_txtIncAngle, "");

            var m = new List<double[]>();

            for (double i = minCurrent; i < maxCurrent; i += incCurrent)
            {
                for (double j = minAngle; j < maxAngle; j += incAngle)
                    m.Add(new [] {i, j, Net.Run(new[] {i, j})});
            }
            
            _matlab.Execute("ax1 = subplot(1,2,1)");
            Plot(m.ToArray(), m.Count);
            _matlab.Execute(@"xlabel('Current')");
            _matlab.Execute(@"ylabel('Angle')");
            _matlab.Execute(_net.IsFlux ? @"zlabel('Flux NN')" : @"zlabel('Torque NN')");

            var input = Net.Data.Input;
            var output = Net.Data.Output;
            
            var m2 = new double[input.Length][];
            
            for (int i = 0; i < input.Length; i++)
                m2[i] = new [] {input[i][0], input[i][1], output[i][0]};

            _matlab.Execute("ax2 = subplot(1,2,2)");
            Plot(m2, input.Length);
            _matlab.Execute(@"xlabel('Current')");
            _matlab.Execute(@"ylabel('Angle')");
            _matlab.Execute(_net.IsFlux ? @"zlabel('Flux Orig')" : @"zlabel('Torque Orig')");
            _matlab.Execute(@"Link = linkprop([ax1, ax2], {'CameraUpVector','CameraPosition'})");
        }
    }
}
