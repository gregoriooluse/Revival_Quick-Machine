using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace QuickMotorV2
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainUnhandledException;
            Application.ThreadException += ApplicationThreadException;

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        /// <summary>
        /// Handles the UnhandledException event of the CurrentDomain control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.UnhandledExceptionEventArgs"/> instance containing the event data.</param>
        private static void CurrentDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var ex = (Exception) e.ExceptionObject;

                using (var file = new StreamWriter("ErrorLog.txt", true))
                {
                    file.WriteLine("<UnHandled>");
                    file.WriteLine(DateTime.Now.ToShortDateString());
                    file.WriteLine(DateTime.Now.ToShortTimeString());
                    file.WriteLine();
                    file.WriteLine(ex.ToString());
                    file.WriteLine();
                    file.WriteLine();

                    MessageBox.Show(ex.Message, @"Error", MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
            finally
            {
                Application.Exit();
            }
        }

        /// <summary>
        /// Handles the ThreadException event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Threading.ThreadExceptionEventArgs"/> instance containing the event data.</param>
        private static void ApplicationThreadException(Object sender, ThreadExceptionEventArgs e)
        {
            try
            {
                Exception ex = e.Exception;

               string USER_FOLDER =
                   Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Quick Machine"),
                         "ProgramFiles\\");

                using (var file = new StreamWriter(USER_FOLDER + "ErrorLog.txt", true))
                {
                    file.WriteLine("<UnHandled>");
                    file.WriteLine(DateTime.Now.ToShortDateString());
                    file.WriteLine(DateTime.Now.ToShortTimeString());
                    file.WriteLine();
                    file.WriteLine(ex.ToString());
                    file.WriteLine();
                    file.WriteLine();

                    MessageBox.Show(ex.Message, @"Error", MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            }
            finally
            {
                Application.Exit();
            }
        }
    }
}