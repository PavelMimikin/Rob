using UI;
using UnityEngine;

namespace Game.Global.Chat
{
	public class ChatContextView : MonoBehaviour
	{
		private RectTransform _rectTransform;

		private readonly Vector3[] _corners;

		[field: SerializeField]
		public TextLabel<string, string> Title { get; private set; }

		[field: SerializeField]
		public RectTransform Parent { get; private set; }

		private RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public bool IsPointInsideRect(Vector2 worldPoint)
		{
			return false;
		}
	}
}
