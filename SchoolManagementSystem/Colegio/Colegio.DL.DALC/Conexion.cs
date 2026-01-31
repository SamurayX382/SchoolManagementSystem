using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

namespace Colegio.DL.DALC
{
    public class Conexion
    {
        private static String cadenaColegioBD;
        static Conexion()
        {
            var cad = Directory.GetCurrentDirectory();
            var builder = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).
                                AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();
            cadenaColegioBD = config.GetConnectionString("ColegioBD");
        }

        public static SqlConnection GetConnectionColegioBD()
        {
            return new SqlConnection(cadenaColegioBD);
        }
    }
}
