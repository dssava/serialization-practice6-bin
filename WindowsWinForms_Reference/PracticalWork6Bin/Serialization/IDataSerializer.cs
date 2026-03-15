namespace PracticalWork6Bin.Serialization
{
    public interface IDataSerializer<T>
    {
        void Serialize(T data, string filePath);
        T Deserialize(string filePath);
    }
}
