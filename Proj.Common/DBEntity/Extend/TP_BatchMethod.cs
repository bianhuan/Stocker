 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; 

using System.ComponentModel;


namespace DBEntity.Extend
{
    #region TpBatchmethod and List
    [Serializable]
    [Description("TP_BatchMethod")]
    //[LinqToDB.Mapping.Table("TP_BatchMethod")]
    public partial class TP_BatchMethod : IEntity
    {
        #region Contructor(s)

        // 添加公共无参构造函数以支持SqlSugar
        public TP_BatchMethod()
        {
        }

        #endregion

        #region Properties



        /// <summary>
        /// c_Pk
        /// </summary>
        [Description("c_Pk")]
        //[LinqToDB.Mapping.Column("c_Pk")]
        //[LinqToDB.Mapping.PrimaryKey, DataObjectFieldAttribute(true)] 
        public String c_Pk
        {
            get;
            set;
        }
        /// <summary>
        /// c_Class
        /// </summary>
        [Description("c_Class")]
        //[LinqToDB.Mapping.Column("c_Class")]
        public String c_Class
        {
            get;
            set;
        }
        /// <summary>
        /// c_Method
        /// </summary>
        [Description("c_Method")]
        public String c_Method
        {
            get;
            set;
        }
        #endregion


        public string TableName => "th_alarm";
        public string[] PrimaryKeys => ["ID"];
    }       
        
    #endregion
     
} 
