using System;
using System.IO;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public class DefaultFolderFiles
    {
        private string _transFile;
        private string _combinedFile;
        private string _femmExe;
        private string _femmMotorFolder;
        private string _femmResultsFolder;
        private string _femmScriptFolder;
        private string _motorName;
        private string _resultName;
        private string _scriptName;

        public DefaultFolderFiles()
        {
            SetDefaults();
        }

        public string TransFile
        {
            get { return _transFile; }
            set { _transFile = value; }
        }

        public string FemmMotorFolder
        {
            get { return _femmMotorFolder; }
            set { _femmMotorFolder = value; }
        }

        public string MotorName
        {
            get { return _motorName; }
            set { _motorName = value; }
        }

        public string FemmScriptFolder
        {
            get { return _femmScriptFolder; }
            set { _femmScriptFolder = value; }
        }

        public string ScriptName
        {
            get { return _scriptName; }
            set { _scriptName = value; }
        }

        public string FemmResultsFolder
        {
            get { return _femmResultsFolder; }
            set { _femmResultsFolder = value; }
        }

        public string ResultName
        {
            get { return _resultName; }
            set { _resultName = value; }
        }

        public string CombinedFile
        {
            get { return _combinedFile; }
            set { _combinedFile = value; }
        }

        public string FemmExe
        {
            get { return _femmExe; }
            set { _femmExe = value; }
        }

        private void SetDefaults()
        {
            string[] defaultFileFolders;

            using (var reader = new StreamReader(Constants.DEFAULT_FILE_FOLDER_NAME))
                defaultFileFolders = reader.ReadToEnd().Split('\n');

            string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);

            _femmMotorFolder = defaultFileFolders[0].Trim().Replace("[ufile]", userFolder);
            _motorName = defaultFileFolders[1].Trim();
            _femmScriptFolder = defaultFileFolders[2].Trim().Replace("[ufile]", userFolder);
            _scriptName = defaultFileFolders[3].Trim();
            _femmResultsFolder = defaultFileFolders[4].Trim().Replace("[ufile]", userFolder);
            _resultName = defaultFileFolders[5].Trim();
            _combinedFile = defaultFileFolders[6].Trim().Replace("[ufile]", userFolder);
            _transFile = defaultFileFolders[7].Trim().Replace("[ufile]", userFolder);
            _femmExe = defaultFileFolders[8].Trim();

            string error = Validate();

            if (error != string.Empty)
            {
                MessageBox.Show(error);

                using (var form = new DefaultFolderFilesForm(this, false))
                {
                    form.ShowDialog();
                }
            }
        }

        public string ValidateFull()
        {
            if (_motorName == string.Empty)
                return "Motor Name is empty";

            if (_resultName == string.Empty)
                return "Results name is empty";

            if (_scriptName == string.Empty)
                return "Script name is empty";

            return Validate();
        }

        public string Validate()
        {
            if (!Directory.Exists(_femmMotorFolder))
            {
                try
                {
                    Directory.CreateDirectory(_femmMotorFolder);
                }
                catch (Exception)
                {
                    return "Unable to find or create default femm motor folder";
                }
            }

            if (!Directory.Exists(_scriptName))
            {
                try
                {
                    Directory.CreateDirectory(_femmScriptFolder);
                }
                catch (Exception)
                {
                    return "Unable to find or create default femm scripts folder";
                }
            }

            if (!Directory.Exists(_femmResultsFolder))
            {
                try
                {
                    Directory.CreateDirectory(_femmScriptFolder);
                }
                catch (Exception)
                {
                    return "Unable to find or create default femm results folder";
                }
            }

            if (!File.Exists(_combinedFile))
            {
                if (_combinedFile.LastIndexOf("\\") == -1 || !Directory.Exists(_combinedFile.Remove(_combinedFile.LastIndexOf('\\'))))
                {
                    return "Unable to find or create default combined results file";
                }
            }
                        
            if (!File.Exists(_transFile))
            {
                if (_transFile.LastIndexOf("\\") == -1 || !Directory.Exists(_transFile.Remove(_transFile.LastIndexOf('\\'))))
                {
                    return "Unable to find or create default transient solution file";
                }
            }

            if (_femmExe.LastIndexOf("\\") == -1 || !File.Exists(_femmExe))
            {
                return "Unable to find Femm Program";
            }

            return string.Empty;
        }
    }
}