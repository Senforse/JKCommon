using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
    [SugarTable("t_jk_paramconfiggroupheader")]
    [Serializable]
    public class ParamConfigGroupHeaderEntity
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        public int DeviceType { get; set; }

        public int DataType { get; set; }

        public string HeaderText { get; set; }

        public string HeaderName { get; set; }

        [SugarColumn(IsNullable = true, DefaultValue = "-1")]
        public int DataVarId { get; set; }

        [SugarColumn(IsNullable = true, DefaultValue = "-1")]
        public int RecordType { get; set; }

        [SugarColumn(IsNullable = true, DefaultValue = "-1")]
        public int Length { get; set; }

        [SugarColumn(IsNullable = true, DefaultValue = "0")]
        public int Accuracy { get; set; }

        [SugarColumn(IsIgnore = true)]
        public object DataObj { get; set; }
    }
}
