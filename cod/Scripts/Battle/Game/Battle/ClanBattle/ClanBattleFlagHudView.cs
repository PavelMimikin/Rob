using Game.Battle.Markers;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleFlagHudView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _sizeState;

		[SerializeField]
		private StateGroup _teamState;

		[SerializeField]
		private GameObject _animationContainer;

		[SerializeField]
		private Image _progress;

		[SerializeField]
		private GameObject _captureText;

		[SerializeField]
		private Animation _glowAnimation;

		[SerializeField]
		private GameObject _container;

		private bool? _isAnimationActive;

		[field: SerializeField]
		public EnumStateElement<FlagState> FlagState { get; private set; }

		public void SetSize(FlagSizeState state)
		{
		}

		public void SetTeam(ClanBattleFlagState state)
		{
		}

		public void SetProgress(float value)
		{
		}

		public void ShowCaptureText(bool isActive)
		{
		}

		public void PlayGlowAnimation(bool value)
		{
		}

		public void SetActiveContainer(bool isActive)
		{
		}
	}
}
