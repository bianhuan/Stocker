using System.ComponentModel;


namespace DBEntity
{
    #region TpCyclecarrier and List
    [Serializable]
    [Description("循环测试盒子表")]
    public partial class TpCyclecarrier : IEntity
    {
        public string Carrier_ID { get; set; }
        public int? Cycle_Times { get; set; }
        public string Port_Name { get; set; }
        public int Use_Port { get; set; }

        /// <summary>
        /// 数据库表名
        /// </summary>
        public string TableName => "tp_cyclecarrier";

        /// <summary>
        /// 主键字段
        /// </summary>
        public string[] PrimaryKeys => ["Carrier_ID"];

    }

    #endregion

}
