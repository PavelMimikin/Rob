using Core.Updater;
using Game.Global.UI;
using UnityEngine.InputSystem;

namespace Game.Battle
{
	public class UiVisibleCheatUpdater : IUpdater
	{
		private readonly InputAction _inputAction;

		private readonly UiContainersView _uiContainersView;

		public UiVisibleCheatUpdater(InputAction inputAction, UiContainersView uiContainersView)
		{
		}

		public void Update()
		{
		}
	}
}
