using Models.Models.GrenadeOwner;
using Models.Models.GrenadeTransform;
using Models.Physics.PhysicsBodies;
using Models.References.Grenade;

namespace Models.Models.GrenadeTriggerQueueModels
{
	public struct GrenadeTriggerHeavyEffectItem
	{
		public GrenadeTriggerHeavyEffectItemType Type;

		public GrenadeDescription GrenadeDescription;

		public GrenadeTransformModel Transform;

		public GrenadeOwnerModel Owner;

		public PhysicsBodyId TargetRigidBodyId;
	}
}
