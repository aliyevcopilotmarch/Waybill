using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashExpert.RemoteViewer.HelpersAndExtensions
{
    //Created by Tamerlan Rustambeyli, 5/24/2018 6:40:04 PM
    public class ConnectionStringHelper
    {
        public static string GetModelFirstConnectionString(string dataSource, string username, string password, string databaseName)
        {
            return
               $@"metadata=res://*/EFModel.CXModel.csdl|res://*/EFModel.CXModel.ssdl|res://*/EFModel.CXModel.msl;provider=System.Data.SqlClient;provider connection string=""data source={dataSource};initial catalog={databaseName};User={username};password={password};Pooling=true;MultipleActiveResultSets=True;App=EntityFramework""";
        }
    }
}
