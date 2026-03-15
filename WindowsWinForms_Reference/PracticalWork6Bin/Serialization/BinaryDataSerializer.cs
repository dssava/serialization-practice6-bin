using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace PracticalWork6Bin.Serialization
{
    public class BinaryDataSerializer<T> : IDataSerializer<T>
    {
        public void Serialize(T data, string filePath)
        {
            using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
#pragma warning disable SYSLIB0011
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(fileStream, data);
#pragma warning restore SYSLIB0011
            }
        }

        public T Deserialize(string filePath)
        {
            using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
#pragma warning disable SYSLIB0011
                BinaryFormatter formatter = new BinaryFormatter();
                return (T)formatter.Deserialize(fileStream);
#pragma warning restore SYSLIB0011
            }
        }
    }
}
