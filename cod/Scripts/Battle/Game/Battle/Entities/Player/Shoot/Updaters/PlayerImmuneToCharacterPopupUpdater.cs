using System.Collections.Generic;
using ClientCore.CharacterSlotsModel;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.Party;
using Models.Models.BattleCharacter;

namespace Game.Battle.Entities.Player.Shoot.Updaters
{
	public class PlayerImmuneToCharacterPopupUpdater : IUpdater
	{
		private const long _delayImmuneShow = 500L;

		private readonly BattleCharacterModel _serverModel;

		private readonly ClientImmunePopupModel _immuneModel;

		private readonly PopupDamageModel _popupDamageModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly INow _now;

		private readonly PartyModel _partyModel;

		private readonly ClanBattleTeamsCacheModel _clanModel;

		private readonly ClientCharacterSlotsModel _slotsModel;

		private readonly Dictionary<BattleCharacterModel, long> _delayShowImmunePopups;

		private readonly HashSet<BattleCharacterModel> _removed;

		public PlayerImmuneToCharacterPopupUpdater(PlayerEntityModel playerEntityModel, GlobalModel globalModel, BattleModel battleModel, BattleScreenView battleScreenView)
		{
		}

		public void Update()
		{
		}

		private bool CanSetDamage(BattleCharacterModel target, ClientImmunePopupModel.DamageType type)
		{
			return false;
		}
	}
}
