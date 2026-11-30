using Models.Models.DefenseBlock;
using Models.Models.LocationPlotSpots;
using Models.Models.Plot;
using Models.Models.SettlementPlotBaseModel;
using Models.References.Builder;
using Models.References.KinematicObject;
using Models.References.Location;
using Models.References.Location.LocationPlotSpotsPresets;

namespace Models.Utils.Extensions.Builder
{
	public static class BuilderKinematicObjectsControllerIndexExtensions
	{
		public static int GetMainBuildingStartKinematicObjectsControllerIndex()
		{
			return 0;
		}

		public static int GetCompoundWallStartKinematicObjectsControllerIndex()
		{
			return 0;
		}

		public static int GetOutbuildingStartKinematicObjectsControllerIndex(OutbuildingSlotDescription slotDescription)
		{
			return 0;
		}

		public static bool TryGetKinematicObjectsController(ISettlementPlotBaseModel settlementPlotBaseModel, int globalIndex, out KinematicObjectsControllerDescription description)
		{
			description = null;
			return false;
		}

		public static bool TryGetDefensePanelModelByKinematicObjectIndex(PlotModel plotModel, int globalIndex, out DefenseBlockPublicModel defenseBlockPublicModel)
		{
			defenseBlockPublicModel = null;
			return false;
		}

		public static OrientedPoint GetBuildingPoint(LocationPlotSpotsModel locationPlotSpotsModel, int spotIndex, int globalIndex)
		{
			return null;
		}

		public static bool TryGetCompoundWallIndex(int globalIndex, out int index)
		{
			index = default(int);
			return false;
		}

		public static bool TryGetMainBuildingIndex(int globalIndex, out int index)
		{
			index = default(int);
			return false;
		}

		public static bool TryGetOutbuildingSlotAndIndex(int globalIndex, out OutbuildingSlotDescription slot, out int index)
		{
			slot = null;
			index = default(int);
			return false;
		}

		private static OrientedPoint GetBuildingPoint(PlotSpotOrientedPoint spot, PlotConstructionSlotDescription slotDescription)
		{
			return null;
		}

		private static bool TryGetOutbuildingKinematicObjectsControllerDescription(ISettlementPlotBaseModel settlementPlotBaseModel, OutbuildingSlotDescription outbuildingSlotDescription, int index, out KinematicObjectsControllerDescription description)
		{
			description = null;
			return false;
		}

		private static bool TryGetCompoundWallKinematicObjectsControllerDescription(ISettlementPlotBaseModel settlementPlotBaseModel, int index, out KinematicObjectsControllerDescription description)
		{
			description = null;
			return false;
		}

		private static bool TryGetMainBuildingKinematicObjectsControllerDescription(ISettlementPlotBaseModel settlementPlotBaseModel, int index, out KinematicObjectsControllerDescription description)
		{
			description = null;
			return false;
		}
	}
}
