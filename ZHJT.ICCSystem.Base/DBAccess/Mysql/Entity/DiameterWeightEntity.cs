using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	// wh 表名是否存在？
	[SugarTable("diameterweightconfig")]
	public class DiameterWeightEntity
	{
		[SugarColumn(IsPrimaryKey = true)]
		public float DiameterSet { get; set; }

		public float MinValue { get; set; }

		public float MaxValue { get; set; }
	}
}
