using Game.Battle.Entities.Door.Views;
using Game.Battle.Target;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.EntityModel.Door
{
	public class DoorEntityView : MonoBehaviour
	{
		[field: SerializeField]
		public DoorPartView[] DoorPartViews { get; private set; }

		[field: SerializeField]
		public TargetObjectView[] TargetObjectPartView { get; set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public AkRoomPortal RoomPortal { get; private set; }

		[field: SerializeField]
		public bool IsSoundPortalAlwaysOpened { get; private set; }

		[field: SerializeField]
		public Transform MarkerParent { get; private set; }

		[field: SerializeField]
		public TweenGroup OpenForwardAnimation { get; private set; }

		[field: SerializeField]
		public TweenGroup OpenBackwardAnimation { get; private set; }

		[field: SerializeField]
		public bool IsBlind { get; set; }
	}
}
