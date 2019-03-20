using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuickMotorV2
{

    #region Enums

    /// <summary>
    /// SelectMode for the motor pic
    /// </summary>
    public enum SelectMode
    {
        Normal = 1,
        Point,
        Block
    }

    /// <summary>
    /// Defines the indexes of the corners in the rotor
    /// lobe path array
    /// </summary>
    public enum RotorLobeCorners
    {
        InnerLeft = 0,
        OuterLeft,
        OuterRight,
        InnerRight,
    }

    /// <summary>
    /// Defines the indexes of the corners in the stator
    /// tooth path array
    /// </summary>
    public enum StatorToothCorners
    {
        OuterLeft = 0,
        MiddleLeftIn,
        MiddleLeftOut,
        InnerLeft,
        InnerRight,
        MiddleRightOut,
        MiddleRightIn,
        OuterRight
    }

    public enum StatorToothFemm
    {
        OuterLeftPoint = 0,
        MiddleLeftInPoint,
        LeftVertArc,
        MiddleLeftOutPoint,
        LeftHorArc,
        InnerLeftPoint,
        LeftTipArc,
        InnerRightPoint,
        BottomArc,
        MiddleRightOutPoint,
        RightTipArc,
        MiddleRightInPoint,
        RightHorArc,
        OuterRightPoint,
        RightVertArc
    }

    /// <summary>
    /// The corners that define the winding area around a tooth
    /// </summary>
    public enum WindingCorners
    {
        OuterLeft = 0,
        InnerLeft,
        InnerRight,
        OuterRight
    }

    /// <summary>
    /// Direction of the winding, in means the flux flows from stator
    /// to rotor.
    /// </summary>
    public enum WindingDirection
    {
        In = 0,
        Out
    }

    /// <summary>
    /// Defines the material lamination or strand
    /// </summary>
    public enum FemmMatrialLamStrand
    {
        Non = 0,
        LaminatedInPlane,
        LaminatedParallelToX,
        LaminatedParallelToY,
        MagnetWire,
        StraneddWire,
        LitzWire,
        SquareWire
    }

    /// <summary>
    /// Femm Group
    /// </summary>
    public enum FemmGroup
    {
        Boundary = 1,
        Rotor,
        Stator,
        Windings
    }

    #endregion

    public class Constants
    {
        public const double EPSILON = 0.005;
        public const double EPSILON_DOUBLE = 0.00000001;
        public const int WINDING_ACCURACY = 1000;

        public static string USER_FOLDER =
            Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Quick Machine"),
                         "ProgramFiles\\");

        public static string USER_FOLDER_SHORT = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
        public static string PROGRAM_FOLDER = Directory.GetCurrentDirectory();

        public static string DEFAULT_MATERIAL_FILE_NAME = USER_FOLDER + "DefaultMaterial.txt";
        public static string DEFAULT_MATERIAL_PATH_FILE_NAME = USER_FOLDER + "DefaultMaterialPath.txt";
        public static string SET_MATERIAL_FILE_NAME = USER_FOLDER + "SetMaterial.txt";
        public static string DEFAULT_FILE_FOLDER_NAME = USER_FOLDER + "DefaultFileFolders.txt";
        public static string DEFAULT_UNITS = USER_FOLDER + "DefaultUnits.txt";
        public static string CLEAR_MOT = USER_FOLDER + "Clear.Mot";
        public static string DEBUG_TXT = USER_FOLDER + "Debug.txt";

        public static string TEMP_EXCEL = USER_FOLDER + @"TempExcelFile.csv";


        #region Constants
                
        /// <summary>
        /// Property of a 2D graph
        /// </summary> 
        public enum TwoDGraphProperty
        {
            Color,
            LineStyle,
            Legend
        }

        /// <summary>
        /// Types of 3D graphs
        /// </summary>
        public enum GraphType
        {
            Surface,
            Contour
        }
        
        #endregion

        public static string ConvertFileNameToWorld(string fileName)
        {
            string temp  = fileName.Replace(USER_FOLDER_SHORT, "*UF*").Replace(PROGRAM_FOLDER, "*pf*");

            return temp;
        }

        public static string ConvertFileNameFromWolrd(string fileName)
        {
            return fileName.Replace("*UF*", @USER_FOLDER_SHORT).Replace("*pf*", PROGRAM_FOLDER);
        }

        public static List<string> PARAMETERS = new List<string>
            {
                "Number of Teeth",
                "Stator Outer Radius",
                "Stator Inner Radius",
                "Height of Tooth",
                "Height of Tooth Foot",
                "Width of Tooth",
                "Width of Tooth Tip",
                "Stack Length",
                "Air Gap",
                "Number of Lobes",
                "Rotor Outer Radius",
                "Rotor Inner Radius",
                "Width of Lobe",
                "Height of Lobe",
                "Speed",
                "Number of Turns",
                "Percent Slot Fill",
                "Width of Winding Wire"
            };

        public object MY_LOCK;
    }

    #region Exceptions

     public class AbortException : SystemException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PhaseException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public AbortException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PhaseException"/> class.
        /// </summary>
        public AbortException()
        {
        }
    }

    public class LuaScriptExpection : SystemException
    {
        public LuaScriptExpection(String message)
            : base(message)
        {            
        }
    }

    public class PhaseException : SystemException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PhaseException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public PhaseException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PhaseException"/> class.
        /// </summary>
        public PhaseException()
        {
        }
    }

    public class TeethChanged : SystemException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PhaseException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        public TeethChanged(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PhaseException"/> class.
        /// </summary>
        public TeethChanged()
        {
        }
    }

    public class FemmDataMissing : SystemException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FemmDataMissing"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <remarks></remarks>
        public FemmDataMissing(String message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FemmDataMissing"/> class.
        /// </summary>
        /// <remarks></remarks>
        public FemmDataMissing()
        {
        }
    }

    #endregion
}