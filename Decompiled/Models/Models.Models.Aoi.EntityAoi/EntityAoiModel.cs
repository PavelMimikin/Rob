using System.Collections.Generic;
using Models.Models.Aoi.GridAreas;
using Models.References.Replication;

namespace Models.Models.Aoi.EntityAoi;

public class EntityAoiModel
{
	private readonly Dictionary<ReplicationGridLayer, GridAreasModel> _grids;

	public GridAreasModel this[ReplicationGridLayer replicationGridLayer] => null;

	public EntityAoiModel(IReplicationGridLayers replicationGridLayers)
	{
	}
}
