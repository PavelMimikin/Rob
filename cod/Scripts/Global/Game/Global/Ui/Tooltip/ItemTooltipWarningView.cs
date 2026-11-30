using JetBrains.Annotations;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.UI.Tooltip
{
	public class ItemTooltipWarningView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _container;

		[SerializeField]
		private LocalizeStringEvent _warning1;

		[SerializeField]
		private LocalizeStringEvent _warning2;

		private GameObject _warning1GameObject;

		private GameObject _warning2GameObject;

		public void SetWarnings([CanBeNull] IText warning1, [CanBeNull] IText warning2)
		{
		}

		public void Hide()
		{
		}
	}
}
