using Framework.Replication.Data.Primitive;
using References.Attributes;

namespace Models.References.Clan;

[BinarySerializable]
public class ClanTransactionCoinsConfig
{
	public int MaxClanTransactionCoinsNumber { get; }

	public int MaxClanTransactionCoinsCount { get; }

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
