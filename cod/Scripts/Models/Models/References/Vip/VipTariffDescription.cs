using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Vip
{
	[BinarySerializable]
	public class VipTariffDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly long _003CDurationMs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		public long DurationMs
		{
			[CompilerGenerated]
			get
			{
				return _003CDurationMs_003Ek__BackingField;
			}
		}

		public int CryptoCoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPrice_003Ek__BackingField;
			}
		}

		public VipTariffDescription(string id, int index, long durationMs, int cryptoCoinsPrice)
			: base(null, 0)
		{
		}
	}
}
