using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_modedisplaycolor_ucf")]
    [Serializable]
    public class ModedisplaycolorUcfEntity
    {
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        [SugarColumn(ColumnName = "ModeColor")]
        public string ModeColor { get; set; }
        [SugarColumn(ColumnName = "SeriesId")]
        public int SeriesId { get; set; }
        [SugarColumn(ColumnName = "ModeName")]
        public string ModeName { get; set; }
        [SugarColumn(ColumnName = "LoginName")]
        public string LoginName { get; set; }

        [SugarColumn(ColumnName = "ModeId")]
        public int ModeId { get; set; }




    }
}
