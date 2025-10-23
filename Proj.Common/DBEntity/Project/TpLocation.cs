using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBEntity
{
    public class TpLocation:IEntity
    {
        public string Address { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Disp_Column { get; set; }
        public int Disp_Row { get; set; }
        public int Is_Occupied { get; set; }
        public int Is_Prohibited { get; set; }
        public int Is_Reserved { get; set; }
        public string Zone_Name { get; set; }
        public string Carrier_ID { get; set; }
        public string Comment { get; set; }
        public int Order { get; set; }

        public string TableName => "tp_location";
        public string[] PrimaryKeys => ["Address"];
    }
}