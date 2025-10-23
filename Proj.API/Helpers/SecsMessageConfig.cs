using Secs4Net;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Proj.API.Helpers
{
    public class SecsMessageConfig
    {
        public string Display { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;
        public byte Stream { get; set; }
        public byte Function { get; set; }
        public bool WaitForReply { get; set; } = true;
        public bool UseAsync { get; set; } = false;
        public List<SecsItemConfig> Items { get; set; } = new List<SecsItemConfig>();
        public string LogMessageTemplate { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class SecsItemConfig
    {
        public string ItemType { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public List<SecsItemConfig> SubItems { get; set; } = new List<SecsItemConfig>();
        public int? Length { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class MessageProcessResult
    {
        public bool Success { get; set; }
        public SecsMessage? ResponseMessage { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public DateTime ProcessTime { get; set; } = DateTime.Now;
        public string LogMessage { get; set; } = string.Empty;
    }

    public class SecsMessageConfigCollection
    {
        public List<SecsMessageConfig> Messages { get; set; } = new List<SecsMessageConfig>();

        public SecsMessageConfig? GetByDisplay(string display)
        {
            return Messages.FirstOrDefault(m => m.Display.Equals(display, StringComparison.OrdinalIgnoreCase));
        }

        public SecsMessageConfig? GetByIndex(int index)
        {
            return index >= 0 && index < Messages.Count ? Messages[index] : null;
        }

        public SecsMessageConfig? GetByMessageType(string messageType)
        {
            return Messages.FirstOrDefault(m => m.MessageType.Equals(messageType, StringComparison.OrdinalIgnoreCase));
        }
    }
}
