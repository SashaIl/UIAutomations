using FirebirdSql.Data.FirebirdClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerateOverduesDataFromOverdueList.CLasses
{

    public class ActionsWithDb
    {
        private readonly string _connStr;
        public List<int> userIds = new List<int>();
        public ActionsWithDb(IConfiguration conf)
        {
            _connStr = conf.GetConnectionString("fireBirdSqlStr");
            userIds = GetUserIds();
        }


        public bool IsAccountExists(int accountId)
        {
            return userIds.Any(id => id == accountId);
        }

        private List<int> GetUserIds()
        {
            List<int> ids = new List<int>();
            int id = 0;
            using (FbConnection fbConn = new FbConnection(_connStr))
            {
                fbConn.Open();
                using (FbCommand command = new FbCommand("SELECT ID_KONTA_W FROM KZ_KONTA_W", fbConn))
                {
                    using (FbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read()) {
                            id = reader.GetInt32(reader.GetOrdinal("ID_KONTA_W"));
                            if (id > 0) { ids.Add(id); }
                        }
                    }
                }
            }
            return ids;
        }
    }
}
