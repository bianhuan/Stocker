using System.ComponentModel;


namespace DBEntity
{
    #region TpCyclelocation and List
    [Serializable]
    [Description("循环shelf位置表")]
    public partial class TpCyclelocation : IEntity
    {
        #region Contructor(s)

        public TpCyclelocation()
        { /* Require use of factory methods */ }

        #endregion

        #region Properties



        /// <summary>
        /// location
        /// </summary>
        [Description("location")]
        public String Location
        {
            get;
            set;
        }
        /// <summary>
        /// No
        /// </summary>
        [Description("No")]
        public Int32 No
        {
            get;
            set;
        }
        #endregion


        /// <summary>
        /// 数据库表名
        /// </summary>
        public string TableName => "tp_cyclelocation";

        /// <summary>
        /// 主键字段
        /// </summary>
        public string[] PrimaryKeys => ["No"];
    }



    #endregion

}
