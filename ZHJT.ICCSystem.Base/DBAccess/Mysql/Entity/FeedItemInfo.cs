using System;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("op_feediteminfo")]
	public class FeedItemInfo
	{
		[SugarColumn(IsPrimaryKey = true)]
		public int DeviceId { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public string LotNo { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public int FeedIndex { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public int FeedItemIndex { get; set; }

		public DateTime FeedStartTime { get; set; }

		public DateTime FeedEndTime { get; set; }

		public double WeightBefore { get; set; }

		public double WeightAfter { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double FeedWeight
		{
			get
			{
				if (!(WeightAfter > 1.0))
				{
					return 0.0;
				}
				return WeightAfter - WeightBefore;
			}
		}
	}
}
