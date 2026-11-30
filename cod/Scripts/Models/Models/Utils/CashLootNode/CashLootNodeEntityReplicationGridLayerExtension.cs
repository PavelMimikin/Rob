using Models.References.Location;

namespace Models.Utils.CashLootNode
{
	public static class CashLootNodeEntityReplicationGridLayerExtension
	{
		public static bool IsLocationContainsLongRangeCashLootNodes(LocationDescription locationDescription)
		{
			return false;
		}

		public static bool IsLocationContainsShortRangeCashLootNodes(LocationDescription locationDescription)
		{
			return false;
		}

		private static bool IsLocationContainsCashLootNodes(LocationDescription locationDescription, bool isLongRange)
		{
			return false;
		}
	}
}
