using UI;
using UnityEngine;

namespace Game.Battle.PlayerContextMenu.View
{
	public abstract class PlayerContextMenuView : MonoBehaviour
	{
		[field: SerializeField]
		public PointerHoverButtonView BackgroundView { get; private set; }

		[field: SerializeField]
		public float ButtonAreaMinDistance { get; private set; }

		[field: SerializeField]
		public float ButtonAreaMaxDistance { get; private set; }

		[field: SerializeField]
		public ContextMenuButtonView[] Buttons { get; private set; }
	}
}
