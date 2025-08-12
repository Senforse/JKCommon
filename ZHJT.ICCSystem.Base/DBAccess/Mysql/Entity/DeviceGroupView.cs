using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    public class DeviceGroupView
    {
        public int DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string SeriesName { get; set; }
        public int WorkShopId { get; set; }
        public int DeviceGroupId { get; set; }

        public string DeviceIP { get; set; }

    }
}
