namespace Models.Physics.Types
{
	public static class RigidBodyType
	{
		public const int Static = 2;

		public const int Player = 4;

		public const int Dynamic = 8;

		public const int Kinematic = 16;

		public const int IgnoreQueries = 32;

		[UserType]
		public const int DisabledShots = 128;

		[UserType]
		public const int DisabledCollisions = 256;

		[UserType]
		public const int DisabledImpact = 512;

		[UserType]
		public const int DisabledGrenadeCollisions = 1024;

		[UserType]
		public const int DisabledCollisionsExceptVehicles = 2048;

		public const int CoreTypeFilter = 30;

		public const int PlayerFilter = 4;

		public const int DynamicFilter = 8;

		public const int InternalStaticType = 18;

		public const int InternalDynamicType = 12;

		public const int ContainsConstraintPointersId = 33554432;

		public const int ContainsTerrainGroupId = 67108864;

		public const int ContainsAwakeGroupId = 134217728;

		public const int ContainsIslandSourcesGroupId = 536870912;

		public const int ContainsChangedGroupId = 1073741824;

		public const int Used = int.MinValue;
	}
}
