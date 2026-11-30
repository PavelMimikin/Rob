using Models.Models.EntityGrid;
using Models.References.Replication;

namespace Models.Models.EntityGridModels
{
	public interface IEntityGridModels
	{
		EntityGridModel this[ReplicationGridLayer replicationGridLayer] { get; }
	}
}
