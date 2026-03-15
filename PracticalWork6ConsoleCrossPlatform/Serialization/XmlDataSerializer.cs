using System.Xml.Serialization;

namespace PracticalWork6ConsoleCrossPlatform.Serialization;

public class XmlDataSerializer<T> : IDataSerializer<T>
{
    public void Serialize(T data, string filePath)
    {
        XmlSerializer serializer = new(typeof(T));
        using FileStream fileStream = new(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        serializer.Serialize(fileStream, data);
    }

    public T Deserialize(string filePath)
    {
        XmlSerializer serializer = new(typeof(T));
        using FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return (T)(serializer.Deserialize(fileStream) ?? throw new InvalidOperationException("Не вдалося десеріалізувати XML."));
    }
}
