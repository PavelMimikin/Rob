using Content.ContentWrappers;
using UnityEngine;

namespace Game.Global.ModalDialog.DoubleInfoPanel
{
	public class ModalDoubleInfoPanelView : MonoBehaviour, IComponentContent
	{
		[field: SerializeField]
		public ModalInfoPanel LeftInfoPanel { get; private set; }

		[field: SerializeField]
		public ModalInfoPanel RightInfoPanel { get; private set; }

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
