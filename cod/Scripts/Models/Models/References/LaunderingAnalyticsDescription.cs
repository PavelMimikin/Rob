using System.Runtime.CompilerServices;
using Framework.Core.Identified;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class LaunderingAnalyticsDescription : Identified
	{
		[CompilerGenerated]
		private static readonly LaunderingAnalyticsDescription _003CHubLaundering_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LaunderingAnalyticsDescription _003CMoneyWorkbench1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LaunderingAnalyticsDescription _003CMoneyWorkbench2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly LaunderingAnalyticsDescription _003CMoneyWorkbench3_003Ek__BackingField;

		public static LaunderingAnalyticsDescription HubLaundering
		{
			[CompilerGenerated]
			get
			{
				return _003CHubLaundering_003Ek__BackingField;
			}
		}

		public static LaunderingAnalyticsDescription MoneyWorkbench1
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbench1_003Ek__BackingField;
			}
		}

		public static LaunderingAnalyticsDescription MoneyWorkbench2
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbench2_003Ek__BackingField;
			}
		}

		public static LaunderingAnalyticsDescription MoneyWorkbench3
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbench3_003Ek__BackingField;
			}
		}

		public LaunderingAnalyticsDescription(string id)
			: base(null)
		{
		}
	}
}
