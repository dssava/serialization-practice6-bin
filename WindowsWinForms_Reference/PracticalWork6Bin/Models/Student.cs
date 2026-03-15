using System;
using System.Runtime.Serialization;

namespace PracticalWork6Bin.Models
{
    [Serializable]
    [DataContract]
    public class Student
    {
        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public int Age { get; set; }

        [DataMember]
        public string GroupName { get; set; }

        [DataMember]
        public double AverageScore { get; set; }

        public override string ToString()
        {
            return string.Format("{0} | {1} років | {2} | Середній бал: {3:F2}", FullName, Age, GroupName, AverageScore);
        }
    }
}
