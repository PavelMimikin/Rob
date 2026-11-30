using System.Runtime.CompilerServices;
using Models.References.Replication;

namespace Models.Models.Aoi.GridAreas
{
	public class GridAreasModel
	{
		[CompilerGenerated]
		private readonly ReplicationGridLayer _003CReplicationGridLayer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GridCellsArea _003CEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GridCellsArea _003CLeave_003Ek__BackingField;

		public ReplicationGridLayer ReplicationGridLayer
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationGridLayer_003Ek__BackingField;
			}
		}

		public GridCellsArea Enter
		{
			[CompilerGenerated]
			get
			{
				return _003CEnter_003Ek__BackingField;
			}
		}

		public GridCellsArea Leave
		{
			[CompilerGenerated]
			get
			{
				return _003CLeave_003Ek__BackingField;
			}
		}

		public bool IsChanged { get; set; }

		public GridAreasModel(ReplicationGridLayer replicationGridLayer)
		{
		}
	}
}
