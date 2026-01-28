using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Reflection;


namespace VolunTap.Resources.ReusableClasses
{

    public static class AppConfig
    {
        public static EmailSettings GetEmailSettings()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = "VolunTap.Resources.Json.appsettings.json";

            using Stream stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException("Nu s-a gasit appsettings.json ca EmbeddedResource");
            using StreamReader reader = new StreamReader(stream);
            string json = reader.ReadToEnd();

            var config = JsonSerializer.Deserialize<Dictionary<string, EmailSettings>>(json);
            return config?["EmailSettings"] ?? new EmailSettings();
        }
    }

}
