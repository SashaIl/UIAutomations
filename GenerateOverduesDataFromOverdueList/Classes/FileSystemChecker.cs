using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList.Classes
{
    public class FileSystemChecker
    {

        public void CreateFoldersIfNotExist()
        {
            string[] paths = { AppConfig.IMAGE_FOLDER_PATH, AppConfig.JSON_RESULTS_FOLDER_PATH, AppConfig.PARSED_IMAGE_PATH };
            
            foreach (string path in paths)
            {
                if (!File.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }
        }

        public bool IsImageParserExists() => File.Exists(AppConfig.IMAGE_PARSER_PATH);
    }
}
