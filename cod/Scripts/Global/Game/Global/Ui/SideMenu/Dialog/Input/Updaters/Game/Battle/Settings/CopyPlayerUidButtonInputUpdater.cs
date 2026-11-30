using Core.Updater;
using UI;
using UnityEngine.Localization;

namespace Game.Global.UI.SideMenu.Dialog.Input.Updaters.Game.Battle.Settings
{
	public sealed class CopyPlayerUidButtonInputUpdater : IUpdater
	{
		private readonly CompositeButtonView _clickButtonView;

		private readonly GlobalModel _globalModel;

		private readonly LocalizedString _playerUidCopiedLocalizedString;

		public CopyPlayerUidButtonInputUpdater(CompositeButtonView clickButtonView, GlobalModel globalModel, LocalizedString playerUidCopiedLocalizedString)
		{
		}

		public void Update()
		{
		}
	}
}
