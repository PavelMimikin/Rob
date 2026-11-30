using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UIElements
{
	[AddComponentMenu("UI Toolkit/Panel Raycaster (UI Toolkit)")]
	public class PanelRaycaster : BaseRaycaster, IRuntimePanelComponent
	{
		private BaseRuntimePanel m_Panel;

		private static ScreenOverlayPanelPicker panelPicker;

		public IPanel panel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private GameObject selectableGameObject
		{
			get
			{
				return null;
			}
		}

		public override int sortOrderPriority
		{
			get
			{
				return 0;
			}
		}

		public override int renderOrderPriority
		{
			get
			{
				return 0;
			}
		}

		public override Camera eventCamera
		{
			get
			{
				return null;
			}
		}

		private void RegisterCallbacks()
		{
		}

		private void UnregisterCallbacks()
		{
		}

		private void OnPanelDestroyed()
		{
		}

		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
		}
	}
}
