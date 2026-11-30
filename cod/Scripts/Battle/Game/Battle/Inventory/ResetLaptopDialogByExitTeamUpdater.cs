using Core.Updater;
using Game.Battle.Laptop;
using Game.Shared.Models.Screens;
using Models.Models.IPartyMemberAccessModel;

namespace Game.Battle.Inventory
{
	public class ResetLaptopDialogByExitTeamUpdater : IUpdater
	{
		private readonly IPartyMemberAccessModel _partyMemberAccessModel;

		private readonly IScreenModel _screenModel;

		private readonly long _characterPublicId;

		private readonly long _traderPublicId;

		public ResetLaptopDialogByExitTeamUpdater(IPartyMemberAccessModel partyMemberAccessModel, long characterPublicId, LaptopDialogModel laptopDialogModel, long traderPublicId)
		{
		}

		public void Update()
		{
		}
	}
}
