using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FANN.Net;
using System.Linq;

namespace QuickMotorV2
{    
    public class NeuralNetwork
    {
        private TrainingData _data;
        private StringBuilder _log;

        public bool IsFlux { get; set; }
        public double StartAngle { get; set; }
        public double EndAngle { get; set; }
        public char Phase { get; set; }
        public double MinInput { get; set; }
        public double MaxInput { get; set; }
        public double MinOutput { get; set; }
        public double MaxOutput { get; set; }

        public double MinInputScale { get; set; }
        public double MaxInputScale { get; set; }
        public double MinOutputScale { get; set; }
        public double MaxOutputScale { get; set; }

        public uint[] HiddenArray { get; set; }

        public uint MaxIterations { get; set; }

        public NeuralNet Net { get; set; }

        public double Error { get; set; }

        public string Log
        {
            get { return _log.ToString(); }
        }
        
        public double GetMaxInput(int input)
        {
            return _data.Input[input].Max();
        }

        public double GetMinInput(int input)
        {
            return _data.Input[input].Min();
        }

        public double GetMaxOutput(int output)
        {
            return _data.Output[output].Max();
        }

        public double GetMinOutput(int output)
        {
            return _data.Output[output].Min();
        }

        public TrainingData Data
        {
            get { return _data; }
        }
        
        public void Load(String net)
        {
            String[] n = net.Split('*');

            string[] lines = n[0].Split('\n');

            int index = 0;
            Error = double.Parse(lines[index++].Trim());
            IsFlux = bool.Parse(lines[index++].Trim());
            StartAngle = double.Parse(lines[index++].Trim());
            EndAngle = double.Parse(lines[index++].Trim());
            Phase = char.Parse(lines[index++].Trim());
            MinInput = double.Parse(lines[index++].Trim());
            MaxInput = double.Parse(lines[index++].Trim());
            MinOutput = double.Parse(lines[index++].Trim());
            MaxOutput = double.Parse(lines[index++].Trim());
            MinInputScale = double.Parse(lines[index++].Trim());
            MaxInputScale = double.Parse(lines[index++].Trim());
            MinOutputScale = double.Parse(lines[index++].Trim());
            MaxOutputScale = double.Parse(lines[index++].Trim());

            string[] hidden = lines[index++].Trim().Split(' ');
            HiddenArray = new uint[hidden.Length];

            for (int i = 0; i < hidden.Length; i++)
                HiddenArray[i] = UInt32.Parse(hidden[i]);

            MaxIterations = UInt32.Parse(lines[index++].Trim());

            _log = new StringBuilder();
            _log.Append(n[1]);
            
            string fileName = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + ".TestNetDataToLoad.";
            using (StreamWriter w = new StreamWriter(fileName + "TD_Temp"))
                w.Write(n[2].Trim());
                        
            _data = new TrainingData();
            _data.ReadTrainFromFile(fileName + "TD_Temp");

            using (StreamWriter w = new StreamWriter(fileName + "Net_Temp"))
                w.Write(n[3].Trim());
                        
            Net = new NeuralNet();
            Net.CreateFromFile(fileName + "Net_Temp");
            
            File.Delete(fileName + "TD_Temp");
            File.Delete(fileName + "Net_Temp");
        }

