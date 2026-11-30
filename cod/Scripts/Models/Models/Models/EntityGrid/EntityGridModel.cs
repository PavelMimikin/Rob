using System.Runtime.CompilerServices;
using Models.References.Replication;

namespace Models.Models.EntityGrid
{
	public class EntityGridModel
	{
		[CompilerGenerated]
		private readonly ReplicationGridLayer _003CReplicationGridLayer_003Ek__BackingField;

		private int _x;

		private int _y;

		public ReplicationGridLayer ReplicationGridLayer
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationGridLayer_003Ek__BackingField;
			}
		}

		public bool IsInGrid { get; set; }

		public int X
		{
			get
			{
				return 0;
			}
		}

		public int Y
		{
			get
			{
				return 0;
			}
		}

		public EntityGridModel(ReplicationGridLayer description)
		{
		}

		public bool IsEquals(int x, int y)
		{
			return false;
		}

		public void Set(int x, int y)
		{
		}
	}
}
