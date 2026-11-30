using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.DirtyCash;
using Game.Battle.VendorTree.Models;
using Models.Models.CharacterLaundering;
using Models.Models.Vip;

namespace Game.Battle.VendorTree
{
	public class VendorTreeDirtyCashCountModelUpdater : IUpdater
	{
		private readonly VendorTreeDialogModel _dialogModel;

		private readonly BattleModel _battleModel;

		private readonly DirtyCashModel _dirtyCashModel;

		private readonly CharacterLaunderingModel _characterLaundering;

		private readonly VipModel _vipModel;

		private readonly INow _now;

		private bool _isUnlockAvailable;

		public VendorTreeDirtyCashCountModelUpdater(BattleModel battleModel, DirtyCashModel dirtyCashModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateLaundering()
		{
		}

		private void UpdateAmount()
		{
		}
	}
}
