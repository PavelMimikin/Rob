using System;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Global.ModalDialog.DoubleInfoPanel
{
	[Serializable]
	public class ModalInfoPanel
	{
		[SerializeField]
		private LocalizeStringEvent _header;

		[SerializeField]
		private LocalizeStringEvent _text;

		[SerializeField]
		private GameObject _warningPanel;

		public void Set(bool isWarningPanelActive, LocalizedString header, IText text)
		{
		}

		public void Clear()
		{
		}
	}
}
