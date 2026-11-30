using System.Numerics;
using Framework.Replication.Enum;
using Models.Models.DefenseBlock;
using Models.Models.EntityIdGenerator;
using Models.Models.Plot;
using Models.Models.SettlementBonus;
using Models.References.Builder;
using Models.References.DefenseBlock;
using Models.References.Plot;
using Models.References.SettlementBuilding;

namespace Models.Utils.Extensions
{
	public static class DefenseBlockExtensions
	{
		public static DefenseBlockEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationDefenseBlockDescription BuildLocationDescription(int index, DefenseBlockEntityIds entityIds, Vector3 worldPosition, Quaternion worldOrientation, PlotDefenseBlockDescription plotDefenseBlockDescription, DefenseBlockDescription description)
		{
			return null;
		}

		public static int GetAssetsValue(DefenseBlockPrivateModel defenseBlockPrivateModel)
		{
			return 0;
		}

		public static void UpdateDefenseBlockSlotsIsEmptyFlag(this DefenseBlockPublicModel publicModel, DefenseBlockPrivateModel privateModel)
		{
		}

		public static bool CheckInteract(this DefenseBlockPublicModel publicModel)
		{
			return false;
		}

		public static ReadOnlyEnum<DefenseBlockModuleSlotDescription> BuildDefenseModuleSlotsEnum(ReadOnlyEnum<DefenseBlockDescription> defenseBlocks)
		{
			return null;
		}

		public static ReadOnlyEnum<DefenseBlockModuleSlotDescription> BuildSpecialModuleSlotsEnum(ReadOnlyEnum<DefenseBlockDescription> defenseBlocks)
		{
			return null;
		}

		public static void UpdatePlotDefensePoints(DefenseBlockPrivateModel defenseBlockPrivateModel, PlotModel plotModel, SettlementBonusModel settlementBonusModel)
		{
		}

		public static void UpdateSettlementLocationDefensePoints(DefenseBlockPrivateModel defenseBlockPrivateModel, SettlementBonusModel settlementBonusModel)
		{
		}

		public static int CalculatePlotDefensePoints(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel, PlotModel plotModel)
		{
			return 0;
		}

		public static int CalculateSettlementLocationDefensePoints(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel)
		{
			return 0;
		}

		public static int CalculateSettlementBonusDefensePointsForPlotBuilding(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel, PlotModel plotModel)
		{
			return 0;
		}

		public static int CalculateSettlementBonusDefensePointsForLocationEntity(DefenseBlockPrivateModel defenseBlockModel, SettlementBonusModel settlementBonusModel)
		{
			return 0;
		}

		public static bool TryGetDefensePointsBonus(SettlementBonusModel settlementBonusModel, out SettlementBuildingDefensePointsBonusDescription defensePointsBonus)
		{
			defensePointsBonus = null;
			return false;
		}
	}
}
