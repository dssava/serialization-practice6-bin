using System.Runtime.Serialization.Json;

namespace PracticalWork6ConsoleCrossPlatform.Serialization;

public class JsonDataSerializer<T> : IDataSerializer<T>
{
    public void Serialize(T data, string filePath)
    {
        DataContractJsonSerializer serializer = new(typeof(T));
        using FileStream fileStream = new(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        serializer.WriteObject(fileStream, data);
    }

    public T Deserialize(string filePath)
    {
        DataContractJsonSerializer serializer = new(typeof(T));
        using FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return (T)(serializer.ReadObject(fileStream) ?? throw new InvalidOperationException("Не вдалося десеріалізувати JSON."));
    }
}
