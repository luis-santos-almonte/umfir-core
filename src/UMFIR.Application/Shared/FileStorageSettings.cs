using NPOI.POIFS.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMFIR.Shared
{
    public   class FileStorageSettings
    {
        public   string BasePath { get; set; }
        public   string BaseUrl { get; set; } 
        public   int MaxFileSizeMB { get; set; } =10;
        public   List<string> AllowedExtensions { get; set; }  

    }
}
