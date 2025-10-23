 
using DBEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text; 


 
namespace Proj.Entity
{
    #region TntGathercollect and List
    [Serializable]
    [Description("变量采集表")]
    public partial class Tnt_GatherCollect : IEntity
    {
        public string TableName => "Tnt_GatherCollect";
        public string[] PrimaryKeys => ["c_CollectId"];
        #region Contructor(s)

        public Tnt_GatherCollect()
        { /* Require use of factory methods */ }

        #endregion

        #region Properties

        


        /// <summary>
        /// 采集主键
        /// </summary>
        [Description("采集主键")]
        public String c_CollectId
        {
            get; set;
        }
        /// <summary>
        /// 变量主键
        /// </summary>
        [Description("变量主键")]
        public String c_ParaGatherId
        {
            get; set;
        }
        /// <summary>
        /// 设备主键
        /// </summary>
        [Description("设备主键")]
        public String c_DeviceId
        {
            get; set;
        }
        /// <summary>
        /// 采集数值
        /// </summary>
        [Description("采集数值")]
        public String c_CollectValue
        {
            get; set;
        }
        /// <summary>
        /// 信息类型
        /// </summary>
        [Description("信息类型")]
        public String c_MessageType
        {
            get; set;
        }
        /// <summary>
        /// 失败信息
        /// </summary>
        [Description("失败信息")]
        public String c_Message
        {
            get; set;
        }
        /// <summary>
        /// 采集时间
        /// </summary>
        [Description("采集时间")]
        public DateTime c_CollectDate
        {
            get; set;
        }
        /// <summary>
        /// 时间戳
        /// </summary>
        [Description("时间戳")]
        public DateTime c_TimeStamp
        {
            get; set;
        }
        /// <summary>
        /// 扩展1
        /// </summary>
        [Description("扩展1")]
        public String c_Sw01
        {
            get; set;
        }
        /// <summary>
        /// 扩展2
        /// </summary>
        [Description("扩展2")]
        public String c_Sw02
        {
            get; set;
        }
        /// <summary>
        /// 扩展3
        /// </summary>
        [Description("扩展3")]
        public String c_Sw03
        {
            get; set;
        }
        #endregion


    }       
        

    #endregion
     
} 
