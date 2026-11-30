using System.Collections;
using System.Collections.Generic;
using Models.References.Replication;
using Models.RegularGrid;

namespace Models.Models.RegularGrids
{
	public interface IRegularGrids : IEnumerable<IRegularGrid>, IEnumerable
	{
		IRegularGrid this[ReplicationGridLayer replicationGridLayer] { get; }

		IEnumerable<ReplicationGridLayer> Layers { get; }
	}
}
