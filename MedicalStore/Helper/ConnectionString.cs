using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalStore.Helper
{
    class ConnectionString
    {
        public string DBConn = System.Configuration.ConfigurationManager.ConnectionStrings["MedicalStore_Connection"].ConnectionString;
    }
}
