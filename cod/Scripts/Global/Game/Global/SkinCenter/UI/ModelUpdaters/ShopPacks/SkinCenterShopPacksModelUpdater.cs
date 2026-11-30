using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.SkinCenter.UI.Models;
using GameStates;
using Models.Models.ShopPacks;
using Network.Connection;

namespace Game.Global.SkinCenter.UI.ModelUpdaters.ShopPacks
{
	public class SkinCenterShopPacksModelUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public SkinCenterShopPacksModelUpdater(SkinCenterShopPacksModel skinCenterShopPacksModel, ShopPackOwnershipModel shopPackOwnership, GlobalModel globalModel, IRoomConnection roomConnection, RoomConnectionInfo connectionInfo, INow now, GlobalScreenContent globalScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
