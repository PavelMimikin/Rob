using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class MonetizationConfig
	{
		[CompilerGenerated]
		private readonly bool _003CIsCryptoCoinsPackEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsShopPackEnabled_003Ek__BackingField;

		public bool IsCryptoCoinsPackEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCryptoCoinsPackEnabled_003Ek__BackingField;
			}
		}

		public bool IsShopPackEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsShopPackEnabled_003Ek__BackingField;
			}
		}

		public MonetizationConfig(bool isCryptoCoinsPackEnabled, bool isShopPackEnabled)
		{
		}
	}
}
