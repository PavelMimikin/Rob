using Core.Updater;
using Game.Battle.Target;
using Game.Shared.Models;

namespace Game.Battle.Use
{
	public class KeyboardUseViewUpdater : IUpdater
	{
		private const int _disableState = 0;

		private const int _enableState = 1;

		private readonly PreferredTargetModel _targetModel;

		private readonly KeyboardUseView _useView;

		private readonly GlobalUISoundModel _uiSoundModel;

		private int _previousActionIndex;

		private int _previousIndex;

		public KeyboardUseViewUpdater(PreferredTargetModel targetModel, KeyboardUseView useView, GlobalUISoundModel uiSoundModel)
		{
		}

		public void Update()
		{
		}
	}
}
