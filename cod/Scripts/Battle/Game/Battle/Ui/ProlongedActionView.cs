using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Battle.Ui
{
	public class ProlongedActionView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _label;

		[SerializeField]
		private RectTransform _progress;

		public void SetProgress(float value)
		{
		}

		public void SetLabel(LocalizedString label)
		{
		}
	}
}
