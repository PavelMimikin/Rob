using Common.ReactCore;

namespace UnityEngine.UIElements.DropMenu
{
	public class DropMenuItemController : IController
	{
		private readonly string _value;

		private readonly DropMenuModel _model;

		private readonly VisualElement _container;

		private readonly DropItemView _view;

		public DropMenuItemController(string value, DropMenuModel model, VisualElement container)
		{
		}

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}

		private void OnViewClicked(MouseDownEvent evt)
		{
		}

		private void OnFilterChanged(string oldvalue, string newvalue)
		{
		}

		private void OnSelectedChanged(string oldvalue, string newvalue)
		{
		}
	}
}
