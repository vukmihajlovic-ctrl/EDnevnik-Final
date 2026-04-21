using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace EDnevnik
{
    public static class Konekcija
    {
        public static SqlConnection Povezi()
        {
          
            string configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            if (string.IsNullOrEmpty(configPath) || !File.Exists(configPath))
            {
            
                configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App.config");
            }

            if (!File.Exists(configPath))
                throw new FileNotFoundException("Configuration file not found: " + configPath);

            var doc = XDocument.Load(configPath);
            var add = doc.Descendants("connectionStrings").Descendants("add")
                .FirstOrDefault(x => (string)x.Attribute("name") == "EDnevnikDb");

            if (add == null)
                throw new InvalidOperationException("Connection string 'EDnevnikDb' not found in config.");

            var cs = (string)add.Attribute("connectionString");
            return new SqlConnection(cs);
        }
    }
}
