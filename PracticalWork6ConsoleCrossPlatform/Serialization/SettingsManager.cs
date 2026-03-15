namespace PracticalWork6ConsoleCrossPlatform.Serialization;

public static class SettingsManager
{
    public static AppSettings Load(string settingsPath)
    {
        try
        {
            if (!File.Exists(settingsPath))
            {
                AppSettings defaults = new();
                Save(settingsPath, defaults);
                return defaults;
            }

            IDataSerializer<AppSettings> serializer = SerializerFactory.CreateSettingsSerializer();
            return serializer.Deserialize(settingsPath);
        }
        catch
        {
            return new AppSettings();
        }
    }

    public static void Save(string settingsPath, AppSettings settings)
    {
        IDataSerializer<AppSettings> serializer = SerializerFactory.CreateSettingsSerializer();
        serializer.Serialize(settings, settingsPath);
    }
}
