using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Group13_AutomationTesting.src.TestDataAccess
{
    public static class ExcelDataAccess
    {
        public static string TestDataFileConnection()
        {
            var fileName = ConfigurationManager.AppSettings["TestDataSheetPath"];
            var con = string.Format(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source = {0}; Extended Properties=Excel 12.0;", fileName);
            return con;
        }

        public static LoginData GetLoginTestData(string keyName)
        {
            using (var connection = new OleDbConnection(TestDataFileConnection()))
            {
                connection.Open();
                var query = string.Format("select * from [LoginDataSet$] where key='{0}'", keyName);
                var value = connection.Query<LoginData>(query).FirstOrDefault();
                connection.Close();
                return value;
            }
        }

        public static RegisterData GetRegisterTestData(string keyName)
        {
            using (var connection = new OleDbConnection(TestDataFileConnection()))
            {
                connection.Open();
                var query = string.Format("select * from [RegisterDataSet$] where key='{0}'", keyName);
                var value = connection.Query<RegisterData>(query).FirstOrDefault();
                connection.Close();
                return value;
            }
        }
    }
}
