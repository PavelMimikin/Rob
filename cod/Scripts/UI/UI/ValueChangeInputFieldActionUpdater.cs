using System;
using Core.Updater;

namespace UI
{
	public class ValueChangeInputFieldActionUpdater : IUpdater
	{
		private readonly Action _onValueChanged;

		private readonly InputFieldView _inputField;

		public ValueChangeInputFieldActionUpdater(Action onValueChanged, InputFieldView inputField)
		{
		}

		public void Update()
		{
		}
	}
}
