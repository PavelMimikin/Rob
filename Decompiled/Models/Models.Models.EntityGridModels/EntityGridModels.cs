using System.Collections.Generic;
using Models.Models.EntityGrid;
using Models.References.Replication;

namespace Models.Models.EntityGridModels;

public class EntityGridModels : IEntityGridModels
{
	private readonly Dictionary<ReplicationGridLayer, EntityGridModel> _models;

	public EntityGridModel this[ReplicationGridLayer replicationGridLayer] => null;

	public EntityGridModels(IReplicationGridLayers replicationGridLayers)
	{
	}
}
