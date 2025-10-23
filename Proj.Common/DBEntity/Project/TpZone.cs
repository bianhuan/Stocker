using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;

namespace DBEntity
{
    public class TpZone:IEntity
    {
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int Total_Size { get; set; }
        public string? Hard_Type { get; set; }
        public int Capacity { get; set; }
        public string? Comment { get; set; }

        public string TableName => "tp_zone";
        public string[] PrimaryKeys => ["Name"];
    }
}