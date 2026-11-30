using Core;
using Core.Updater;
using Game.Battle.Entities.Plot.CashLoot;
using Models.Models.PrimitiveModel;
using Models.References.Battle;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class EnableCashZoneForCharacterByRoleUpdater : IUpdater
	{
		private readonly CashZoneSoundView _cashZoneSoundView;

		private readonly IPrimitiveModel<PlayerRoleDescription> _role;

		public EnableCashZoneForCharacterByRoleUpdater(CashZoneSoundView cashZoneSoundView, IPrimitiveModel<PlayerRoleDescription> role, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
