using System;

namespace DBEntity
{
    public class HostHistory : IEntity
    {
        public string TableName => "th_host";
        public string[] PrimaryKeys => ["ID"];

        public int ID { get; set; }
        public string? Direction { get; set; }
        public string? Msg_Name { get; set; }
        public string? Msg_Type { get; set; }
        public string? Stream_Function { get; set; }
        public string? Text { get; set; }
        public DateTime Time { get; set; }
    }
}