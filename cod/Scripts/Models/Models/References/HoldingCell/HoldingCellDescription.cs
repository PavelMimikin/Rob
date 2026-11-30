using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Location;
using References.Attributes;

namespace Models.References.HoldingCell
{
	[BinarySerializable]
	public class HoldingCellDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint[] _003CSpawnPointsInside_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint[] _003CSpawnPointsOutside_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public OrientedPoint[] SpawnPointsInside
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnPointsInside_003Ek__BackingField;
			}
		}

		public OrientedPoint[] SpawnPointsOutside
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnPointsOutside_003Ek__BackingField;
			}
		}

		public HoldingCellDescription(Vector3 position, OrientedPoint[] spawnPointsInside, OrientedPoint[] spawnPointsOutside)
		{
		}
	}
}
