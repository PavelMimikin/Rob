namespace Models.Physics.Types;

public enum PhysicsRigidBodiesManifoldType
{
	NotFound,
	PlayerVsPlayer,
	PlayerVsSphere,
	PlayerVsTriangle,
	PlayerVsHull,
	PlayerVsTerrain,
	SphereVsSphere,
	SphereVsHull,
	SphereVsTerrain,
	BoxVsPlayer,
	BoxVsBox,
	BoxVsTriangle,
	BoxVsTerrain,
	RoundedBoxVsPlayer,
	RoundedBoxVsBox,
	RoundedBoxVsTriangle,
	RoundedBoxVsHull,
	RoundedBoxVsTerrain,
	HullVsBox,
	HullVsTriangle,
	HullVsHull,
	HullVsTerrain
}
