using System;

namespace DBEntity
{
    public class PlcHistory : IEntity
    {
        public string TableName => "th_plc";
        public string[] PrimaryKeys => ["ID"];

        public int Id { get; set; }
        public string IO_Name { get; set; }
        public string IO_Value { get; set; }
        public DateTime? Time { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
    }
}