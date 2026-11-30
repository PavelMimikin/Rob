using Game.Battle.Target;
using Game.Locations;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.EntityModel.StorageBox.Views
{
	public class StorageBoxView : MonoBehaviour, IRoomCulledView
	{
		[SerializeField]
		public TweenGroup _animation;

		private bool _isStorageBoxOpened;

		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public Transform MarkerParent { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		public void SetRoomCulled(bool value)
		{
		}

		public void SetAnimationProgress(bool isStorageBoxOpened, int progress)
		{
		}

		public void SetOpened(bool isStorageBoxOpened)
		{
		}
	}
}
