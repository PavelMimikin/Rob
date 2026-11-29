using Framework.Replication.Enum;
using Models.References.Cargo;

namespace Models.ReferencesProject.Descriptions.Cargo;

public static class CargoExchangerDescriptions
{
	private static readonly Enum<CargoExchangerDescription> _enum;

	public static ReadOnlyEnum<CargoExchangerDescription> Enum => null;

	public static CargoExchangerDescription City { get; }

	public static CargoExchangerDescription Settlement { get; }

	private static CargoExchangerDescription New(string id, bool isSettlementLocked)
	{
		return null;
	}
}
