using System.Runtime.Serialization;

namespace PracticalWork6ConsoleCrossPlatform.Models;

[Serializable]
[DataContract]
public class StudentRepository
{
    [DataMember]
    public List<Student> Students { get; set; } = new();
}
