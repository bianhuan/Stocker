using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DBEntity
{
    public class TpPortView:IEntity
    {
        public int No { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string UnitType { get; set; }
        public int IsMport { get; set; }
        public string TransferState { get; set; }
        public int IsIdr { get; set; }
        public int Priority { get; set; }
        public int EqNumber { get; set; }
        public int SpeedXAxis { get; set; }
        public int SpeedYAxis { get; set; }
        public int SpeedZAxis { get; set; }
        public int SpeedTAxis { get; set; }
        public double MileageTravel { get; set; }
        public double MileageElevation { get; set; }
        public double MileageTurn { get; set; }
        public double MileageFork { get; set; }
        public int BufferCount { get; set; }
        public int CarCount { get; set; }
        public int DispColumn { get; set; }
        public int DispRow { get; set; }
        public string CarrierId { get; set; }
        public int IsOccupied { get; set; }
        public int IsProhibited { get; set; }
        public int IsReserved { get; set; }
        public string ZoneName { get; set; }
        public string Comment { get; set; }
        public string TagName { get; set; }
        public string TableName =>
            "tp_portview";
        public string[] PrimaryKeys => [];
    }
}