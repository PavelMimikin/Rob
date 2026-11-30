using Core.Updater;
using Game.Global.Localization;
using Game.Global.Sectors;
using Game.Realm.ConquestSector.Model;
using Game.Realm.ConquestSector.View;
using Models.Models.Realm;
using UI;

namespace Game.Realm.ConquestSector.Updater
{
	public class ConquestSectorDialogViewUpdater : IUpdater
	{
		private readonly ConquestSectorDialogModel _model;

		private readonly ConquestSectorDialogView _view;

		private global::UI.Money _money;

		public ConquestSectorDialogViewUpdater(ConquestSectorDialogModel model, ConquestSectorDialogView view, SectorsViewDescription sectorsViewDescription, GlobalLocalizationKeys localizationKeys, RealmVersion realmVersion)
		{
		}

		public void Update()
		{
		}
	}
}
