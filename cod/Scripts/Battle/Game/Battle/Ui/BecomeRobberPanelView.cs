using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Ui
{
	public abstract class BecomeRobberPanelView : MonoBehaviour
	{
		[SerializeField]
		private Image _progressImage;

		[SerializeField]
		private GameObject EffectButtonContainer;

		[SerializeField]
		private Animation EffectButton;

		private bool? _isAnimationActive;

		[field: SerializeField]
		public BecomeRobberPanelHighlightView BecomeRobberPanelHighlightView { get; private set; }

		private void Awake()
		{
		}

		public void SetVisibleEffectButton(bool value)
		{
		}

		public void SetProgress(float progress)
		{
		}
	}
}
