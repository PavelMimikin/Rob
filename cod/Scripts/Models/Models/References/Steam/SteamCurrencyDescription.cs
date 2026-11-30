using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Steam
{
	[BinarySerializable]
	public class SteamCurrencyDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CAmountStep_003Ek__BackingField;

		public int AmountStep
		{
			[CompilerGenerated]
			get
			{
				return _003CAmountStep_003Ek__BackingField;
			}
		}

		public SteamCurrencyDescription(string id, int index, int amountStep)
			: base(null, 0)
		{
		}
	}
}
