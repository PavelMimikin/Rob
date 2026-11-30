using System.Collections;
using System.Collections.Generic;
using Models.References.Location;
using Models.References.Replication;
using Models.RegularGrid;

namespace Models.Models.RegularGrids
{
	public class RegularGrids : IRegularGrids, IEnumerable<IRegularGrid>, IEnumerable
	{
		private readonly Dictionary<ReplicationGridLayer, IRegularGrid> _grids;

		public IRegularGrid this[ReplicationGridLayer replicationGridLayer]
		{
			get
			{
				return null;
			}
		}

		public IEnumerable<ReplicationGridLayer> Layers
		{
			get
			{
				return null;
			}
		}

		public RegularGrids(LocationDescription location, IReplicationGridLayers replicationGridLayers)
		{
		}

		public IEnumerator<IRegularGrid> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
