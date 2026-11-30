using Core.Updater;
using Game.Global.Clan.Model;
using Models.Models.PublicId;

namespace Game.Global.Clan
{
	public class ClanMembersModelUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly PublicIdModel _publicIdModel;

		public ClanMembersModelUpdater(ClanModel clanModel, PublicIdModel publicIdModel)
		{
		}

		public void Update()
		{
		}
	}
}
