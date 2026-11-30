using Framework.Replication.Enum;
using Models.Models.CryptoWorkbenchModel;
using Models.Models.EntityIdGenerator;
using Models.References.Builder;
using Models.References.CryptoFarm;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class CryptoWorkbenchExtensions
	{
		public static CryptoWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationCryptoWorkbenchDescription BuildLocationDescription(CryptoWorkbenchDescription description, OrientedPoint orientedPoint, CryptoWorkbenchEntityIds entityIds)
		{
			return null;
		}

		public static void UpdateFlags(this CryptoWorkbenchPublicModel publicModel, CryptoWorkbenchPrivateModel privateModel)
		{
		}

		public static ReadOnlyEnum<PlotBuildingCryptoWorkbenchSlotDescription> BuildPlotBuildingCryptoWorkbenchSlotsEnum(ReadOnlyEnum<OutbuildingDescription> outbuildingDescriptions)
		{
			return null;
		}

		public static ReadOnlyEnum<CryptoWorkbenchVideoCardSlotDescription> BuildCryptoWorkbenchVideoCardSlotsEnum(ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions)
		{
			return null;
		}

		public static ReadOnlyEnum<CryptoWorkbenchEfficiencyUpgradeSlotDescription> BuildCryptoWorkbenchEfficiencyUpgradeSlotsEnum(ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions)
		{
			return null;
		}

		public static ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeSlotDescription> BuildCryptoWorkbenchSpeedupUpgradeSlotsEnum(ReadOnlyEnum<CryptoWorkbenchDescription> cryptoWorkbenchDescriptions)
		{
			return null;
		}
	}
}
