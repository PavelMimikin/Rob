using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Inputs;
using Models.Models.Vip;
using UnityEngine;

namespace Game.Global.UI.SideMenu.Dialog.Updaters
{
	public class SideMenuDialogUpdater : IUpdater
	{
		private readonly CompositeUpdater _updaters;

		public SideMenuDialogUpdater(GlobalModel globalModel, IRegisterDisposable disposable, InputActions inputActions, InputHandlersManager inputHandlersManager, Transform canvasParent, GlobalScreenContent globalScreenContent, VipModel vipModel, INow now, UpdaterPool updaterPool)
		{
		}

		public void Update()
		{
		}
	}
}
