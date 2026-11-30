using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.Global.SettingsDialog.Views
{
	public class SettingsElementView : MonoBehaviour
	{
		[SerializeField]
		private Image _frame;

		[SerializeField]
		private RectTransform _currentRect;

		[field: SerializeField]
		public LocalizedString DescriptionText { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent Title { get; private set; }

		[field: SerializeField]
		public Selectable Selectable { get; private set; }

		[field: SerializeField]
		public GameObject AdvancedTooltip { get; private set; }

		[field: SerializeField]
		public GameObject Error { get; private set; }

		public bool ContainsPoint(Vector2 point)
		{
			return false;
		}

		public void SetEnabledFrame(bool frameEnabled)
		{
		}

		public void SetAdvancedTooltip(GameObject advancedTooltip)
		{
		}
	}
}
