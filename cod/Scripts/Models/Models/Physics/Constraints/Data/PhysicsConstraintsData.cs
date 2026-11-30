using Models.Physics.Collections.Data;

namespace Models.Physics.Constraints.Data
{
	public class PhysicsConstraintsData
	{
		public PhysicsLinkedListData<DistanceNormalConstraintData> DistanceNormalConstraints;

		public PhysicsLinkedListData<LinearVelocityLimitationConstraintData> LinearVelocityLimitationConstraints;

		public PhysicsLinkedListData<StaticContactConstraintData> StaticContactConstraints;
	}
}
