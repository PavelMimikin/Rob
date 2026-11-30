using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.UI
{
	public class ClanInfoProtectorView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<string, string> _protectorLabel;

		[SerializeField]
		private StateGroup _protectorStateGroup;

		[SerializeField]
		private Image _emblem;

		public void SetHide()
		{
		}

		public void SetLoadingState()
		{
		}

		public void SetProtectorName(string defenderTag, string defenderName)
		{
		}

		public void SetEmblem(Sprite sprite)
		{
		}
	}
}
