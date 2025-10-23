using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBEntity
{
    public class TpTransfer:IEntity
    {
        public string Id { get; set; }
        public string Carrier_ID { get; set; }
        public string Source_Location { get; set; }
        public string Dest_Location { get; set; }
        public int Priority { get; set; }
        public string Command_Type { get; set; }
        public DateTime? Create_Time { get; set; }
        public string State { get; set; }
        public string Cmd_Source { get; set; }
        public string Transfer_Type { get; set; }
        public string Crane_Name { get; set; }
        public string Alt_Location { get; set; }
        public string Alt_Crane_Name { get; set; }
        public int Calc_Priority { get; set; }
        public string Delay_Reason { get; set; }
        public string Comment { get; set; }

        public string TableName => "tp_transfer";
        public string[] PrimaryKeys => ["Id"];
    }
}