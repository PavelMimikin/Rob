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

		bool IsHandcuff
		{
			get
			{
				return false;
			}
		}

		bool IsArresting
		{
			get
			{
				return false;
			}
		}

		bool IsArrested
		{
			get
			{
				return false;
			}
		}

		bool IsArrest
		{
			get
			{
				return false;
			}
		}

		bool IsInterruptArresting
		{
			get
			{
				return false;
			}
		}

		bool IsKnockout
		{
			get
			{
				return false;
			}
		}

		bool IsRevive
		{
			get
			{
				return false;
			}
		}

		bool IsSwimming
		{
			get
			{
				return false;
			}
		}

		bool IsDetained
		{
			get
			{
				return false;
			}
		}
	}
}
