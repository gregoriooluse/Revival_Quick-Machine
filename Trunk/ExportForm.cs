using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class ExportForm : Form
    {

        public NeuralNetwork Net { get; set; }
        
        public ExportForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void _btnExportOrig_Click(object sender, EventArgs e)
        {
            if(_openFileOrig.FileName != "")
            {
                double[][] input = Net.Data.Input;
                double[][] output = Net.Data.Output;

                using(StreamWriter writer = new StreamWriter(_openFileOrig.FileName))
                {
                    for(int i =0 ; i < input.Length; i++)
                        writer.WriteLine(input[i][0] + ", " + input[i][1] + ", " + output[i][0]);

                    MessageBox.Show("Export Finished");
                }
            }
        }

        private void _btnExportNN_Click(object sender, EventArgs e)
        {
            if(_openFileNN.FileName != "")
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


                using (StreamWriter writer = new StreamWriter(_openFileNN.FileName))
                {
                    for (double i = minCurrent; i < maxCurrent; i += incCurrent)
                    {
                        for (double j = minAngle; j < maxAngle; j += incAngle)
                            writer.WriteLine(i + ", " + j + ", " + Net.Run(new []{i,j}));
                    }
                }

                MessageBox.Show("Export Finished");
            }

            else
            {
                _errorProvider.SetError(_openFileOrig, "Please enter a valid file");
            }
        }
    }
}
