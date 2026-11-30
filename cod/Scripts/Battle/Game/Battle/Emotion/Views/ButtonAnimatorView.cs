using UnityEngine;

namespace Game.Battle.Emotion.Views
{
	public class ButtonAnimatorView : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		private bool _isActive;

		private static readonly int Highlighted;

		private static readonly int Normal;

		private static readonly int Pressed;

		private static readonly int Disabled;

		private void OnEnable()
		{
		}

		public void SetHover()
		{
		}

		public void SetNormal()
		{
		}

		public void SetPressed()
		{
		}

		public void SetActive(bool isActive)
		{
		}

		public void SetForceActive(bool isActive)
		{
		}

		private void UpdateActive()
		{
		}
	}
}
