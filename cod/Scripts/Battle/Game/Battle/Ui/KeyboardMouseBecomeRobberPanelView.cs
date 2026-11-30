using Game.Global.UI;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class KeyboardMouseBecomeRobberPanelView : BecomeRobberPanelView
	{
		[field: SerializeField]
		public InputTextView InputTextView { get; private set; }
	}
}
