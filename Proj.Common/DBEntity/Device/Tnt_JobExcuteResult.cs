 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; 


using System.ComponentModel;



namespace DBEntity.Device
{
    #region TntJobexcuteresult and List
    [Serializable]
    [Description("任务执行结果表")]
    public partial class Tnt_JobExcuteResult : IEntity
    {
        public string TableName => "Tnt_JobExcuteResult";
        public string[] PrimaryKeys => ["c_Pk"];
        #region Contructor(s)

        // 添加公共无参构造函数以支持SqlSugar
        public Tnt_JobExcuteResult()
        {
        }

        #endregion

        #region Properties



        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]

        public String c_Pk
        {
            get;
            set;
        }
        /// <summary>
        /// 作业编码
        /// </summary>
        [Description("作业编码")]
        public String c_JobGroupCode
        {
            get;
            set;
        }
        /// <summary>
        /// 执行类别
        /// </summary>
        [Description("执行类别")]
        public String C_MessageType
        {
            get;
            set;
        }
        /// <summary>
        /// 执行时间
        /// </summary>
        [Description("执行时间")]
        public DateTime? C_SendDate
        {
            get;
            set;
        }
        /// <summary>
        /// 执行结果
        /// </summary>
        [Description("执行结果")]
        public String C_MessageState
        {
            get;
            set;
        }
        /// <summary>
        /// 错误消息
        /// </summary>
        [Description("错误消息")]
        public String C_MessageERRORrror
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
        /// <summary>
        /// 执行方法
        /// </summary>
        [Description("执行方法")]
        public String c_ExcuteMethod
        {
            get;
            set;
        }
		#endregion
    }       
        

    
    #endregion
     
} 
