using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Location;
using References.Attributes;

namespace Models.References.ClanBattle
{
	[BinarySerializable]
	public class LocationClanBattleTeamZoneDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoxColliderDescription[] _003CBlockingBoxColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OBB _003CObb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationEnterPoint[] _003CSpawnPoints_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public BoxColliderDescription[] BlockingBoxColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingBoxColliders_003Ek__BackingField;
			}
		}

		public OBB Obb
		{
			[CompilerGenerated]
			get
			{
				return _003CObb_003Ek__BackingField;
			}
		}

		public LocationEnterPoint[] SpawnPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnPoints_003Ek__BackingField;
			}
		}

		public LocationClanBattleTeamZoneDescription(Vector3 position, OBB obb, BoxColliderDescription[] blockingBoxColliders, LocationEnterPoint[] spawnPoints)
		{
		}
	}
}
