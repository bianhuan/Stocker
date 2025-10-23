using System;

namespace DBEntity
{
    public class EqpHistory : IEntity
    {
        public string TableName => "th_eqp";
        public string[] PrimaryKeys => ["ID"];

        public int Id { get; set; }
        public int Event_ID { get; set; }
        public string? Event_Name { get; set; }
        public string? Text { get; set; }
        public DateTime Time { get; set; }
        public string? Unit { get; set; }
    }
}