using DBEntity;

public class ScHistory : IEntity
{

    public string Action { get; set; }


    public long Id { get; set; }

    public string? New_State { get; set; }


    public string? Old_State { get; set; }


    public DateTime? Time { get; set; }


    public string? Unit { get; set; }

    public string TableName => "th_sc";
    public string[] PrimaryKeys => ["ID"];
}