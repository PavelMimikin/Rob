using UI;
using UnityEngine;

namespace Game.Global
{
	public class SwitchRealmFriendsTooltipView : MonoBehaviour
	{
		[field: SerializeField]
		public RectTransform Transform { get; private set; }

		[field: SerializeField]
		public GameObject Title { get; private set; }

		[field: SerializeField]
		public Transform LinesParent { get; private set; }

		[field: SerializeField]
		public TextLabel<int> OthersLabel { get; private set; }
	}
}
