using Models.Models.BreakableCollider;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class AutoLootAfterBreakColliderModel
	{
		private const float _spareTime = 0.3f;

		public int AutoLootEntityId { get; private set; }

		public IEntityModel AutoLootEntity { get; private set; }

		public BreakableColliderModel BreakableCollider { get; private set; }

		public float AutoLootEndTs { get; private set; }

		public bool IsTrackingLoot
		{
			get
			{
				return false;
			}
		}

		public void Start(IEntityModel autoLootEntity, BreakableColliderModel breakableCollider)
		{
		}

		public void Discard()
		{
		}
	}
}
