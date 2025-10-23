using System;

namespace DBEntity
{
    public class PioHistory : IEntity
    {
        public string TableName => "th_pio";
        public string[] PrimaryKeys => ["ID"];

        public int ID { get; set; }
        public string Connect_Module { get; set; }
        public string Direction { get; set; }
        public string IO_Name { get; set; }
        public int? Io_Value { get; set; }
        public string Port_Name { get; set; }
        public DateTime? Time { get; set; }
    }
}