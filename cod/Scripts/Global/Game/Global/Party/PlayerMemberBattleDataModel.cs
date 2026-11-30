using Models.Models.BattleCharacter;
using Models.Models.PlayerBattle;
using Models.References;
using Models.References.Arrest;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Inventory;
using Models.References.Knockout;
using Models.References.Party;
using UnityEngine;

namespace Game.Global.Party
{
	public class PlayerMemberBattleDataModel : IMemberBattleDataModel
	{
		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly PlayerBattleModel _playerBattleModel;

		public PartyReadyCheckStatusDescription ReadyCheckBecomeRobberStatusDescription
		{
			get
			{
				return null;
			}
		}

		public long EntityId
		{
			get
			{
				return 0L;
			}
		}

		public int Health
		{
			get
			{
				return 0;
			}
		}

		public int Armor
		{
			get
			{
				return 0;
			}
		}

		public PlayerRoleDescription Role
		{
			get
			{
				return null;
			}
		}

		public InventoryItemDescription EquipArmorItem
		{
			get
			{
				return null;
			}
		}

		public int HideObjectEntityId
		{
			get
			{
				return 0;
			}
		}

		public long ArrestTs
		{
			get
			{
				return 0L;
			}
		}

		public ArrestStateDescription ArrestStateDescription
		{
			get
			{
				return null;
			}
		}

		public long InterruptArrestingTs
		{
			get
			{
				return 0L;
			}
		}

		public long KnockoutEndTs
		{
			get
			{
				return 0L;
			}
		}

		public KnockoutPhaseDescription KnockoutPhase
		{
			get
			{
				return null;
			}
		}

		public long ReviveEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsInVehicle
		{
			get
			{
				return false;
			}
		}

		public int InVehicleEntityId
		{
			get
			{
				return 0;
			}
		}

		public bool HasMark
		{
			get
			{
				return false;
			}
		}

		public bool IsCopRewardBoxEmpty
		{
			get
			{
				return false;
			}
		}

		public Vector3 Mark
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 PingMark
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public PingMarkTypeDescription PingMarkType
		{
			get
			{
				return null;
			}
		}

		public long PingMarkTs
		{
			get
			{
				return 0L;
			}
		}

		public CharacterControllerStateDescription CharacterControllerState
		{
			get
			{
				return null;
			}
		}

		public bool IsSurrendering
		{
			get
			{
				return false;
			}
		}

		public bool IsImmunity
		{
			get
			{
				return false;
			}
		}

		public long ImmuneEndTs
		{
			get
			{
				return 0L;
			}
		}

		public long HoldingCellReleaseTs
		{
			get
			{
				return 0L;
			}
		}

		public PlayerMemberBattleDataModel(BattleCharacterModel battleCharacterModel, PlayerBattleModel playerBattleModel)
		{
		}
	}
}
