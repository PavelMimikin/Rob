using TMPro;
using UI;
using UnityEngine;

namespace Game.ReconnectScreen
{
	public class ReconnectScreenView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _description;

		[SerializeField]
		private ClickButtonView _reconnectView;

		private GameObject _gameObject;

		public ClickButtonView ReconnectButtonView
		{
			get
			{
				return null;
			}
		}

		private GameObject CachedGameObject
		{
			get
			{
				return null;
			}
		}

		public void SetActive(bool isActive)
		{
		}

		public void SetDescription(string text)
		{
		}
	}
}
