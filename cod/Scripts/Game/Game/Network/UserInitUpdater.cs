using ClientCore.ApplyDataUpdater;
using Core.Updater;
using Game.Global.UserInited;
using Models.Models.UserRegion;

namespace Game.Network
{
	public class UserInitUpdater : IUpdater
	{
		private readonly ReceivedRequestsModel _userReceivedRequestsModel;

		private readonly ReceivedRequestsModel _regionUserReceivedRequestsModel;

		private readonly InitedModel _userInitedModel;

		private readonly InitedModel _regionUserInitedModel;

		private readonly UserRegionModel _userRegionModel;

		public UserInitUpdater(ReceivedRequestsModel userReceivedRequestsModel, ReceivedRequestsModel regionUserReceivedRequestsModel, InitedModel userInitedModel, InitedModel regionUserInitedModel, UserRegionModel userRegionModel)
		{
		}

		public void Update()
		{
		}
	}
}
