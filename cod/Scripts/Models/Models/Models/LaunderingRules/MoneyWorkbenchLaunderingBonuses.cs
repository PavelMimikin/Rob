using System.Runtime.CompilerServices;

namespace Models.Models.LaunderingRules
{
	public struct MoneyWorkbenchLaunderingBonuses
	{
		public float DirtyCashPerPeriodModifier
		{
			[IsReadOnly]
			get;
			set; }

		public long VipEndTs
		{
			[IsReadOnly]
			get;
			set; }

		public MoneyWorkbenchLaunderingBonuses(float dirtyCashPerPeriodModifier, long vipEndTs)
		{
			DirtyCashPerPeriodModifier = 0f;
			VipEndTs = 0L;
		}
	}
}
