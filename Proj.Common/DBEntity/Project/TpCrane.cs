using System.ComponentModel;


namespace DBEntity
{
    #region TpCrane and List
    [Serializable]
    [Description("Crane数据表")]
    public partial class TpCrane : IEntity
    {
        /// <summary>
        /// 堆垛机编号
        /// </summary>
        public int No { get; set; }

        /// <summary>
        /// 堆垛机名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否具备ID读取功能（1：是，0：否）
        /// </summary>
        public int Is_IDR { get; set; }

        /// <summary>
        /// 操作状态
        /// </summary>
        public string Oper_State { get; set; }

        /// <summary>
        /// 命令ID
        /// </summary>
        public string Command_ID { get; set; }

        /// <summary>
        /// 负载速度
        /// </summary>
        public int Speed_Load { get; set; }

        /// <summary>
        /// 空载速度
        /// </summary>
        public int Speed_Empty { get; set; }

        /// <summary>
        /// X轴速度
        /// </summary>
        public int Speed_X_Axis { get; set; }

        /// <summary>
        /// Y轴速度
        /// </summary>
        public int Speed_Y_Axis { get; set; }

        /// <summary>
        /// Z轴速度
        /// </summary>
        public int Speed_Z_Axis { get; set; }

        /// <summary>
        /// T轴速度
        /// </summary>
        public int Speed_T_Axis { get; set; }

        /// <summary>
        /// 行走里程
        /// </summary>
        public double Mileage_Travel { get; set; }

        /// <summary>
        /// 升降里程
        /// </summary>
        public double Mileage_Elevation { get; set; }

        /// <summary>
        /// 旋转里程
        /// </summary>
        public double Mileage_Turn { get; set; }

        /// <summary>
        /// 货叉里程
        /// </summary>
        public double Mileage_Fork { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 数据库表名
        /// </summary>
        public string TableName => "tp_crane";


        /// <summary>
        /// 主键字段
        /// </summary>
        public string[] PrimaryKeys => ["No"];

    }



    #endregion

}
