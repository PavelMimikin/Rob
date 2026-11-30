using Game.Battle.Target;
using Game.Locations;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingEntityView : MonoBehaviour, IRoomCulledView
	{
		[SerializeField]
		private TweenGroup _animation;

		private bool _isOpened;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public Transform CargoParent { get; private set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		public void SetRoomCulled(bool value)
		{
		}

		public void SetAnimationProgress(bool isOpened, int progress)
		{
		}

		public void SetOpened(bool isOpened)
		{
		}
	}
}
