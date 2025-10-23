namespace DBEntity
{
    /// <summary>
    /// 载具信息实体类
    /// </summary>
    public class TpCarrier : IEntity
    {
        /// <summary>
        /// 载具ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 载具位置
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 载具状态
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// ID读取状态
        /// </summary>
        public string Id_Read_Status { get; set; }

        /// <summary>
        /// 安装时间
        /// </summary>
        public DateTime? Install_Time { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 数据库表名
        /// </summary>
        public string TableName => "tp_carrier";

        /// <summary>
        /// 主键字段
        /// </summary>
        public string[] PrimaryKeys => ["Id"];
    }
}