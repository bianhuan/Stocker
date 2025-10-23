using System.ComponentModel;


namespace DBEntity
{
    #region TpAlarm and List
    [Serializable]
    [Description("TP_ALARM")]
    public partial class TpAlarm : IEntity
    {
        #region Contructor(s)

        public TpAlarm()
        { /* Require use of factory methods */ }

        #endregion

        #region Properties

        /// <summary>
        /// AlarmCode
        /// </summary>
        [Description("AlarmCode")]
        public Int32 Code
        {
            get;
            set;
        }
        /// <summary>
        /// Comment
        /// </summary>
        [Description("Comment")]
        public String Comment
        {
            get;
            set;
        }
        /// <summary>
        /// Count
        /// </summary>
        [Description("Count")]
        public Int32 Count
        {
            get;
            set;
        }
        /// <summary>
        /// LastTime
        /// </summary>
        [Description("LastTime")]
        public DateTime? LastTime
        {
            get;
            set;
        }
        /// <summary>
        /// StartTime
        /// </summary>
        [Description("StartTime")]
        public DateTime? StartTime
        {
            get;
            set;
        }
        /// <summary>
        /// AlarmUnit
        /// </summary>
        [Description("AlarmUnit")]
        public String Unit
        {
            get;
            set;
        }
        /// <summary>
        /// AlarmType
        /// </summary>
        [Description("AlarmType")]
        public String Type
        {
            get;
            set;
        }

        /// <summary>
        /// 数据库表名
        /// </summary>
        public string TableName => "tp_alarm";

        /// <summary>
        /// 主键字段
        /// </summary>
        public string[] PrimaryKeys => ["Code"];
        #endregion

    }

    #endregion

}
