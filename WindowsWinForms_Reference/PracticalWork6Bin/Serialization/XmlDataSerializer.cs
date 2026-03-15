using System.IO;
using System.Xml.Serialization;

namespace PracticalWork6Bin.Serialization
{
    public class XmlDataSerializer<T> : IDataSerializer<T>
    {
        public void Serialize(T data, string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                serializer.Serialize(fileStream, data);
            }
        }

        public T Deserialize(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                return (T)serializer.Deserialize(fileStream);
            }
        }
    }
}
