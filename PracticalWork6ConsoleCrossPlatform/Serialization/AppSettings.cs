using System.Runtime.Serialization;

namespace PracticalWork6ConsoleCrossPlatform.Serialization;

[Serializable]
[DataContract]
public class AppSettings
{
    [DataMember]
    public bool AutoSaveEnabled { get; set; } = true;

    [DataMember]
    public SerializationFormat AutoSaveFormat { get; set; } = SerializationFormat.Bin;

    [DataMember]
    public SerializationFormat LoadFormatOnStart { get; set; } = SerializationFormat.Bin;
}
