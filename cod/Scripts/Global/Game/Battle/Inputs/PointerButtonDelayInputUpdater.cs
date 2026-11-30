using Core.Pool;
using Core.Updater;
using UI;

namespace Game.Battle.Inputs
{
	public class PointerButtonDelayInputUpdater : UpdaterPoolItem, IUpdater
	{
		public enum TriggerMode
		{
			Hover = 0,
			Press = 1
		}

		private InputModel _inputModel;

		private PointerButtonView _button;

		private TriggerMode _triggerMode;

		private float _delayTime;

		public PointerButtonDelayInputUpdater Init(InputModel inputModel, PointerButtonView button, TriggerMode triggerMode, float delayTime)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
