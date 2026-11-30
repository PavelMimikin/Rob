using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanParticipantsContainerView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView Invite { get; private set; }

		[field: SerializeField]
		public Transform ScrollContent { get; private set; }

		[field: SerializeField]
		public ScrollRect ScrollRect { get; private set; }

		[field: SerializeField]
		public ClanParticipantContextMenuView ContextMenu { get; private set; }
	}
}
