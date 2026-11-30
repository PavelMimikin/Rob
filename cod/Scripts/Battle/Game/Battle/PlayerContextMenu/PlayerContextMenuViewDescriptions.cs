using UnityEngine;

namespace Game.Battle.PlayerContextMenu
{
	[CreateAssetMenu(fileName = "PlayerContextMenuViewDescriptions", menuName = "ScriptableObjects/ViewDescription/PlayerContextMenuViewDescriptions")]
	public class PlayerContextMenuViewDescriptions : ScriptableObject
	{
		[field: SerializeField]
		public PlayerContextMenuViewDescription AddToGroup { get; private set; }

		[field: SerializeField]
		public PlayerContextMenuViewDescription AddFriend { get; private set; }

		[field: SerializeField]
		public PlayerContextMenuViewDescription AddToClan { get; private set; }

		[field: SerializeField]
		public PlayerContextMenuViewDescription Chat { get; private set; }

		[field: SerializeField]
		public PlayerContextMenuViewDescription Report { get; private set; }

		[field: SerializeField]
		public PlayerContextMenuViewDescription AddToBlacklist { get; private set; }

		[field: SerializeField]
		public PlayerContextMenuViewDescription RemoveFromBlacklist { get; private set; }
	}
}
