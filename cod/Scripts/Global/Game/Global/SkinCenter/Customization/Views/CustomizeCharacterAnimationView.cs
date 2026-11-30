using UnityEngine;

namespace Game.Global.SkinCenter.Customization.Views
{
	public class CustomizeCharacterAnimationView : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		private AnimatorOverrideController _controller;

		private bool _isInited;

		public AnimatorOverrideController Controller
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		private void Awake()
		{
		}

		private void Init()
		{
		}

		public void PlayAction(int index)
		{
		}

		public void ResetActionTrigger()
		{
		}

		public void PlayEmotion(int index)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
