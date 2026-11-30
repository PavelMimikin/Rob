using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using References.Attributes;

namespace Models.References.Clan
{
	[BinarySerializable]
	public class ClanTransactionCoinsConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxClanTransactionCoinsNumber_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxClanTransactionCoinsCount_003Ek__BackingField;

		public int MaxClanTransactionCoinsNumber
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxClanTransactionCoinsNumber_003Ek__BackingField;
			}
		}

		public int MaxClanTransactionCoinsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxClanTransactionCoinsCount_003Ek__BackingField;
			}
		}

		public ClanTransactionCoinsConfig(int maxClanTransactionCoinsNumber)
		{
		}

		public void Increase(IPrimitiveData<int> data)
		{
		}

		public int Next(int number)
		{
			return 0;
		}
	}
}
