using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using SqlSugar;

namespace ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity
{
	[SugarTable("op_bodygrowthinfo")]
	public class BodyGrowthInfo
	{
		[SugarColumn(IsPrimaryKey = true)]
		public int DeviceId { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public string LotNo { get; set; }

		[SugarColumn(IsPrimaryKey = true)]
		public int FeedIndex { get; set; }

		public DateTime WeldStartTime { get; set; }

		public int WeldCount { get; set; }

		public int CrownCount { get; set; }

		public DateTime DiameterStartTime { get; set; }

		public DateTime DiameterEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double DiameterTime
		{
			get
			{
				return (DiameterEndTime - DiameterStartTime).TotalSeconds;
			}
		}

		public double DiameterLength { get; set; }

		public double LengthOfMinSpeedSet { get; set; }

		public double MinSpeedSet { get; set; }

		public double BreakStartLength { get; set; }

		public bool IsBreakBorken { get; set; }

		public int ModeAfterDiameter { get; set; } = -1;


		public DateTime TailGrowthStartTime { get; set; }

		public DateTime TailGrowthEndTime { get; set; }

		[SugarColumn(IsIgnore = true)]
		public double TailGrowthTime
		{
			get
			{
				return (TailGrowthEndTime - TailGrowthStartTime).TotalSeconds;
			}
		}

		public bool IsBroken { get; set; }

		public BrokenTypeEnum BrokenType { get; set; }

		[SugarColumn(IsIgnore = true)]
		public List<BodyGrowthItem> BodyGrowthItems { get; set; }

		public List<BodyGrowthItem> GetBodyGrowthItems()
		{
			List<BodyGrowthItem> list = (from p in SqlSugarHelper.BodyGrowthItemClient.GetList()
				where p.DeviceId == DeviceId && p.LotNo == p.LotNo && p.FeedIndex == FeedIndex
				select p).ToList();
			if (list != null)
			{
				BodyGrowthItem bodyGrowthItem = GenerateBodyGrowthItem();
				if (bodyGrowthItem != null)
				{
					list.Add(bodyGrowthItem);
				}
			}
			return list;
		}

		public BodyGrowthItem GenerateBodyGrowthItem()
		{
			return GenerateBodyGrowthItem(this);
		}

		public static BodyGrowthItem GenerateBodyGrowthItem(BodyGrowthInfo bodyGrowthInfo)
		{
			if (bodyGrowthInfo.DiameterEndTime == default(DateTime))
			{
				return null;
			}
			return new BodyGrowthItem
			{
				DeviceId = bodyGrowthInfo.DeviceId,
				LotNo = bodyGrowthInfo.LotNo,
				FeedIndex = bodyGrowthInfo.FeedIndex,
				DiameterStartTime = bodyGrowthInfo.DiameterStartTime,
				DiameterEndTime = bodyGrowthInfo.DiameterEndTime,
				DiameterLength = bodyGrowthInfo.DiameterLength,
				MinSpeedSet = bodyGrowthInfo.MinSpeedSet,
				LengthOfMinSpeedSet = bodyGrowthInfo.LengthOfMinSpeedSet,
				IsBreakBorken = bodyGrowthInfo.IsBreakBorken,
				BreakStartLength = bodyGrowthInfo.BreakStartLength,
				ModeAfterDiameter = bodyGrowthInfo.ModeAfterDiameter,
				TailGrowthStartTime = bodyGrowthInfo.TailGrowthStartTime,
				TailGrowthEndTime = bodyGrowthInfo.TailGrowthEndTime,
				IsBroken = bodyGrowthInfo.IsBroken,
				BrokenType = bodyGrowthInfo.BrokenType
			};
		}

		public void InsertBodyGrowthItem()
		{
			InsertBodyGrowthItem(this);
		}

		public static void InsertBodyGrowthItem(int deviceId, string lotno, int feedIndex)
		{
			BodyGrowthInfo first = SqlSugarHelper.BodyGrowthInfoClient.GetFirst((BodyGrowthInfo p) => p.DeviceId == deviceId && p.LotNo == lotno && p.FeedIndex == feedIndex);
			if (first != null && first.DiameterTime > 1E-05)
			{
				Console.WriteLine("InsertBodyGrowthItem:" + JsonConvert.SerializeObject(first));
				InsertBodyGrowthItem(first);
			}
		}

		public static void InsertBodyGrowthItem(BodyGrowthInfo bodyGrowthInfo)
		{
			if (bodyGrowthInfo != null && bodyGrowthInfo.DiameterStartTime != default(DateTime) && bodyGrowthInfo.DiameterEndTime != default(DateTime))
			{
				SqlSugarHelper.BodyGrowthItemClient.InsertAsync(GenerateBodyGrowthItem(bodyGrowthInfo));
			}
		}
	}
}
