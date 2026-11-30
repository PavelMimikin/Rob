using UI;
using UnityEngine;

namespace Game.Global.Tutorial
{
	public class TutorialFinishDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView Accept { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: SerializeField]
		public ClickButtonView CloseBg { get; private set; }
	}
}
