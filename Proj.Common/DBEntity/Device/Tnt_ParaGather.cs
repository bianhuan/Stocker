 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; 

using System.ComponentModel;


namespace DBEntity.Device
{
    #region TntParagather and List
    [Serializable]
    [Description("设备变量配置")]
    public partial class Tnt_ParaGather : IEntity
    {
        #region Contructor(s)

        // 添加公共无参构造函数以支持SqlSugar
        public Tnt_ParaGather()
        {
        }

        #endregion

        #region Properties



        /// <summary>
        /// 变量主键
        /// </summary>
        [Description("变量主键")]
        public String c_ParaGatherId
        {
            get; set;
        }
        /// <summary>
        /// 变量编码
        /// </summary>
        [Description("变量编码")]
        public String c_ParaMeterCode
        {
            get; set;
        }
        /// <summary>
        /// 变量名称
        /// </summary>
        [Description("变量名称")]
        public String c_ParaMeterName
        {
            get; set;
        }
        /// <summary>
        /// 变量类型
        /// </summary>
        [Description("变量类型")]
        public String c_ParaMeterType
        {
            get; set;
        }
        /// <summary>
        /// 变量上限
        /// </summary>
        [Description("变量上限")]
        public String c_ParaMeterUp
        {
            get; set;
        }
        /// <summary>
        /// 变量下限
        /// </summary>
        [Description("变量下限")]
        public String c_ParaMeterLow
        {
            get; set;
        }
        /// <summary>
        /// 变量默认值
        /// </summary>
        [Description("变量默认值")]
        public String c_ParaMeterDef
        {
            get; set;
        }
        /// <summary>
        /// 传输方式
        /// </summary>
        [Description("传输方式")]
        public String c_TransMode
        {
            get; set;
        }
        /// <summary>
        /// 传输周期
        /// </summary>
        [Description("传输周期")]
        public String c_TransDate
        {
            get; set;
        }
        /// <summary>
        /// 设备ID
        /// </summary>
        [Description("设备ID")]
        public String c_DeviceId
        {
            get; set;
        }
        /// <summary>
        /// 描述
        /// </summary>
        [Description("描述")]
        public String c_Describe
        {
            get; set;
        }
        /// <summary>
        /// 访问类型
        /// </summary>
        [Description("访问类型")]
        public String c_AccessType
        {
            get; set;
        }
        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public String c_Note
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
        /// <summary>
        /// 时间戳
        /// </summary>
        [Description("时间戳")]
        public DateTime c_TimeStamp
        {
            get; set;
        }
        #endregion

        public string TableName => "tnt_paragather";
        public string[] PrimaryKeys => ["c_ParaGatherId"];
    }       
        

    
    #endregion
     
} 
