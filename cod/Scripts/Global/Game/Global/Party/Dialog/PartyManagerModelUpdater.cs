using Core;
using Core.Updater;

namespace Game.Global.Party.Dialog
{
	public class PartyManagerModelUpdater : IUpdater
	{
		private readonly PartyModel _partyModel;

		private readonly PartyManagerDialogModel _partyManagerDialogModel;

		public PartyManagerModelUpdater(PartyModel partyModel, PartyManagerDialogModel partyManagerDialogModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Dispose()
		{
		}
	}
}
