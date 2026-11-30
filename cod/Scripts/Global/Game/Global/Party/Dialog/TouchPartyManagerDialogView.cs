using UI;
using UnityEngine;

namespace Game.Global.Party.Dialog
{
	public class TouchPartyManagerDialogView : PartyManagerDialogView
	{
		[field: SerializeField]
		public ClickButtonView CloseButton { get; private set; }
	}
}
