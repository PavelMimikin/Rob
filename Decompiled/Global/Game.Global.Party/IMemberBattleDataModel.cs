using Models.References;
using Models.References.Arrest;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Inventory;
using Models.References.Knockout;
using Models.References.Party;
using UnityEngine;

namespace Game.Global.Party;

public interface IMemberBattleDataModel
{
	PartyReadyCheckStatusDescription ReadyCheckBecomeRobberStatusDescription { get; }

	long EntityId { get; }

	int Health { get; }

	int Armor { get; }

	PlayerRoleDescription Role { get; }

	InventoryItemDescription EquipArmorItem { get; }

	int HideObjectEntityId { get; }

	long ArrestTs { get; }

	ArrestStateDescription ArrestStateDescription { get; }

	long InterruptArrestingTs { get; }

	long KnockoutEndTs { get; }

	KnockoutPhaseDescription KnockoutPhase { get; }

	long ReviveEndTs { get; }

	bool IsInVehicle { get; }

	int InVehicleEntityId { get; }

	bool HasMark { get; }

	bool IsCopRewardBoxEmpty { get; }

	Vector3 Mark { get; }

	Vector3 PingMark { get; }

	PingMarkTypeDescription PingMarkType { get; }

	long PingMarkTs { get; }

	CharacterControllerStateDescription CharacterControllerState { get; }

	bool IsSurrendering { get; }

	bool IsImmunity { get; }

	long ImmuneEndTs { get; }

	long HoldingCellReleaseTs { get; }

	bool IsHandcuff => false;

	bool IsArresting => false;

	bool IsArrested => false;

	bool IsArrest => false;

	bool IsInterruptArresting => false;

	bool IsKnockout => false;

	bool IsRevive => false;

	bool IsSwimming => false;

	bool IsDetained => false;
}
