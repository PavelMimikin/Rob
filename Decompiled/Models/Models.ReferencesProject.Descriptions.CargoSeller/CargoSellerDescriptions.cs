using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.CargoSeller;

namespace Models.ReferencesProject.Descriptions.CargoSeller;

public static class CargoSellerDescriptions
{
	private static readonly Enum<CargoSellerDescription> _enum;

	public static ReadOnlyEnum<CargoSellerDescription> Enum => null;

	public static CargoSellerDescription Smuggling { get; }

	public static CargoSellerDescription SettlementSeller { get; }

	public static CargoSellerDescription BunkerWeaponSeller { get; }

	private static CargoSellerDescription New(string id, CargoDescription cargoDescription, int price, bool isSelfSettlementLocked)
	{
		return null;
	}
}
