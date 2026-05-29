using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UlybinBogdan.DataApp
{
    public static class ConnectObject
    {
        private static UlybinBogdanEntities s_connect;

        public static UlybinBogdanEntities GetConnect()
        {
            if (s_connect == null)
                s_connect = new UlybinBogdanEntities();
            return s_connect;
        }
    }
}
