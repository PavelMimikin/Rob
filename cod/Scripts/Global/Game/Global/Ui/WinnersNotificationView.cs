using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.UI
{
	public class WinnersNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private Animation _animation;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void SetMessage(string winnersList)
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void Reset()
		{
		}
	}
}
