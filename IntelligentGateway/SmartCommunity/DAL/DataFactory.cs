using IntelligentGateway.SmartCommunity.BUS;
using Microsoft.Data.Sqlite;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace IntelligentGateway.SmartCommunity.DAL
{
    public class DataFactory
    {

        public static SqliteConnection GetSqliteConnection()
        {
            SqliteConnection connection;
            connection = new SqliteConnection(string.Format(@"Data Source={0}wwwroot/DataBase/HDData.db", AppDomain.CurrentDomain.BaseDirectory));
            return connection;
        }
    }
}
