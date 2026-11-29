using Framework.Replication.Enum;
using Models.References.Vip;

namespace Models.ReferencesProject.Descriptions.Vip;

public static class VipTariffDescriptions
{
	private static readonly Enum<VipTariffDescription> _enum;

	public static ReadOnlyEnum<VipTariffDescription> Enum => null;

	public static VipTariffDescription OneDay { get; }

	public static VipTariffDescription ThreeDays { get; }

	public static VipTariffDescription SevenDays { get; }

	public static VipTariffDescription FourteenDays { get; }

	public static VipTariffDescription ThirtyDays { get; }

	private static VipTariffDescription New(string id, long durationMs, int cryptoCoinsPrice)
	{
		return null;
	}
}
