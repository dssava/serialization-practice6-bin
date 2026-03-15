using PracticalWork6ConsoleCrossPlatform.Models;

namespace PracticalWork6ConsoleCrossPlatform.Serialization;

public static class SerializerFactory
{
    public static IDataSerializer<StudentRepository> CreateRepositorySerializer(SerializationFormat format) => format switch
    {
        SerializationFormat.Bin => new BinaryDataSerializer<StudentRepository>(),
        SerializationFormat.Json => new JsonDataSerializer<StudentRepository>(),
        SerializationFormat.Xml => new XmlDataSerializer<StudentRepository>(),
        _ => new BinaryDataSerializer<StudentRepository>()
    };

    public static IDataSerializer<AppSettings> CreateSettingsSerializer()
    {
        return new XmlDataSerializer<AppSettings>();
    }
}
