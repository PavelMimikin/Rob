using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.ClientNotification;
using Models.Models.BattleCharacter;
using Models.Models.Car;
using Models.Models.OccupiedCharacterSlots;
using Models.Models.Parties;
using Models.Models.Realm;
using Models.Models.Roulette;
using Models.References;
using Models.References.Battle;
using Models.References.GrandHeist;
using Models.References.Grenade;
using Models.References.Location;
using Models.References.Weapon;

namespace Models.Models.BattleClientNotifications
{
	public class BattleClientNotificationsModel
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		private readonly ReadOnly.Dictionary<int, CarModel> _cars;

		private readonly IParties _parties;

		private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel;

		private readonly LocationDescription _location;

		private PlayerRoleDescription Robber
		{
			get
			{
				return null;
			}
		}

		private PlayerRoleDescription Cop
		{
			get
			{
				return null;
			}
		}

		public BattleClientNotificationsModel(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacters, ReadOnly.Dictionary<int, CarModel> cars, IParties parties, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel, LocationDescription location)
		{
		}

		public void NotifyAll(global::Models.ClientNotification.ClientNotification notification)
		{
		}

		private void NotifyAll(global::Models.ClientNotification.ClientNotification notification, Func<BattleCharacterModel, bool> predicate)
		{
		}

		private void Notify(BattleCharacterModel battleCharacterModel, global::Models.ClientNotification.ClientNotification notification)
		{
		}

		public void CriminalNeutralizeReward(int robberEntityId, long publicId, string name, string clanTag)
		{
		}

		public void CriminalNeutralized(long publicId, string name, string clanTag)
		{
		}

		public void CriminalFled(long publicId, string name, string clanTag)
		{
		}

		public void RobberArrested(long publicId, string robberName, string robberClanTag, bool isWanted)
		{
		}

		public void TakeSettlementTax(long publicId, string ownerName, string ownerClanTag)
		{
		}

		public void TakeConquestItemsCashReward(string clanName)
		{
		}

		public void CharacterKnockedOut(int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon, GrenadeDescription grenade)
		{
		}

		public void CharacterKnockoutFinish(int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon, GrenadeDescription grenade)
		{
		}

		public void CharacterMurdered(int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon, GrenadeDescription grenade)
		{
		}

		public void CharacterHandcuffed(int targetEntityId, bool targetIsDangerous, int actorEntityId, string actorName, string actorClanTag)
		{
		}

		public void CharacterArrested(int targetEntityId, bool targetIsDangerous, int actorEntityId, string actorName, string actorClanTag)
		{
		}

		public void LocationPlotAlarm(long ownerPublicId, string ownerName)
		{
		}

		public void GrandHeist(GrandHeistDescription grandHeist)
		{
		}

		public void RouletteBigWin(RouletteModel rouletteModel, long publicId, string ownerName, string clanTag, int reward)
		{
		}

		public void RouletteWinningNumber(RouletteModel rouletteModel)
		{
		}

		public void RouletteRoundResult(RouletteModel rouletteModel, [TupleElementNames(new string[] { "CharacterEntityId", "Reward" })] IReadOnlyCollection<ValueTuple<int, int>> winners)
		{
		}

		public void NewRealmCreated(int realmId, int firstWordIndex, int secondWordIndex, long startTs, RealmVersion realmVersion)
		{
		}

		private global::Models.ClientNotification.ClientNotification.KillLog CreateKillLogNotification(KillLogReasonDescription reason, int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon = null, GrenadeDescription grenade = null)
		{
			return null;
		}

		private global::Models.ClientNotification.ClientNotification.KillLog CreateNotification(KillLogReasonDescription reason, long targetPublicId, bool targetIsDangerous, string targetName, string targetClanTag, PlayerRoleDescription targetRole, long actorPublicId = 0L, bool actorIsDangerous = false, string actorName = null, string actorClanTag = null, PlayerRoleDescription actorRole = null, WeaponDescription weapon = null, GrenadeDescription grenade = null)
		{
			return null;
		}

		private bool TryGetPlayerInfo(int entityId, out long publicId, out string nickname, out string clanTag)
		{
			publicId = default(long);
			nickname = null;
			clanTag = null;
			return false;
		}

		private bool TryGetPublicId(int entityId, out long publicId)
		{
			publicId = default(long);
			return false;
		}
	}
}
