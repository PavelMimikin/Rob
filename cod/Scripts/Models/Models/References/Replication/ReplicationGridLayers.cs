using System.Collections;
using System.Collections.Generic;
using Models.References.Location;

namespace Models.References.Replication
{
	public class ReplicationGridLayers : IReplicationGridLayers, IEnumerable<ReplicationGridLayer>, IEnumerable
	{
		private readonly HashSet<ReplicationGridLayer> _layers;

		public ReplicationGridLayers(BattleModeDescription battleMode, LocationDescription location)
		{
		}

		public IEnumerator<ReplicationGridLayer> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
