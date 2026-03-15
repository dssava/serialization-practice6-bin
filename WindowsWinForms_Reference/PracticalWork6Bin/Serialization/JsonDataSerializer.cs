using System.IO;
using System.Runtime.Serialization.Json;

namespace PracticalWork6Bin.Serialization
{
    public class JsonDataSerializer<T> : IDataSerializer<T>
    {
        public void Serialize(T data, string filePath)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));
            using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                serializer.WriteObject(fileStream, data);
            }
        }

        public T Deserialize(string filePath)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));
            using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                return (T)serializer.ReadObject(fileStream);
            }
        }
    }
}
