using Common.ReactCore;

namespace UnityEngine.UIElements.DropMenu
{
	public class DropMenuTextFieldFilterModelController : IController
	{
		private readonly BaseField<string> _view;

		private readonly Property<string> _model;

		public DropMenuTextFieldFilterModelController(Property<string> model, TextInputBaseField<string> view)
		{
		}

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}

		private void OnFieldChanged(ChangeEvent<string> evt)
		{
		}

		private void OnValueChanged(string oldValue, string newValue)
		{
		}
	}
}
