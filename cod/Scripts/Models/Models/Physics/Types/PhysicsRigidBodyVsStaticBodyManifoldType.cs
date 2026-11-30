namespace Models.Physics.Types
{
	public enum PhysicsRigidBodyVsStaticBodyManifoldType
	{
		NotFound = 0,
		PlayerVsStaticBox = 1,
		PlayerVsStaticTriangle = 2,
		PlayerVsStaticCapsule = 3,
		PlayerVsStaticHull = 4,
		SphereVsStaticBox = 5,
		SphereVsStaticTriangle = 6,
		SphereVsStaticHull = 7,
		BoxVsStaticBox = 8,
		BoxVsStaticTriangle = 9,
		BoxVsStaticCapsule = 10,
		BoxVsStaticHull = 11,
		RoundedBoxVsStaticBox = 12,
		RoundedBoxVsStaticTriangle = 13,
		RoundedBoxVsStaticCapsule = 14,
		RoundedBoxVsStaticHull = 15,
		HullVsStaticBox = 16,
		HullVsStaticTriangle = 17,
		HullVsStaticCapsule = 18,
		HullVsStaticHull = 19
	}
}
