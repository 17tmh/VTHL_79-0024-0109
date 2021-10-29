// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TcTmfConstants.cs" company="TRUMPF GmbH + Co. KG">
//   All rights reserved to TRUMPF GmbH + Co. KG, Germany.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace TmfLogging
{
    public class TcTmfConstants
    {
        /// <summary>The directory path for CMP TMF log files.</summary>
        public static string TMF_LOGGING_DIRECTORY_PATH;

        /// <summary>The directory path for internal TMF log files.</summary>
        public const string INTERNAL_TMF_LOGGING_DIRECTORY_PATH = "C:\\TRUMPF\\PlcConnectionHandler\\Logs";

        /// <summary>Maximal logger files (3) defined on https://srv01cf1.corp.trumpf.com/display/SERVICEPROGRAMS/TMF-Logger to minimize memory size.</summary>
        public const int MAX_LOGGER_FILES_COUNT = 3;

        /// <summary>Max FileSize (10MB) is defined in https://srv01cf1/pages/viewpage.action?pageId=493945897 to minimize memory size.</summary>
        public const int MAX_FILE_SIZE = 10000000;

        /// <summary>Max length is defined in https://srv01cf1/pages/viewpage.action?pageId=493945897 and is build with variable name + value name.</summary>
        public const int MAX_VALUE_NAME_PATH_LENGTH = 117;

        /// <summary>Max length is defined in https://srv01cf1/pages/viewpage.action?pageId=493945897 and will be trimmed if it is to long.</summary>
        public const int MAX_VALUE_LENGTH = 1024;

        // Keys and values for const variable declarations
        public const string FILE_INFO_KEY = "File info";
        public const string FILE_NAME_KEY = "File name";
        public const string FILE_FORMAT_VERSION_KEY = "File format version";
        public const string HEADER_VERSION_KEY = "Header version";
        public const string COMPONENT_NAME_KEY = "Component type";
        public static string COMPONENT_NAME_VALUE = "ConnectionHandler";

        public static void WriteTmfLoggingFolder(string tLoggingFolder)
        {
            TMF_LOGGING_DIRECTORY_PATH = tLoggingFolder;
            //TMF_LOGGING_DIRECTORY_PATH = TMF_LOGGING_DIRECTORY_PATH.Replace(@"\", @"\\");
        }

        public static void WriteTmfComponentName(string componentName)
        {
            COMPONENT_NAME_VALUE = componentName;
        }
    }
}