        public String Save()
        {
            string fileName = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + ".TestNetDataToSave.";
            StringBuilder builder = new StringBuilder();

            Data.SaveTrain(fileName + "TD_Temp");
            Net.Save(fileName + "Net_Temp");

            builder.AppendLine(Error.ToString());
            builder.AppendLine(IsFlux.ToString());
            builder.AppendLine(StartAngle.ToString());
            builder.AppendLine(EndAngle.ToString());
            builder.AppendLine(Phase.ToString());
            builder.AppendLine(MinInput.ToString());
            builder.AppendLine(MaxInput.ToString());
            builder.AppendLine(MinOutput.ToString());
            builder.AppendLine(MaxOutput.ToString());
            builder.AppendLine(MinInputScale.ToString());
            builder.AppendLine(MaxInputScale.ToString());
            builder.AppendLine(MinOutputScale.ToString());
            builder.AppendLine(MaxOutputScale.ToString());
            for (int i = 0; i < HiddenArray.Length - 1; i++)
                builder.Append(HiddenArray[i] + " ");
            builder.AppendLine(HiddenArray[HiddenArray.Length - 1].ToString());
            builder.AppendLine(MaxIterations.ToString());
            builder.AppendLine("*");
            builder.AppendLine(Log);
            
            using(StreamReader reader = new StreamReader(fileName+"TD_Temp"))
            {
                builder.AppendLine("*");
                builder.AppendLine(reader.ReadToEnd());
            }

            using(StreamReader reader = new StreamReader(fileName+"Net_Temp"))
            {
                builder.AppendLine("*");
                builder.AppendLine(reader.ReadToEnd());
            }
            
            File.Delete(fileName + "TD_Temp");
            File.Delete(fileName + "Net_Temp");

            return builder.ToString();
        }

        public double DRun(double[] inputsC, double[] inputsP, int x)
        {
            double valueC = Run(inputsC);
            double valueP = Run(inputsP);

            if (inputsP[x] == inputsC[x])
                return 0;

            return (valueC - valueP)/(inputsC[x] - inputsP[x]);
        }
        
        public double DRun(double[] inputs, int x)
        {
            double delta = 1;
            double diff = 2;
            double curr = Double.MaxValue;

            while (Math.Abs(diff - 1) > 0.0001)
            {
                double last = curr;

                curr = DRun(inputs, x, delta);

                delta /= 2;
                diff = Math.Min(curr, last)/Math.Max(curr, last);
            }

            return curr;
        }

        public double DRun(double[] inputsT, int x, double delta)
        {
             double[] inputs = new double[inputsT.Length];

            for (int i = 0; i < inputsT.Length; i++)
                inputs[i] = inputsT[i];

            inputs[x] += delta;

            double sum = Run(inputs);

            inputs[x] -= 2*delta;

            sum -= Run(inputs);

            return sum/(2.0*delta);
        }

        public double Run (double [] inputsT)
        {
            double[] inputs = new double[inputsT.Length];

            for (int i = 0; i < inputsT.Length; i++)
                inputs[i] = inputsT[i];

                for (int i = 0; i < inputs.Length; i++)
                {
                    inputs[i] = inputs[i] - MinInput;
                    inputs[i] = inputs[i] * (MaxInputScale - MinInputScale) / (MaxInput - MinInput);
                    inputs[i] = inputs[i] + MinInputScale;
                }

            double result = Net.Run(inputs)[0];

            result = result - MinOutputScale;
            result = result*(MaxOutput - MinOutput)/(MaxOutputScale - MinOutputScale);
            result = result + MinOutput;

            return result;
        }
        
        public NeuralNetwork()
        {
            
        }
        
        public NeuralNetwork(float learningMomentum, float learningRate, uint[] layersHidden, float activationSteepnessHidden,
                             float activationSteepnessOutput, ActivationFunction activationFunctionHidden,
                             ActivationFunction activationFunctionOutput, StopFunction stopFunction, float bitSetLimit,
                             TrainingAlgorithm trainingAlgorithm, TrainingData data, uint maxIteration, double maxInput,
                             double minInput, double maxOutput, double minOutput, bool isFlux, char phase, double startAngle, double endAngle)

