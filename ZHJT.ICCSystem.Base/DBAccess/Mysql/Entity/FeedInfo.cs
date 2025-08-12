using System;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("op_feedinfo")]
	public class FeedInfo
	{
		[SugarColumn(IsPrimaryKey = true)]
		public int DeviceId { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public string LotNo { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public int FeedIndex { get; set; }

		public int FeedCount { get; set; }

		public DateTime StartTime { get; set; }

		public bool IsFeedFinish { get; set; }

		public DateTime EndTime { get; set; }

		public double WeightBefore { get; set; }

		public double WeightAfter { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double FeedWeight
		{
			get
			{
				return WeightAfter - WeightBefore;
			}
		}
	}
}
