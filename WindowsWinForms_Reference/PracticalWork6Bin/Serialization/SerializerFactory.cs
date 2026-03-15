using PracticalWork6Bin.Models;

namespace PracticalWork6Bin.Serialization
{
    public static class SerializerFactory
    {
        public static IDataSerializer<StudentRepository> CreateRepositorySerializer(SerializationFormat format)
        {
            switch (format)
            {
                case SerializationFormat.Bin:
                    return new BinaryDataSerializer<StudentRepository>();
                case SerializationFormat.Json:
                    return new JsonDataSerializer<StudentRepository>();
                case SerializationFormat.Xml:
                    return new XmlDataSerializer<StudentRepository>();
                default:
                    return new BinaryDataSerializer<StudentRepository>();
            }
        }

        public static IDataSerializer<AppSettings> CreateSettingsSerializer()
        {
            return new XmlDataSerializer<AppSettings>();
        }
    }
}
