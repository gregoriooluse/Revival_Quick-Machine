using System;
using System.Text;

namespace QuickMotorV2
{
    public class FemmCircuit
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FemmCircuit"/> class.
        /// </summary>
        /// <param name="isSeries">if set to <c>true</c> [is series].</param>
        /// <param name="amps">The current of the circuit</param>
        /// <param name="index">Index of circuit</param>
        /// <param name="name">Name of the circuit</param>
        public FemmCircuit(bool isSeries, double amps, int index, string name)
        {
            IsSeries = isSeries;
            AmpRe = amps;
            AmpIm = 0;
            Name = name;
            Index = index;
        }

        /// <summary>
        /// Flag set when the circuit is in series
        /// </summary>
        public bool IsSeries { get; set; }

        /// <summary>
        /// Total amps (I don't know what the re means?)
        /// </summary>
        public double AmpRe { get; set; }

        /// <summary>
        /// This is always zeros - I think this could be imaginary amps,
        /// and ampRe be the real amps?
        /// </summary>
        public double AmpIm { get; set; }

        /// <summary>
        /// Name of the circuit
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the index.
        /// </summary>
        /// <value>
        /// The index.
        /// </value>
        public int Index { get; set; }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var circuit = new StringBuilder();

            circuit.AppendLine("  <BeginCircuit>");
            circuit.AppendLine("    <CircuitName> = \"" + Name + "\"");
            circuit.AppendLine("    <TotalAmps_re> = " + AmpRe);
            circuit.AppendLine("    <TotalAmps_im> = " + AmpIm);
            circuit.AppendLine("    <CircuitType> = " + Convert.ToInt32(IsSeries));
            circuit.AppendLine("  <EndCircuit>");

            return circuit.ToString();
        }
    }
}