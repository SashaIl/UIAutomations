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
        private int _systemId;
        public List<int> userIds = new List<int>();
        public ActionsWithDb(IConfiguration conf)
        {
            _connStr = conf.GetConnectionString("fireBirdSqlStr");
        }

        public void SetSystemId(int systemId)
        {
            this._systemId = systemId;
        }

        public bool IsAccountExists(int accountId)
        {
            return userIds.Any(id => id == accountId);
        }

        public void SetUserIds()
        {
            List<int> ids = new List<int>();
            int id = 0;
            using (FbConnection fbConn = new FbConnection(_connStr))
            {
                fbConn.Open();
                using (FbCommand command = new FbCommand($"SELECT DISTINCT i.ID_KONTA_W FROM IS_KONTA_W i INNER JOIN KZ_KSIEG k ON i.ID_KONTA_W = k.ID_KONTA_W WHERE i.ID_SYSTEMU = {_systemId};", fbConn))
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
            userIds = ids;
        }

        //public bool IsAccountEmpty(int accountId, int systemId)
        //{
        //    using (FbConnection fbConn = new FbConnection(_connStr))
        //    {
        //        fbConn.Open();
        //        using (FbCommand command = new FbCommand($"SELECT ID_KONTA_K  FROM KZ_KSIEG WHERE ID_KONTA_W  = {accountId} AND ID_SYSTEMU = {systemId}", fbConn))
        //        {
        //            using (FbDataReader reader = command.ExecuteReader())
        //            {
        //                return !reader.Read();
        //            }
        //        }
        //    }
        //}
    }
}
