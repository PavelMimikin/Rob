using UnityEngine;

namespace Game.Global.Chat
{
	public class MiniChatView : MonoBehaviour
	{
		[field: SerializeField]
		public RectTransform Parent { get; private set; }

		[field: SerializeField]
		public RectTransform Viewport { get; private set; }

		[field: SerializeField]
		public float Spacing { get; private set; }

		[field: SerializeField]
		public float MinRequiredGap { get; private set; }
	}
}
