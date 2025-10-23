using System.ComponentModel;


namespace DBEntity
{
    #region TpAlarmConfig and List
    [Serializable]
    [Description("TP_ALARM_CONFIG")]
    public partial class TpAlarmConfig : IEntity
    {
        #region Contructor(s)

        public TpAlarmConfig()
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
        /// Enabled
        /// </summary>
        [Description("Enabled")]
        public Int32? Enabled
        {
            get;
            set;
        }
        /// <summary>
        /// AlarmLevel
        /// </summary>
        [Description("AlarmLevel")]
        public String Level
        {
            get;
            set;
        }
        /// <summary>
        /// Solution
        /// </summary>
        [Description("Solution")]
        public String Solution
        {
            get;
            set;
        }
        /// <summary>
        /// AlarmText
        /// </summary>
        [Description("AlarmText")]
        public String Text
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
        /// AlarmUnit
        /// </summary>
        [Description("AlarmUnit")]
        public String Unit
        {
            get;
            set;
        }

        /// <summary>
        /// 数据库表名
        /// </summary>
        public string TableName => "tp_alarm_config";

        /// <summary>
        /// 主键字段
        /// </summary>
        public string[] PrimaryKeys => ["Code"];
        #endregion

    }


    #endregion

}
