using Core.Updater;
using Game.Global.Party;
using Models.Models.PublicId;

namespace Game.Network
{
	public class RegionUserPartyModelUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly PublicIdModel _publicIdModel;

		public RegionUserPartyModelUpdater(PartyModel partyModel, PublicIdModel publicIdModel)
		{
		}

		public void Update()
		{
		}
	}
}
