using Game.Global.UI.ContextMenu;
using UI;
using UnityEngine;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanParticipantContextMenuView : MonoBehaviour
	{
		[field: SerializeField]
		public ContextMenuView ContextMenu { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Whisper { get; private set; }

		[field: SerializeField]
		public CompositeButtonView AddToBlackList { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RemoveFromBlackList { get; private set; }

		[field: SerializeField]
		public CompositeButtonView InviteToParty { get; private set; }

		[field: SerializeField]
		public CompositeButtonView MakeALeader { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SetRights { get; private set; }

		[field: SerializeField]
		public CompositeButtonView KickOut { get; private set; }
	}
}
