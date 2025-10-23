 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; 


using System.ComponentModel;


namespace DBEntity.Device
{
    #region TntLogrecord and List
    [Serializable]
    [Description("日志记录")]
    public partial class Tnt_LogRecord : IEntity
    {
        public string TableName => "Tnt_LogRecord";
        public string[] PrimaryKeys => ["c_pk"];
        #region Contructor(s)

        public Tnt_LogRecord()
        {
        }

        #endregion

        #region Properties

        

        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public String c_pk
        {
            get;
            set;
        }
        /// <summary>
        /// 日志时间
        /// </summary>
        [Description("日志时间")]
        public String c_LogTime
        {
            get;
            set;
        }
        /// <summary>
        /// 日志类型
        /// </summary>
        [Description("日志类型")]
        public String CLogType
        {
            get;
            set;
        }
        /// <summary>
        /// 日志模块
        /// </summary>
        [Description("日志模块")]
        public String c_LogModel
        {
            get;
            set;
        }
        /// <summary>
        /// 日志Id
        /// </summary>
        [Description("日志Id")]
        public int c_LogId
        {
            get;
            set;
        }
        /// <summary>
        /// 日志级别
        /// </summary>
        [Description("日志级别")]
        public String c_LogLevel
        {
            get;
            set;
        }
        /// <summary>
        /// 日志内容
        /// </summary>
        [Description("日志内容")]
        public String c_LogText
        {
            get;
            set;
        }
        /// <summary>
        /// 用户信息
        /// </summary>
        [Description("用户信息")]
        public String c_UserId
        {
            get;
            set;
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
            get;
            set;
        }
        /// <summary>
        /// 扩展2
        /// </summary>
        [Description("扩展2")]
        public String c_Sw02
        {
            get;
            set;
        }
        /// <summary>
        /// 扩展3
        /// </summary>
        [Description("扩展3")]
        public String c_Sw03
        {
            get;
            set;
        }
        #endregion

    }       
        

    #endregion
     
} 
