using Common.ReactCore;

namespace UnityEngine.UIElements.DropMenu
{
	public class DropMenuSelectedItemModelController : IController
	{
		private readonly DropMenuModel _model;

		private readonly VisualElement _targetView;

		private readonly VisualElement _textInput;

		private readonly DropMenuView _dropMenuView;

		public DropMenuSelectedItemModelController(DropMenuModel model, VisualElement targetView, VisualElement textInput, DropMenuView dropMenuView)
		{
		}

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}

		private void OnFilterChanged(string oldvalue, string newvalue)
		{
		}

		private void OnKeyDown(KeyDownEvent evt)
		{
		}
	}
}
