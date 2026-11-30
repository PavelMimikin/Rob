using Content.ContentWrappers;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.Global.ModalDialog.IconInfoPanel
{
	public class ModalIconInfoPanelView : MonoBehaviour, IComponentContent
	{
		[SerializeField]
		private Image _icon;

		[SerializeField]
		private LocalizeStringEvent _nameLabel;

		[SerializeField]
		private LocalizeStringEvent _valueLabel;

		public void Set(Sprite icon, IText nameLabel, IText valueLabel)
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
