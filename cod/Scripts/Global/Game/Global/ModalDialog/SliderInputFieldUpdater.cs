using Core.Pool;
using Core.Updater;

namespace Game.Global.ModalDialog
{
	public class SliderInputFieldUpdater : UpdaterPoolItem, IUpdater
	{
		private SliderInputFieldModel _fieldModel;

		private SliderInputFieldView _fieldView;

		private int _previousValue;

		public SliderInputFieldUpdater Init(SliderInputFieldModel fieldModel, SliderInputFieldView fieldView)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void ParseInputFieldValue()
		{
		}

		private void SetValue(int value)
		{
		}

		private void SetValueClampMinMax(int value)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
