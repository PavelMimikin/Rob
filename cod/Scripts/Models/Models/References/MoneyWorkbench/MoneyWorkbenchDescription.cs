using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MoneyWorkbench
{
	[BinarySerializable]
	public class MoneyWorkbenchDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CMaxDirtyCashAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSpeedupUpgradesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LaunderingAnalyticsDescription _003CAnalyticsSource_003Ek__BackingField;

		public int MaxDirtyCashAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDirtyCashAmount_003Ek__BackingField;
			}
		}

		public int SpeedupUpgradesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupUpgradesCount_003Ek__BackingField;
			}
		}

		public LaunderingAnalyticsDescription AnalyticsSource
		{
			[CompilerGenerated]
			get
			{
				return _003CAnalyticsSource_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchDescription(string id, int index, int maxDirtyCashAmount, int speedupUpgradesCount, LaunderingAnalyticsDescription analyticsSource)
			: base(null, 0)
		{
		}
	}
}
