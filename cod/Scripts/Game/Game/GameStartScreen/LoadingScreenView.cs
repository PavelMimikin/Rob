using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.GameStartScreen
{
	public class LoadingScreenView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _root;

		[SerializeField]
		private LocalizeStringEvent _progress;

		[SerializeField]
		private Image _progressBar;

		[SerializeField]
		private GameObject _downloadingContentProgressRoot;

		[SerializeField]
		private TextMeshProUGUI _downloadingProgressLabel;

		[SerializeField]
		private StateGroup _deviceState;

		[SerializeField]
		private Image _background;

		private const float DefaultStepDuration = 1f;

		private const float OverdueFillRate = 0.1f;

		private float _targetFillAmount;

		private float _maxFillAmount;

		private float _fillSpeed;

		[field: SerializeField]
		public LoadingTipPanelView LoadingTipPanelView { get; private set; }

		private void Awake()
		{
		}

		private void Clear()
		{
		}

		private void Update()
		{
		}

		public void SetProgress(int progressPercentage, int maxProgressPercentage, float expectedDuration)
		{
		}

		public void SetBackground(Sprite background)
		{
		}

		public void SetDescription(LocalizedString text)
		{
		}

		public void SetVisible(bool visible)
		{
		}

		public void SetContentDownloadingProgressVisible(bool isVisible)
		{
		}

		public void SetDownloadingProgressText(string downloadingProgressDescription)
		{
		}
	}
}
