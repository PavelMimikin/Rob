using Core.Updater;
using Game.Shared.Models;
using UI;

namespace Game.Global.Checkbox
{
	public class CheckboxViewSoundUpdater : IUpdater
	{
		private readonly ToggleStateView _toggleView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private bool _value;

		public CheckboxViewSoundUpdater(ToggleStateView toggleView, GlobalUISoundModel uiSoundModel)
		{
		}

		public void Update()
		{
		}
	}
}
