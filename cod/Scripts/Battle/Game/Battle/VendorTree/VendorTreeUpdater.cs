using Core;
using Core.Updater;
using Game.Battle.VendorTree.Models;
using Game.Common;
using Game.Global;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public VendorTreeUpdater(GlobalModel globalModel, VendorTreeDialogModel model, BattleCharacterModel battleCharacterModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, VendorTreeSettingsViewDescription settingsViewDescription, VendorTreeView view, RectTransform dialogContainer, VendorTreeViewContext viewContext, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
