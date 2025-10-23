using System;

namespace DBEntity
{
    public class OperationHistory : IEntity
    {
        public string TableName => "operation_history";
        public string[] PrimaryKeys => ["Id"];

        public int Id { get; set; }
        public string Client { get; set; }
        public string FunctionData { get; set; }
        public string FunctionName { get; set; }
        public DateTime? Time { get; set; }
        public string UiName { get; set; }
        public string User { get; set; }
    }
}