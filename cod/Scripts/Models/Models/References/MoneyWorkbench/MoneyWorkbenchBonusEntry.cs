using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.MoneyWorkbench
{
	[BinarySerializable]
	public class MoneyWorkbenchBonusEntry
	{
		[CompilerGenerated]
		private readonly int _003CAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBonus_003Ek__BackingField;

		public int Amount
		{
			[CompilerGenerated]
			get
			{
				return _003CAmount_003Ek__BackingField;
			}
		}

		public int Bonus
		{
			[CompilerGenerated]
			get
			{
				return _003CBonus_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchBonusEntry(int amount, int bonus)
		{
		}
	}
}
