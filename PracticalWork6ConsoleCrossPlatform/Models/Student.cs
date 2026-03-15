using System.Runtime.Serialization;

namespace PracticalWork6ConsoleCrossPlatform.Models;

[Serializable]
[DataContract]
public class Student
{
    [DataMember]
    public string FullName { get; set; } = string.Empty;

    [DataMember]
    public int Age { get; set; }

    [DataMember]
    public string GroupName { get; set; } = string.Empty;

    [DataMember]
    public double AverageScore { get; set; }

    public Student() { }

    public Student(string fullName, int age, string groupName, double averageScore)
    {
        FullName = fullName;
        Age = age;
        GroupName = groupName;
        AverageScore = averageScore;
    }

    public override string ToString() => $"{FullName} | {Age} років | {GroupName} | Середній бал: {AverageScore}";
}
