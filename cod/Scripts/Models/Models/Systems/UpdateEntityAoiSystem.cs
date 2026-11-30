using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.Aoi.EntityAoi;
using Models.Models.Aoi.GridAreas;
using Models.Models.EntityGrid;
using Models.Models.EntityGridModels;
using Models.Models.PositionModel;
using Models.Models.RegularGrids;
using Models.Models.WorldTickData;
using Models.References.Location;
using Models.References.Replication;
using Models.RegularGrid;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "positionModel", "entityGridModels", "aoiModel" })]
	public class UpdateEntityAoiSystem : System<ValueTuple<IPositionModel, IEntityGridModels, EntityAoiModel>>
	{
		private readonly IRegularGrids _grids;

		private readonly LocationReplicationGridDescription _locationReplicationGridDescription;

		private readonly WorldTickData _worldTickData;

		public UpdateEntityAoiSystem(IRegularGrids grids, LocationReplicationGridDescription locationReplicationGridDescription, WorldTickData worldTickData)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private void UpdateEntityGridModel(float x, float y, IRegularGrid grid, EntityGridModel entityGridModel, GridAreasModel gridAreasModel, ReplicationGridLayerDescription replicationGridLayerDescription)
		{
		}
	}
}
