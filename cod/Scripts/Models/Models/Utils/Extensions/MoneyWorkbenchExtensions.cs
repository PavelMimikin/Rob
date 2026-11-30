using System.Numerics;
using Framework.Replication.Enum;
using Models.Models.EntityIdGenerator;
using Models.Models.LaunderingRules;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.OwnedClanConquestItemsModel;
using Models.Models.Plot;
using Models.Models.Realm;
using Models.References.Builder;
using Models.References.ClanBattle;
using Models.References.MoneyWorkbench;
using Models.References.Plot;
using Models.References.Realm;

namespace Models.Utils.Extensions
{
	public static class MoneyWorkbenchExtensions
	{
		public static MoneyWorkbenchEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationMoneyWorkbenchDescription BuildLocationDescription(PlotMoneyWorkbenchDescription plotMoneyWorkbenchDescription, MoneyWorkbenchEntityIds entityIds, Vector3 worldPosition, Quaternion worldOrientation)
		{
			return null;
		}

		public static MoneyWorkbenchLaunderingBonuses GetLaunderingBonuses(PlotModel plotModel)
		{
			return default(MoneyWorkbenchLaunderingBonuses);
		}

		public static float GetClanLaunderingDirtyCashPerPeriodModifier(IOwnedClanConquestItemsModel<ClanConquestObjectTypeDescription> ownedObjects, IOwnedClanConquestItemsModel<SectorDescription> ownedSectors, RealmVersion realmVersion)
		{
			return 0f;
		}

		public static int GetTotalClearCash(IMoneyWorkbenchModel moneyWorkbenchModel)
		{
			return 0;
		}

		public static int GetAssetsValue(IMoneyWorkbenchModel moneyWorkbenchModel)
		{
			return 0;
		}

		public static ReadOnlyEnum<MoneyWorkbenchSpeedupUpgradeSlotDescription> BuildSpeedupUpgradeSlotEnum(ReadOnlyEnum<MoneyWorkbenchDescription> moneyWorkbenchDescriptions)
		{
			return null;
		}
	}
}
