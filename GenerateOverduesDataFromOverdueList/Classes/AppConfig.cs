using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList.Classes
{
    // Global project variables
    public class AppConfig
    {
        public static string BASE_PATH  = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
        public static string IMAGE_FOLDER_PATH = Path.Combine(BASE_PATH, "IMAGES");
        public static string JSON_RESULTS_FOLDER_PATH = Path.Combine(BASE_PATH, "RESULTS");
        public static string PARSED_IMAGE_PATH = Path.Combine(BASE_PATH, "PARSED_IMAGES");

        public static string IMAGE_PARSER_PATH = Path.Combine(BASE_PATH, "app", "app.exe");
    }
}
