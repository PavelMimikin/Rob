using Game.Global.Tattoo.Dialog.Elements;
using Game.Global.UI.BlackScreen;
using UnityEngine;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public TattooUnlockAnimationSubdialogView AnimationSubdialogView { get; private set; }

		[field: SerializeField]
		public BlackScreenView BlackScreen { get; private set; }
	}
}
