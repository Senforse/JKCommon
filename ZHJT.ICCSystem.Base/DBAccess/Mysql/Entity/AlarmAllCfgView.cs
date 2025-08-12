using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    public class AlarmAllCfgView
    {


        public int DeviceType { get; set; }
        public int AlarmTypeId { get; set; }
        public int AlarmVarId { get; set; }
        public string DisplayName { get; set; }
        public string Color { get; set; }
        public int Level { get; set; }
        public string Modes { get; set; }
        public string Condition { get; set; }
        public int bLJShow { get; set; }
        public int bLJPopUp { get; set; }
        public int bFTShow { get; set; }
        public int bFTPopUp { get; set; }
        public int bYCShow { get; set; }
        public int bYCPopUp { get; set; }
        public int bJCShow { get; set; }
        public int bJCPopUp { get; set; }
        public int bBeep { get; set; }
        public int bRun { get; set; }
        public int bManual { get; set; }
        public int bCcdShow { get; set; }
        public int AlarmInterval { get; set; }
        public int Twinkle { get; set; }
    }
}
