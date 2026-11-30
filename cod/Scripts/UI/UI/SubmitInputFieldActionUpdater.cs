using System;
using Core.Updater;

namespace UI
{
	public class SubmitInputFieldActionUpdater : IUpdater
	{
		private readonly Action _onSubmit;

		private readonly InputFieldView _inputField;

		public SubmitInputFieldActionUpdater(Action onSubmit, InputFieldView inputField)
		{
		}

		public void Update()
		{
		}
	}
}
