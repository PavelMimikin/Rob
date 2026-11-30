using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class CryptoCoinsPackDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CCryptoCoinsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBaseCryptoCoinsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBonusCryptoCoinsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDiscount_003Ek__BackingField;

		public int CryptoCoinsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsCount_003Ek__BackingField;
			}
		}

		public int BaseCryptoCoinsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseCryptoCoinsCount_003Ek__BackingField;
			}
		}

		public int BonusCryptoCoinsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBonusCryptoCoinsCount_003Ek__BackingField;
			}
		}

		public float Discount
		{
			[CompilerGenerated]
			get
			{
				return _003CDiscount_003Ek__BackingField;
			}
		}

		public CryptoCoinsPackDescription(string id, int index, int baseCryptoCoinsCount, int bonusCryptoCoinsCount, float discount)
			: base(null, 0)
		{
		}
	}
}
