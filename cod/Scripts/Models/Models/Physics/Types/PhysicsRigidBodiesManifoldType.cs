namespace Models.Physics.Types
{
	public enum PhysicsRigidBodiesManifoldType
	{
		NotFound = 0,
		PlayerVsPlayer = 1,
		PlayerVsSphere = 2,
		PlayerVsTriangle = 3,
		PlayerVsHull = 4,
		PlayerVsTerrain = 5,
		SphereVsSphere = 6,
		SphereVsHull = 7,
		SphereVsTerrain = 8,
		BoxVsPlayer = 9,
		BoxVsBox = 10,
		BoxVsTriangle = 11,
		BoxVsTerrain = 12,
		RoundedBoxVsPlayer = 13,
		RoundedBoxVsBox = 14,
		RoundedBoxVsTriangle = 15,
		RoundedBoxVsHull = 16,
		RoundedBoxVsTerrain = 17,
		HullVsBox = 18,
		HullVsTriangle = 19,
		HullVsHull = 20,
		HullVsTerrain = 21
	}
}
