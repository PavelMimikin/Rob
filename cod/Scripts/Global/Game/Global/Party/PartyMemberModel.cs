using System.Runtime.CompilerServices;
using Game.Global.Character;
using Models.Data.Party;
using Models.Models.BattleCharacter;
using Models.Models.PlayerBattle;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;
using UnityEngine;

namespace Game.Global.Party
{
	public class PartyMemberModel
	{
		private readonly PartyMemberData _partyMemberData;

		public readonly LerpPositionModel PositionModel;

		public readonly CharacterRotationModel RotationModel;

		public readonly LerpPositionModel VehiclePositionModel;

		private IMemberBattleDataModel _characterInfo;

		private BattlePartyMemberData _battlePartyMemberData;

		[CompilerGenerated]
		private readonly int _003CIndex_003Ek__BackingField;

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public string Nickname
		{
			get
			{
				return null;
			}
		}

		public bool IsLeader
		{
			get
			{
				return false;
			}
		}

		public bool IsExist
		{
			get
			{
				return false;
			}
		}

		public bool IsInRealm
		{
			get
			{
				return false;
			}
		}

		public bool IsInSettlement
		{
			get
			{
				return false;
			}
		}

		public LocationDescription LocationCity
		{
			get
			{
				return null;
			}
		}

		public SettlementDescription Settlement
		{
			get
			{
				return null;
			}
		}

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public SettlementDescription PlotSettlement
		{
			get
			{
				return null;
			}
		}

		public SectorDescription PlotSector
		{
			get
			{
				return null;
			}
		}

		public bool IsInRobbery
		{
			get
			{
				return false;
			}
		}

		public bool IsInClanBattle
		{
			get
			{
				return false;
			}
		}

		public PartyReadyCheckStatusDescription ReadyCheckStatusDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsParticipatingInPartyEnter
		{
			get
			{
				return false;
			}
		}

		public string ClanTag
		{
			get
			{
				return null;
			}
		}

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return _003CIndex_003Ek__BackingField;
			}
		}

		public PartyMemberModel(int index, PartyMemberData partyMemberData)
		{
		}

		public void SetPlayerInfo(BattleCharacterModel battleCharacterModel, PlayerBattleModel playerBattleModel)
		{
		}

		public void SetCharacterInfo(BattlePartyMemberData battlePartyMemberData)
		{
		}

		public bool TryGetCharacterInfo(out IMemberBattleDataModel characterInfo)
		{
			characterInfo = null;
			return false;
		}

		public void ClearInfo()
		{
		}

		public void SyncTransformByData()
		{
		}

		public void SyncVehicleTransformByData(PartyVehicleData partyVehicleData)
		{
		}

		public void SyncTransformByEntity(Vector3 position, float yaw)
		{
		}

		public void SyncVehicleTransformByEntity(Vector3 position)
		{
		}
	}
}
