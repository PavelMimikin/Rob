using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.ModalDialog.Views
{
	public class HoldPointerView : MonoBehaviour
	{
		[field: SerializeField]
		public HoldPointerButtonView HoldPointerButtonView { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Text { get; private set; }
	}
}
