using System;

namespace DBEntity
{
    public class UserHistory : IEntity
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int UserLevel { get; set; } // 用户权限等级：1-普通用户，2-管理员，3-超级管理员
        public DateTime LastLoginTime { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime UpdateTime { get; set; }

        public string TableName => "th_user";
        public string[] PrimaryKeys => ["ID"];
    }
}