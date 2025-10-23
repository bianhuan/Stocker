using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Proj.HostComm
{
    public enum RemoteControlCommand
    {
        INSTALL,
        REMOVE,
        RESUME,
        ABORT,
        CANCEL,
        PAUSE,
        LOCATE,
        PORTTYPECHG,
        SCAN,
        TRANSFER
    }
}
