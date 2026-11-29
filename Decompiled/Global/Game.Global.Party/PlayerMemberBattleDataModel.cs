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

namespace Game.Global.Party;

public class PlayerMemberBattleDataModel : IMemberBattleDataModel
{
	private readonly BattleCharacterModel _battleCharacterModel;

	private readonly PlayerBattleModel _playerBattleModel;

	public PartyReadyCheckStatusDescription ReadyCheckBecomeRobberStatusDescription => null;

	public long EntityId => 0L;

	public int Health => 0;

	public int Armor => 0;

	public PlayerRoleDescription Role => null;

	public InventoryItemDescription EquipArmorItem => null;

	public int HideObjectEntityId => 0;

	public long ArrestTs => 0L;

	public ArrestStateDescription ArrestStateDescription => null;

	public long InterruptArrestingTs => 0L;

	public long KnockoutEndTs => 0L;

	public KnockoutPhaseDescription KnockoutPhase => null;

	public long ReviveEndTs => 0L;

	public bool IsInVehicle => false;

	public int InVehicleEntityId => 0;

	public bool HasMark => false;

	public bool IsCopRewardBoxEmpty => false;

	public Vector3 Mark
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public Vector3 PingMark
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public PingMarkTypeDescription PingMarkType => null;

	public long PingMarkTs => 0L;

	public CharacterControllerStateDescription CharacterControllerState => null;

	public bool IsSurrendering => false;

	public bool IsImmunity => false;

	public long ImmuneEndTs => 0L;

	public long HoldingCellReleaseTs => 0L;

	public PlayerMemberBattleDataModel(BattleCharacterModel battleCharacterModel, PlayerBattleModel playerBattleModel)
	{
	}
}
