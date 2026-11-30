using Core.Updater;
using Game.Steam;
using Models.Models.PublicId;
using Models.Models.RegionUserRealm;
using Models.Models.UserRegion;

namespace Game.Global.Steam
{
	public class SteamUpdater : IUpdater
	{
		private readonly PublicIdModel _publicIdModel;

		private readonly UserRegionModel _userRegionModel;

		private readonly RegionUserRealmModel _realmModel;

		private readonly ISteamAdapter _steamAdapter;

		private long _publicId;

		private string _region;

		private int _realmId;

		public SteamUpdater(GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}

		private void UpdatePublicId()
		{
		}

		private void UpdateRealm()
		{
		}
	}
}
