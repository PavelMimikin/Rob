using References.Attributes;

namespace Models.References.Coins;

[BinarySerializable]
public class CoinsAccessConfig
{
	public int OpenBankAccountPrice { get; }

	public CoinsAccessConfig(int openBankAccountPrice)
	{
	}
}
