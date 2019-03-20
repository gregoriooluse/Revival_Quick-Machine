using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class ApproximateArea : Form
    {

        public Motor Motor { get; set; }
        public int NumTurns { get; set; }

        public ApproximateArea()
        {
            InitializeComponent();
        }

        private void _btnApprox_Click(object sender, EventArgs e)
        {
            int numSamples;

            if (!int.TryParse(_txtAccuracy.Text, out numSamples))
                return;
            
            double min = double.MaxValue;
            
            foreach (var winding in Motor.Windings)
            {
                double area = winding.GetAreaCust(numSamples);

                if (min > area)
                    min = area;
            }

            NumTurns = (int) (min*(Motor.PercentSlotFill/100)/((Motor.WireWidth/1000)*2.54));

            _txtArea.Text = min.ToString();
            _txtNumTurns.Text = NumTurns.ToString();
        }

        private void _btnSetTurns_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();            
        }
    }
}
