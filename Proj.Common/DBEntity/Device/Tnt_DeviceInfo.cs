 
using DBEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text; 


 
namespace Proj.Entity
{
    #region TntDeviceinfo and List
    [Serializable]
    [Description("设备基本表")]
    public partial class Tnt_DeviceInfo : IEntity
    {
        public string TableName => "Tnt_DeviceInfo";
        public string[] PrimaryKeys => ["c_DeviceID"];
        #region Contructor(s)

        // 添加公共无参构造函数以支持SqlSugar
        public Tnt_DeviceInfo()
        {
        }

        #endregion

        #region Properties

        


        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public String c_DeviceID { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        [Description("设备ID")]
        public String c_DeviceCode { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public String c_DeviceName { get; set; }
        /// <summary>
        /// 设备IP地址
        /// </summary>
        [Description("设备IP地址")]
        public String c_DeviceIp { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        [Description("描述")]
        public String c_ItemDescription { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        [Description("时间戳")]
        public DateTime c_TimeStamp{ get; set;}
        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime? d_CreateDate { get; set; }
        /// <summary>
        /// 扩展1
        /// </summary>
        [Description("扩展1")]
        public String c_Sw01 { get; set; }
        /// <summary>
        /// 扩展2
        /// </summary>
        [Description("扩展2")]
        public String c_Sw02 { get; set; }
        /// <summary>
        /// 扩展3
        /// </summary>
        [Description("扩展3")]
        public String c_Sw03 { get; set; }
        #endregion



    }       
        

    
    #endregion
     
} 
