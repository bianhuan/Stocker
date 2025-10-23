using System;

namespace DBEntity.History
{
    public class AlarmHistory : IEntity
    {
        public string TableName => "th_alarm";
        public string[] PrimaryKeys => ["ID"];

        public int ID { get; set; }
        public string Code { get; set; }
        public string Comment { get; set; }
        public string Unit { get; set; }
        public DateTime Start_Time { get; set; }
        public DateTime? Clear_Time { get; set; }
    }
}