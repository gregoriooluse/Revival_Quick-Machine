using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class FolderFilesUserControl : UserControl
    {
        private DefaultFolderFiles _folderFiles;

        public FolderFilesUserControl()
        {
            InitializeComponent();
        }

        public string TransSolFile
        {
            get { return _transientSolFile.FileName; }
        }

        public string ScriptFile
        {
            get { return _scriptOpenFolder.File; }
        }

        public string ScriptFolder
        {
            get { return _scriptOpenFolder.DefaultFolder; }
        }

        public string ScriptName
        {
            get { return _scriptOpenFolder.DefaultFileName; }
        }


        public string ResultsFolder
        {
            get { return _resultsOpenFolder.DefaultFolder; }
        }

        public string ResultsName
        {
            get { return _resultsOpenFolder.DefaultFileName; }
        }

        public string ResultsFile
        {
            get { return _resultsOpenFolder.File; }
        }

        public string SolutionsFile
        {
            get { return _solutionOpenFolder.File; }
        }


        public string SolutionFolder
        {
            get { return _solutionOpenFolder.DefaultFolder; }
        }

        public string SoltionName
        {
            get { return _solutionOpenFolder.DefaultFileName; }
        }

        public string CombinedResultsFile
        {
            get { return _combinedResultsOpenFile.FileName; }
        }

        public string FemmExe
        {
            get { return _femmProgramFile.FileName; }
        }

        public DefaultFolderFiles FolderFiles
        {
            set
            {
                _folderFiles = value;

                _solutionOpenFolder.DefaultFolder = _folderFiles.FemmMotorFolder;
                _solutionOpenFolder.DefaultFileName = _folderFiles.MotorName;
                _scriptOpenFolder.DefaultFileName = _folderFiles.ScriptName;
                _scriptOpenFolder.DefaultFolder = _folderFiles.FemmScriptFolder;
                _resultsOpenFolder.DefaultFileName = _folderFiles.ResultName;
                _resultsOpenFolder.DefaultFolder = _folderFiles.FemmResultsFolder;
                _combinedResultsOpenFile.DefaultFile = _folderFiles.CombinedFile;
                _transientSolFile.DefaultFile = _folderFiles.TransFile;
                _femmProgramFile.DefaultFile = _folderFiles.FemmExe;
            }
        }

        public bool ValidateFiles()
        {
            if (_resultsOpenFolder.File == string.Empty)
                return false;

            if (_solutionOpenFolder.File == string.Empty)
                return false;

            if (_scriptOpenFolder.File == string.Empty)
                return false;

            if (_combinedResultsOpenFile.FileName == string.Empty)
                return false;
            if (_transientSolFile.FileName == string.Empty)
                return false;

            return true;
        }

        public bool SetDefault()
        {
            if (!_solutionOpenFolder.Validate())
                return false;

            if (!_resultsOpenFolder.Validate())
                return false;

            if (!_scriptOpenFolder.Validate())
                return false;

            if (!_combinedResultsOpenFile.Validate())
                return false;

            if (!_transientSolFile.Validate())
                return false;

            if (!_femmProgramFile.Validate())
                return false;

            _folderFiles.FemmMotorFolder = _solutionOpenFolder.DefaultFolder;
            _folderFiles.MotorName = _solutionOpenFolder.DefaultFileName;
            _folderFiles.ScriptName = _scriptOpenFolder.DefaultFileName;
            _folderFiles.FemmScriptFolder = _scriptOpenFolder.DefaultFolder;
            _folderFiles.ResultName = _resultsOpenFolder.DefaultFileName;
            _folderFiles.FemmResultsFolder = _resultsOpenFolder.DefaultFolder;
            _folderFiles.CombinedFile = _combinedResultsOpenFile.DefaultFile;
            _folderFiles.TransFile = _transientSolFile.DefaultFile;
            _folderFiles.FemmExe = _femmProgramFile.DefaultFile;

            return true;
        }
    }
}