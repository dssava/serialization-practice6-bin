using System;
using System.IO;

namespace PracticalWork6Bin.Serialization
{
    public static class SettingsManager
    {
        private static readonly string SettingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.xml");

        public static AppSettings Load()
        {
            try
            {
                if (!File.Exists(SettingsPath))
                {
                    AppSettings defaults = new AppSettings();
                    Save(defaults);
                    return defaults;
                }

                IDataSerializer<AppSettings> serializer = SerializerFactory.CreateSettingsSerializer();
                return serializer.Deserialize(SettingsPath);
            }
            catch
            {
                return new AppSettings();
            }
        }

        public static void Save(AppSettings settings)
        {
            IDataSerializer<AppSettings> serializer = SerializerFactory.CreateSettingsSerializer();
            serializer.Serialize(settings, SettingsPath);
        }
    }
}
