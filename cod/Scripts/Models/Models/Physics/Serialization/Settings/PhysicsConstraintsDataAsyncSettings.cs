namespace Models.Physics.Serialization.Settings
{
	public struct PhysicsConstraintsDataAsyncSettings
	{
		public PhysicsLinkedListDataAsyncSettings DistanceNormalConstraints;

		public PhysicsLinkedListDataAsyncSettings LinearVelocityLimitationConstraints;

		public PhysicsLinkedListDataAsyncSettings StaticContactConstraints;
	}
}
