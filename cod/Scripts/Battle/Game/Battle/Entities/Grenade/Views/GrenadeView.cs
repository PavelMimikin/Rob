using Content.ContentWrappers;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Views
{
	public class GrenadeView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private Transform _transform;

		[field: SerializeField]
		public HidingObjectView HidingObjectView { get; private set; }

		[field: SerializeField]
		public SphereCollider SmokescreenCollider { get; private set; }

		[field: SerializeField]
		public RendersVisibleView RenderersVisibleView { get; private set; }

		[field: SerializeField]
		public ParticleSystem Trail { get; private set; }

		[field: SerializeField]
		public AkRoomAwareObject RoomVisitor { get; private set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		public void SetPositionAndRotation(Vector3 position, Quaternion orientation)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