        {
            var layers = new List<uint>();
            layers.Add(2);
            layers.AddRange(layersHidden);
            layers.Add(1);

            StartAngle = startAngle;
            EndAngle = endAngle;
            Phase = phase;

            HiddenArray = layersHidden;
            
            Net = new NeuralNet();
            Net.CreateStandardArray(layers.ToArray());

            Net.SetActivationFunctionHidden(activationFunctionHidden);
            Net.SetActivationFunctionOutput(activationFunctionOutput);

            Net.SetActivationSteepnessHidden(activationSteepnessHidden);
            Net.SetActivationSteepnessOutput(activationSteepnessOutput);

            Net.SetTrainStopFunction(stopFunction);
            Net.SetBitFailLimit(bitSetLimit);

            Net.SetLearningRate(learningRate);
            Net.SetLearningMomentum(learningMomentum);
            
            Net.SetTrainingAlgorithm(trainingAlgorithm);
            
            _data = data;

            MaxInputScale = maxInput;
            MinInputScale = minInput;
            MinOutputScale = minOutput;
            MaxOutputScale = maxOutput;

            MaxIterations = maxIteration;
            IsFlux = isFlux;
            Train();
        }

        public NeuralNetwork(TrainingData data, bool isFlux, char phase, double start, double end)
            : this(
                0.1f, .7f, new uint[] {5, 4, 3}, .5f, .5f, ActivationFunction.SigmoidSymmetric,
                ActivationFunction.SigmoidSymmetric, StopFunction.MSE, .35f, TrainingAlgorithm.Incremental, data, 1000,
                1, -1, 1, -1, isFlux, phase, start, end)
        {
        }

        public void ResTrain()
        {
            Train();
        }

        private void Train()
        {
            _data.SaveTrain("FluxDataTempSave.txt");

            var trainValInd = (uint)(.9*_data.Input.Length);

            var dataTrain = new TrainingData();
            dataTrain.ReadTrainFromFile("FluxDataTempSave.txt");
            dataTrain.ShuffleTrainData();
            dataTrain.SaveTrain("FluxDataTempSave.txt");
            //dataTrain.SubsetTrainData(0, trainValInd);

            var dataVal = new TrainingData();
            dataVal.ReadTrainFromFile("FluxDataTempSave.txt");
            dataVal.SubsetTrainData(trainValInd, (uint)_data.Input.Length - trainValInd);
            
            
            _log = new StringBuilder();
            _log.AppendLine("Training network.");

            MaxInput = StaticFunctions.Max(_data.Input);
            MinInput = StaticFunctions.Min(_data.Input);
            MaxOutput = StaticFunctions.Max(_data.Output);
            MinOutput = StaticFunctions.Min(_data.Output);

            dataTrain.ScaleInputTrainData(MinInputScale, MaxInputScale);
            dataTrain.ScaleOutputTrainData(MinOutputScale, MaxOutputScale);
            
            Net.InitWeights(dataTrain);

            _log.AppendLine("Max Epochs " + MaxIterations + ". "
                            + "Desired Error: " + 0);

            Net.Callback += (nn, train, maxEpochs, epochsBetweenReports, de, epochs)
                             =>
                                 {
                                     _log.AppendLine("Epochs     " + epochs + ". " + "Current Error: " +
                                                     nn.GetMSE() + "\n");
                                     return 0;
                                 };

            Net.TrainOnData(dataTrain, MaxIterations, 10, 0);

            _log.AppendLine("Testing network.");

            for (uint i = 0; i < _data.TrainingDataLength; ++i)
            {
                // Run the network on the test _data
                double calcOut = Run(_data.Input[i]);

                _log.AppendLine("testing (" + _data.Input[i][0] + ", "
                               + _data.Input[i][1] + ") -> " + calcOut
                               + ", should be " + _data.Output[i][0] + ", "
                               + "difference = "
                               + Math.Abs(calcOut - _data.Output[i][0]));
            }


            double[][] input = dataVal.Input;
            double[][] output = dataVal.Output;

            Error = 0;

            for (int i = 0; i < input.Length; i++)
                Error += Math.Pow(Run(input[i]) - output[i][0], 2);

            Error = Error/input.Length;
        }
    }
}
