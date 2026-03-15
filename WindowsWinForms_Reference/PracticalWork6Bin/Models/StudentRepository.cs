using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace PracticalWork6Bin.Models
{
    [Serializable]
    [DataContract]
    public class StudentRepository
    {
        [DataMember]
        public List<Student> Students { get; set; } = new List<Student>();
    }
}
