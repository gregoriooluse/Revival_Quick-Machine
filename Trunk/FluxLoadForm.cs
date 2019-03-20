using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FANN.Net;

namespace QuickMotorV2
{
    public partial class FluxLoadForm : Form
    {
        private string[] _data;
        private string[] _header;

        public double Start { get; set; }
        public double End { get; set; }
        public char Phase { get; set; }

        public FluxLoadForm()
        {
            InitializeComponent();
            _phaseFluxDataGridView.Rows.Add();
            _phaseFluxDataGridView[_indexDataGridVeiwColumn.Index,0].Value = "Current";
            _phaseFluxDataGridView.Rows.Add();
            _phaseFluxDataGridView[_indexDataGridVeiwColumn.Index,1].Value = "Angle";
            _phaseFluxDataGridView.Rows.Add();
            _phaseFluxDataGridView[_indexDataGridVeiwColumn.Index,2].Value = "Flux";
            _phaseFluxDataGridView.Rows.Add();
            _phaseFluxDataGridView[_indexDataGridVeiwColumn.Index,3].Value = "Torque";
        }

        public TrainingData[] Data
        {
            get
            {
                var trainingData = new TrainingData[2];

                uint numInput = 2;
                uint numOutput = 1;

                int currIndex = Array.IndexOf(_header,
                                              _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 0].Value.ToString());
                int angleIndex = Array.IndexOf(_header,
                                               _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 1].Value.ToString
                                                   ());
                int fluxIndex = Array.IndexOf(_header,
                                              _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 2].Value.ToString());
                int torqueIndex = Array.IndexOf(_header,
                                                _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 3].Value
                                                                                                          .ToString());

                Phase = _header[fluxIndex][_header[fluxIndex].Length - 1];

                Start = -1;
                End = 0;

                var input = new List<double[]>();
                var output = new List<double[]>();
                var outputT = new List<double[]>();

                for (int i = 1; i < _data.Length; i++)
                {
                    var inp = new double[2];
                    var outp = new double[1];
                    var outt = new double[1];
                    
                    string[] line = _data[i].Trim().Split(new[] {','});

                    for (int w = 0; w < line.Length; w++)
                        line[w] = line[w].Trim();

                    if (line[0] == "")
                        continue;

                    try
                    {
                        inp[0] = double.Parse(line[currIndex]);
                        inp[1] = double.Parse(line[angleIndex]);
                        outp[0] = double.Parse(line[fluxIndex]);
                        outt[0] = -1*double.Parse(line[torqueIndex]);

                        if (Start == -1)
                            Start = inp[1];
                        End = inp[1];

                        input.Add(inp);
                        output.Add(outp);
                        outputT.Add(outt);
                    }
                    catch (ArgumentException)
                    {
                        MessageBox.Show("Unable to parse file");
                        return trainingData;
                    }
                }

                trainingData[0] = new TrainingData();
                trainingData[0].SetTrainData((uint) input.Count, numInput, input.ToArray(), numOutput, output.ToArray());

                trainingData[1] = new TrainingData();
                trainingData[1].SetTrainData((uint) input.Count, numInput, input.ToArray(), numOutput, outputT.ToArray());


                return trainingData;
            }
        }

        public string FileName
        {
            set
            {
                using (var reader = new StreamReader(value))
                {
                    string file = reader.ReadToEnd();

                    string[] lines = file.Split(new[] {'\n'});

                    _header = lines[0].Split(new[] {','});

                    for (int i = 0; i < _header.Length; i++)
                        _header[i] = _header[i].Trim();

                    for (int j = 0; j < _phaseFluxDataGridView.RowCount; j++)
                    {
                        ((DataGridViewComboBoxCell) _phaseFluxDataGridView
                                                        [_headerDataGridViewColumn.Index, j]).Items.AddRange(_header);

                        _phaseFluxDataGridView[_headerDataGridViewColumn.Index, j].Value = _header[0];
                    }

                    for (int i = 0; i < _header.Length; i++)
                    {
                        Match match = Regex.Match(_header[i], @"Phase[A-Z]");

                        if (match.Success)
                            _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 0].Value = _header[i];

                        if (_header[i] == "Angle")
                            _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 1].Value = _header[i];

                        match = Regex.Match(_header[i], @"Flux");

                        if (match.Success)
                            _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 2].Value = _header[i];

                        if (_header[i] == "Torque")
                            _phaseFluxDataGridView[_headerDataGridViewColumn.Index, 3].Value = _header[i];
                    }

                    _data = lines;
                }
            }
        }

        private void _btnOk_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in _phaseFluxDataGridView.Rows)
            {
                if (row.Cells[1].Value == null)
                {
                    _errorProvider.SetError(_phaseFluxDataGridView, "Please choose a valid data column");
                    return;
                }
            }

            _errorProvider.SetError(_phaseFluxDataGridView, "");

            DialogResult = DialogResult.OK;
            Close();
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}