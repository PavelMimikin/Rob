using System.Numerics;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Location;
using References.Attributes;

namespace Models.References.ClanBattle;

[BinarySerializable]
public class LocationClanBattleTeamZoneDescription
{
	public Vector3 Position { get; }

	public BoxColliderDescription[] BlockingBoxColliders { get; }

	public OBB Obb { get; }

	public LocationEnterPoint[] SpawnPoints { get; }

	public LocationClanBattleTeamZoneDescription(Vector3 position, OBB obb, BoxColliderDescription[] blockingBoxColliders, LocationEnterPoint[] spawnPoints)
	{
	}
}
