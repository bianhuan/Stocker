using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBEntity
{
    public class TpSettings:IEntity
    {
        public string Group { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        public string TableName => "tp_setting";
        public string[] PrimaryKeys => ["Group", "Name"];
    }
}