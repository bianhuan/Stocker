using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace DBEntity
{
    public class TpPort:IEntity
    {
        public TpPort()
        {
            
        }
        public int No { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? Unit_Type { get; set; }
        public int Is_Mport { get; set; }
        public string? Transfer_State { get; set; }
        public int Is_Idr { get; set; }
        public int Priority { get; set; }
        public int Eq_Number { get; set; }
        public int Speed_X_Axis { get; set; }
        public int Speed_Y_Axis { get; set; }
        public int Speed_Z_Axis { get; set; }
        public int Speed_T_Axis { get; set; }
        public double Mileage_Travel { get; set; }
        public double Mileage_Elevation { get; set; }
        public double Mileage_Turn { get; set; }
        public double Mileage_Fork { get; set; }
        public int Buffer_Count { get; set; }
        public int Car_Count { get; set; }
        public string? Comment { get; set; }
        public string? Tag_Name { get; set; }
        public int Speed_Load { get; set; }
        public int Speed_Empty { get; set; }

        public string TableName => "tp_port";
        public string[] PrimaryKeys => ["No"];
    }
}