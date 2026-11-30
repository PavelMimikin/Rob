using System.Collections.Generic;
using ClientCore.CharacterSlotsModel;
using Core;
using Core.Updater;
using Models.Models.BattleCharacterSlots;
using Models.Models.ClanBattle;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.References.ClanBattle;
using Models.References.Location;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleFlagIsUnderAttackUpdater : IUpdater
	{
		private readonly ClanBattleFlagHudView _hud;

		private readonly ClanBattleModel _clanBattleModel;

		private readonly LocationDescription _location;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PhysicsSceneModel _scene;

		private readonly PhysicsBodiesModel _bodies;

		private readonly ClientCharacterSlotsModel _slotsModel;

		private readonly List<PhysicsBodyId> _bodyIds;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		public ClanBattleFlagIsUnderAttackUpdater(ClanBattleFlagHudView hud, BattleModel battleModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private FlagState GetClanBattleFlagState(LocationClanBattleConquestObjectDescription contestedObject)
		{
			return FlagState.Idle;
		}

		private void CheckByCharactersInVehicle(LocationClanBattleConquestObjectDescription contestedObject, PhysicsBodyId bodyId, ref bool hasAttacker, ref bool hasDefender)
		{
		}

		private void CheckByCharacter(LocationClanBattleConquestObjectDescription contestedObject, PhysicsBodyId bodyId, ref bool hasAttacker, ref bool hasDefender)
		{
		}

		private bool IsAttacker(BattleCharacterSlotModel slotModel)
		{
			return false;
		}

		private bool IsDefender(BattleCharacterSlotModel slotModel)
		{
			return false;
		}

		private void Dispose()
		{
		}
	}
}
