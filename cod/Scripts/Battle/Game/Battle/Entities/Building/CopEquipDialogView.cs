using Game.Global.UI;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Entities.Building
{
	public class CopEquipDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public InputTextView CloseButtonHint { get; private set; }

		[field: SerializeField]
		public ScrollRect Scroll { get; private set; }

		[field: SerializeField]
		public RectTransform CardParent { get; private set; }
	}
}
