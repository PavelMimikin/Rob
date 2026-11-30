using Content;
using Core;
using Core.Updater;
using Game.UI;
using UnityEngine;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsEmblemCellUpdater : IUpdater
	{
		private readonly ClanSettingsDialogModel _dialogModel;

		private readonly int _index;

		private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions;

		private readonly int _emblemsPerPage;

		private readonly ClanCellEmblemView _view;

		private int _currentPage;

		public ClanSettingsEmblemCellUpdater(ClanSettingsDialogModel dialogModel, Transform emblemsContent, int index, ClanEmblemViewDescriptions clanEmblemViewDescriptions, IComponentInstantiateContent<ClanCellEmblemView> clanCellEmblemView, int emblemsPerPage, ClickableItemsModel<int> emblemClickableItemsModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateEmblem(int emblemIndex)
		{
		}
	}
}
