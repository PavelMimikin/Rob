using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class CargoExchangerConfig
{
	public int MaxCashAmount { get; }

	public int MaxCargoAmount { get; }

	public int MaxPutCargoQueueLength { get; }

	public CargoExchangerConfig(int maxCashAmount, int maxCargoAmount, int maxPutCargoQueueLength)
	{
	}
}
