using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CumulativeObjects
{
	[BinarySerializable]
	public class CumulativeChargerDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CumulativeItemDescription> _003CTargetCumulativeItemFunc_003Ek__BackingField;

		public int CumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativePoints_003Ek__BackingField;
			}
		}

		public Func<CumulativeItemDescription> TargetCumulativeItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetCumulativeItemFunc_003Ek__BackingField;
			}
		}

		public CumulativeItemDescription TargetCumulativeItem
		{
			get
			{
				return null;
			}
		}

		public CumulativeChargerDescription(string id, int index, int cumulativePoints, Func<CumulativeItemDescription> targetCumulativeItemFunc)
			: base(null, 0)
		{
		}
	}
}
