using Game.Global.UI.Camera;
using UnityEngine;

namespace Game.Global.Reputation
{
	public class KeyboardMouseReputationDialogView : ReputationDialogView
	{
		[field: SerializeField]
		public CameraHoverInputView HoverInputView { get; private set; }
	}
}
