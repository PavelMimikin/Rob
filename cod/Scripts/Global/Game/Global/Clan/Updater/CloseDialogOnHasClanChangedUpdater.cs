using Core.Updater;
using Game.Global.Clan.Model;
using Game.Shared.Models.Screens;

namespace Game.Global.Clan.Updater
{
	public class CloseDialogOnHasClanChangedUpdater : IUpdater
	{
		private readonly IScreenModel _dialogModel;

		private readonly ClanModel _clanModel;

		private readonly bool _hasClan;

		public CloseDialogOnHasClanChangedUpdater(IScreenModel dialogModel, ClanModel clanModel)
		{
		}

		public void Update()
		{
		}
	}
}
