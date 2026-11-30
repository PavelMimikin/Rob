using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Codex.Views
{
	public class CodexPageElementView : MonoBehaviour
	{
		private IText _currentTitle;

		[SerializeField]
		private StateElementBase _activeNotify;

		[SerializeField]
		private LocalizeStringEvent _title;

		private bool? _selected;

		[field: SerializeField]
		public CompositeButtonView Button { get; private set; }

		[field: SerializeField]
		private Animator ButtonAnimation { get; set; }

		public void SetSelected(bool value)
		{
		}

		private void OnEnable()
		{
		}

		public void SetNotify(bool notify)
		{
		}

		public void SetTitle(IText title)
		{
		}
	}
}
