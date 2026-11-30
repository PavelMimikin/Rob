using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Coins
{
	[BinarySerializable]
	public class CoinsAccessConfig
	{
		[CompilerGenerated]
		private readonly int _003COpenBankAccountPrice_003Ek__BackingField;

		public int OpenBankAccountPrice
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBankAccountPrice_003Ek__BackingField;
			}
		}

		public CoinsAccessConfig(int openBankAccountPrice)
		{
		}
	}
}
