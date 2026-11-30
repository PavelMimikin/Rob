using Common.ReactCore;

namespace UnityEngine.UIElements.DropMenu
{
	public class DropMenuFocusController : IController
	{
		private readonly DropMenuModel _model;

		private readonly VisualElement _targetView;

		private readonly VisualElement _dropMenuView;

		private bool _isTargetFocused;

		private bool _isDropMenuFocused;

		public DropMenuFocusController(DropMenuModel model, VisualElement targetView, VisualElement dropMenuView)
		{
		}

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}

		private void OnTargetFocusOut(FocusOutEvent blurEvent)
		{
		}

		private void OnTargetFocusIn(FocusInEvent evt)
		{
		}

		private void OnDropMenuFocusOut(FocusOutEvent blurEvent)
		{
		}

		private void OnDetachEvent(DetachFromPanelEvent evt)
		{
		}

		private void OnDropMenuFocusIn(FocusInEvent evt)
		{
		}

		private void UpdateFocus()
		{
		}
	}
}
