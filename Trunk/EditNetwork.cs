using System.Windows.Forms;
using FANN.Net;

namespace QuickMotorV2
{
    public partial class EditNetwork : Form
    {
        private NeuralNetwork _net;

        public NeuralNetwork Net
        {
            set
            {
                _net = value;

                _txtLearningRate.Text = _net.Net.GetLearningRate().ToString();
                _txtLearningMomentum.Text = _net.Net.GetLearningMomentum().ToString();
                _txtActSteepHidden.Text = _net.Net.GetActivationSteepness(1, 0).ToString();
                _txtActSteepOutput.Text =
                    _net.Net.GetActivationSteepness((int) _net.Net.GetNumLayers() - 1, 0).ToString();
                _txtMaxInput.Text = _net.MaxIterations.ToString();
                _txtMinInput.Text = _net.MinInputScale.ToString();
                _txtMaxInput.Text = _net.MaxInputScale.ToString();
                _txtMinOutput.Text = _net.MinOutputScale.ToString();
                _txtMaxOutput.Text = _net.MaxOutputScale.ToString();
                _txtMaxIter.Text = _net.MaxIterations.ToString();

                _txtError.Text = _net.Error.ToString();

                _cmbActivationFunctionHidden.SelectedItem = _net.Net.GetActivationFunction(1, 0).ToString();
                _cmbActivationFunctionOutput.SelectedItem =
                    _net.Net.GetActivationFunction((int) _net.Net.GetNumLayers() - 1, 0).ToString();

                _cmbStopFunction.SelectedItem = _net.Net.GetTrainStopFunction().ToString();
                _cmbTrainingAlgorithm.SelectedItem = _net.Net.GetTrainingAlgorithm().ToString();

                foreach (var layer in _net.HiddenArray)
                {
                    _hiddenLayersDataGridView.Rows.Add(new DataGridViewRow());
                    _hiddenLayersDataGridView[0, _hiddenLayersDataGridView.Rows.Count - 2].Value = layer;
                }
            }

            get { return _net; }
        }

        public EditNetwork()
        {
            InitializeComponent();
        }

        private void _btnRetrain_Click(object sender, System.EventArgs e)
        {
            Update();
        }

        private new void Update()
        {
            float learningRate;
            float learningMom;
            float actSteepHid;
            float actSteepOut;

            ActivationFunction hidden;
            ActivationFunction output;

            StopFunction stop;
            TrainingAlgorithm trainAlg;

            uint maxIt;

            float minIn;
            float maxIn;
            float minOut;
            float maxOut;

            var hiddenLayers = new uint[_hiddenLayersDataGridView.Rows.Count - 1];

            if (!float.TryParse(_txtLearningRate.Text, out learningRate))
            {
                _errorProvider.SetError(_txtLearningRate, "Please Enter a valid number");
                return;
            }
            if (!float.TryParse(_txtLearningMomentum.Text, out learningMom))
            {
                _errorProvider.SetError(_txtLearningMomentum, "Please Enter a valid number");
                return;
            }
            if (!float.TryParse(_txtActSteepHidden.Text, out actSteepHid))
            {
                _errorProvider.SetError(_txtActSteepHidden, "Please Enter a valid number");
                return;
            }
            if (!float.TryParse(_txtActSteepOutput.Text, out actSteepOut))
            {
                _errorProvider.SetError(_txtActSteepOutput, "Please Enter a valid number");
                return;
            }
            if (!uint.TryParse(_txtMaxIter.Text, out maxIt))
            {
                _errorProvider.SetError(_txtMaxIter, "Please Enter a valid number");
                return;
            }
            if (!float.TryParse(_txtMinInput.Text, out minIn))
            {
                _errorProvider.SetError(_txtMinInput, "Please Enter a valid number");
                return;
            }
            if (!float.TryParse(_txtMaxInput.Text, out maxIn))
            {
                _errorProvider.SetError(_txtMaxInput, "Please Enter a valid number");
                return;
            }
            if (!float.TryParse(_txtMinOutput.Text, out minOut))
            {
                _errorProvider.SetError(_txtMinOutput, "Please Enter a valid number");
                return;
            }
            if (!float.TryParse(_txtMaxOutput.Text, out maxOut))
            {
                _errorProvider.SetError(_txtMaxOutput, "Please Enter a valid number");
                return;
            }
            if (!ActivationFunction.TryParse(_cmbActivationFunctionHidden.SelectedItem.ToString(), out hidden))
            {
                _errorProvider.SetError(_cmbActivationFunctionHidden, "Please choose a valid function");
                return;
            }
            if (!ActivationFunction.TryParse(_cmbActivationFunctionOutput.SelectedItem.ToString(), out output))
            {
                _errorProvider.SetError(_cmbActivationFunctionOutput, "Please choose a valid function");
                return;
            }
            if (!StopFunction.TryParse(_cmbStopFunction.SelectedItem.ToString(), out stop))
            {
                _errorProvider.SetError(_cmbStopFunction, "Please choose a valid function");
                return;
            }
            if (!TrainingAlgorithm.TryParse(_cmbTrainingAlgorithm.SelectedItem.ToString(), out trainAlg))
            {
                _errorProvider.SetError(_cmbTrainingAlgorithm, "Please choose a valid algorithm");
                return;
            }

            for (int i = 0; i < _hiddenLayersDataGridView.Rows.Count - 1; i++)
            {
                uint temp;
                if (!uint.TryParse(_hiddenLayersDataGridView[0, i].Value.ToString(), out temp))
                {
                    _errorProvider.SetError(_hiddenLayersDataGridView, "Please enter a valid number");
                    return;
                }

                hiddenLayers[i] = temp;
            }

            _errorProvider.SetError(_txtLearningRate, "");
            _errorProvider.SetError(_txtLearningMomentum, "");
            _errorProvider.SetError(_txtActSteepHidden, "");
            _errorProvider.SetError(_txtActSteepOutput, "");
            _errorProvider.SetError(_txtMaxIter, "");
            _errorProvider.SetError(_txtMinInput, "");
            _errorProvider.SetError(_txtMaxInput, "");
            _errorProvider.SetError(_txtMinOutput, "");
            _errorProvider.SetError(_txtMaxOutput, "");
            _errorProvider.SetError(_hiddenLayersDataGridView, "");
            _errorProvider.SetError(_cmbActivationFunctionHidden, "");
            _errorProvider.SetError(_cmbActivationFunctionOutput, "");
            _errorProvider.SetError(_cmbStopFunction, "");
            _errorProvider.SetError(_cmbTrainingAlgorithm, "");

            Cursor = Cursors.WaitCursor;
            _net = new NeuralNetwork(learningRate, learningMom, hiddenLayers, actSteepHid, actSteepOut, hidden, output,
                                     stop, 1, trainAlg, _net.Data, maxIt, maxIn, minIn, maxOut, minOut, _net.IsFlux,
                                     _net.Phase, _net.StartAngle, _net.EndAngle);

            _txtError.Text = _net.Error.ToString();

            Cursor = Cursors.Default;
        }

        private void _btnViewLog_Click(object sender, System.EventArgs e)
        {
            using (var form = new LogForm())
            {
                form.Log = _net.Log;
                form.ShowDialog();

            }
        }

        private void _btnPlot_Click(object sender, System.EventArgs e)
        {
            using (var form = new PlotForm())
            {
                
                form.Net = _net;
                form.ShowDialog();
            }
        }

        private void _txtCancel_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void _btnOk_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
