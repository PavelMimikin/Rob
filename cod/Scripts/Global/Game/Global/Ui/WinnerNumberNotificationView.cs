using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.UI
{
	public class WinnerNumberNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private AnimationClip _redAnimationClip;

		[SerializeField]
		private AnimationClip _blackAnimationClip;

		[SerializeField]
		private AnimationClip _greenAnimationClip;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void SetMessage(int winnerNumber)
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
