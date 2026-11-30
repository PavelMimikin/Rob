using Content.ContentWrappers;
using Game.Global.ModalDialog.Views;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.ModalDialog.Description
{
	public class ModalDescriptionView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private LocalizeStringEvent _localizeStringEvent;

		[SerializeField]
		private TextMeshProUGUI _text;

		public void SetAlignment(ModalAlignment modalAlignment)
		{
		}

		public void SetText(IText text)
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
