using System.ComponentModel;


namespace DBEntity
{
    #region TpCarrierView and List
    [Serializable]
    [Description("Carrier数据表")]
    public partial class TpCarrierView : IEntity
    {
        #region Contructor(s)

        public TpCarrierView()
        { /* Require use of factory methods */ }

        #endregion

        #region Properties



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
        /// CarrierID
        /// </summary>
        [Description("CarrierID")]
        public String Id
        {
            get;
            set;
        }
        /// <summary>
        /// IDReadStatus
        /// </summary>
        [Description("IDReadStatus")]
        public String IdReadStatus
        {
            get;
            set;
        }
        /// <summary>
        /// InstallTime
        /// </summary>
        [Description("InstallTime")]
        public DateTime? InstallTime
        {
            get;
            set;
        }
        /// <summary>
        /// LocName
        /// </summary>
        [Description("LocName")]
        public String LocName
        {
            get;
            set;
        }
        /// <summary>
        /// Location
        /// </summary>
        [Description("Location")]
        public String Location
        {
            get;
            set;
        }
        /// <summary>
        /// State
        /// </summary>
        [Description("State")]
        public String State
        {
            get;
            set;
        }
        /// <summary>
        /// LocType
        /// </summary>
        [Description("LocType")]
        public String Type
        {
            get;
            set;
        }
        /// <summary>
        /// ZoneName
        /// </summary>
        [Description("ZoneName")]
        public String ZoneName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据库表名
        /// </summary>
        public string TableName => "tp_carrier_view";

        /// <summary>
        /// 主键字段
        /// </summary>
        public string[] PrimaryKeys => [];
        #endregion


    }

    #endregion

}
