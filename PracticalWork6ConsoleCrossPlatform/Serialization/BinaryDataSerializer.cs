using System.Runtime.Serialization.Formatters.Binary;

namespace PracticalWork6ConsoleCrossPlatform.Serialization;

public class BinaryDataSerializer<T> : IDataSerializer<T>
{
    public void Serialize(T data, string filePath)
    {
        using FileStream fileStream = new(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
#pragma warning disable SYSLIB0011
        BinaryFormatter formatter = new();
        formatter.Serialize(fileStream, data!);
#pragma warning restore SYSLIB0011
    }

    public T Deserialize(string filePath)
    {
        using FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
#pragma warning disable SYSLIB0011
        BinaryFormatter formatter = new();
        return (T)formatter.Deserialize(fileStream);
#pragma warning restore SYSLIB0011
    }
}
