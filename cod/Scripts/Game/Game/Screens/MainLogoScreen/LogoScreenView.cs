using System.Threading.Tasks;
using AK.Wwise;
using Framework.Core.Unit;
using Game.Global;
using UnityEngine;

namespace Game.Screens.MainLogoScreen
{
	public class LogoScreenView : MonoBehaviour
	{
		private static readonly int _logoAnimationHash;

		[SerializeField]
		private Animator _logoAnimation;

		[SerializeField]
		private AnimatorEventView _animationEventView;

		[SerializeField]
		private Event _eventView;

		private TaskCompletionSource<Unit> _logoAnimationTask;

		private GameObject _soundEmitter;

		private bool _wasHide;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void Hide()
		{
		}

		public Task ShowLogo(GameObject soundEmitter)
		{
			return null;
		}
	}
}
