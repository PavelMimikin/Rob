using Models.Models.Aoi;
using Models.Models.Aoi.EntityAoi;
using Models.Models.Aoi.GridAreas;
using Models.Models.EntityGrid;
using Models.Models.EntityGridModels;
using Models.Models.RegularGrids;
using Models.References.Location;
using Models.References.Replication;
using Models.RegularGrid;

namespace Models.Models.GridModel
{
	public static class GridModel
	{
		public static void InitEntity(float x, float y, IRegularGrids grids, LocationReplicationGridDescription locationReplicationGridDescription, IEntityGridModels entityGridModels, EntityAoiModel aoiModel)
		{
		}

		private static void InitEntityGridModel(float x, float y, IRegularGrid grid, EntityGridModel entityGridModel, GridAreasModel gridAreasModel, ReplicationGridLayerDescription replicationGridLayerDescription)
		{
		}

		public static bool UpdateEntityGridModel(float x, float y, IRegularGrid grid, EntityGridModel entityGridModel)
		{
			return false;
		}

		public static void UpdateGridAreas(int cellX, int cellY, IRegularGrid grid, GridAreasModel gridAreasModel, ReplicationGridLayerDescription replicationGridLayerDescription)
		{
		}

		private static void UpdateGridArea(int cellX, int cellY, IRegularGrid grid, int radius, GridCellsArea area)
		{
		}
	}
}
