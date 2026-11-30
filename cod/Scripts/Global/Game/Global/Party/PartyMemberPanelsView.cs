using UnityEngine;

namespace Game.Global.Party
{
	public class PartyMemberPanelsView : MonoBehaviour
	{
		[field: SerializeField]
		public PartyMemberPanelView[] PartyMembers { get; private set; }
	}
}
