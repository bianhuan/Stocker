using System;

namespace DBEntity
{
    public class TransferHistory : IEntity
    {
        public int ID { get; set; }
        public string? Alt_Crane_Name { get; set; }
        public DateTime? Alt_End_Time { get; set; }
        public string? Alt_Location { get; set; }
        public DateTime? Alt_Start_Time { get; set; }
        public int Calc_Priority { get; set; }
        public string Carrier_ID { get; set; }
        public string Cmd_ID { get; set; }
        public string Cmd_Source { get; set; }
        public string Cmd_State { get; set; }
        public DateTime? Cmd_Time { get; set; }
        public string Cmd_Type { get; set; }
        public string Comment { get; set; }
        public DateTime? Crane_End_Time { get; set; }
        public string Crane_Name { get; set; }
        public DateTime? Crane_Start_Time { get; set; }
        public string Delay_Reason { get; set; }
        public string Dest_Location { get; set; }
        public int Priority { get; set; }
        public string Source_Location { get; set; }
        public string Transfer_Type { get; set; }

        public string TableName => "th_transfer";
        public string[] PrimaryKeys => ["ID"];
    }
}