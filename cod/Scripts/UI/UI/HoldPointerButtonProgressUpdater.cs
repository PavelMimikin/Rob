using Core.Pool;
using Core.Updater;
using UnityEngine.InputSystem;

namespace UI
{
	public class HoldPointerButtonProgressUpdater : UpdaterPoolItem, IUpdater
	{
		private InputAction _holdAction;

		private HoldPointerButtonView _buttonView;

		private bool _focusOnPress;

		private bool _simulatePointerUpDown;

		private bool _wasPressed;

		public HoldPointerButtonProgressUpdater Init(InputAction holdAction, HoldPointerButtonView buttonView, bool focusOnPress, bool simulatePointerUpDown)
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
