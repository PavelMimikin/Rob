using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Arrest;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Inventory;
using Models.References.Knockout;
using Models.References.Location;
using Models.References.Party;
using Models.References.Vehicle;
using Models.References.Vehicle.Seat;

namespace Models.Data.Party
{
	public class BattlePartyMemberData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CRySector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CHealth_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<InventoryItemDescription> _003CEquipArmorItem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PlayerRoleDescription> _003CPublicRoleDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CHideObjectEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CArrestTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ArrestStateDescription> _003CArrestState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CInterruptArrestingTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PartyReadyCheckStatusDescription> _003CReadyCheckStatus_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CKnockoutEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<KnockoutPhaseDescription> _003CKnockoutPhase_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CReviveEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleSeatSlotDescription> _003CInVehicleSeatSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<VehicleTypeDescription> _003CInVehicleType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CInVehicleEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasMark_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMarkX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMarkY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMarkZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PingMarkTypeDescription> _003CPingMarkType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CPingMarkX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CPingMarkY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CPingMarkZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPingMarkTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CharacterControllerStateDescription> _003CCharacterControllerState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSurrenderTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CImmuneEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CHoldingCellReleaseTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsCopRewardBoxEmpty_003Ek__BackingField;

		public IPrimitiveData<int> X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Y
		{
			[CompilerGenerated]
			get
			{
				return _003CY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> RySector
		{
			[CompilerGenerated]
			get
			{
				return _003CRySector_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Health
		{
			[CompilerGenerated]
			get
			{
				return _003CHealth_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Armor
		{
			[CompilerGenerated]
			get
			{
				return _003CArmor_003Ek__BackingField;
			}
		}

		public IPrimitiveData<InventoryItemDescription> EquipArmorItem
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipArmorItem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PlayerRoleDescription> PublicRoleDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicRoleDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> HideObjectEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjectEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ArrestTs
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ArrestStateDescription> ArrestState
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> InterruptArrestingTs
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptArrestingTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus
		{
			[CompilerGenerated]
			get
			{
				return _003CReadyCheckStatus_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> KnockoutEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<KnockoutPhaseDescription> KnockoutPhase
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutPhase_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ReviveEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CReviveEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleSeatSlotDescription> InVehicleSeatSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CInVehicleSeatSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveData<VehicleTypeDescription> InVehicleType
		{
			[CompilerGenerated]
			get
			{
				return _003CInVehicleType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> InVehicleEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CInVehicleEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasMark
		{
			[CompilerGenerated]
			get
			{
				return _003CHasMark_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MarkX
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MarkY
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MarkZ
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PingMarkTypeDescription> PingMarkType
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> PingMarkX
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> PingMarkY
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkY_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> PingMarkZ
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkZ_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PingMarkTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPingMarkTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CharacterControllerStateDescription> CharacterControllerState
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControllerState_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SurrenderTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSurrenderTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ImmuneEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CImmuneEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> HoldingCellReleaseTs
		{
			[CompilerGenerated]
			get
			{
				return _003CHoldingCellReleaseTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsCopRewardBoxEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCopRewardBoxEmpty_003Ek__BackingField;
			}
		}

		public BattlePartyMemberData(IPrimitiveData<int> x, IPrimitiveData<int> y, IPrimitiveData<int> z, IPrimitiveData<int> rySector, IPrimitiveData<int> health, IPrimitiveData<int> armor, IPrimitiveData<InventoryItemDescription> equipArmorItem, IPrimitiveData<PlayerRoleDescription> publicRoleDescription, IPrimitiveData<int> hideObjectEntityId, IPrimitiveData<long> arrestTs, IPrimitiveData<ArrestStateDescription> arrestState, IPrimitiveData<long> interruptArrestingTs, IPrimitiveData<PartyReadyCheckStatusDescription> readyCheckStatus, IPrimitiveData<long> knockoutEndTs, IPrimitiveData<KnockoutPhaseDescription> knockoutPhase, IPrimitiveData<long> reviveEndTs, IPrimitiveData<VehicleSeatSlotDescription> inVehicleSeatSlot, IPrimitiveData<int> inVehicleEntityId, IPrimitiveData<bool> hasMark, IPrimitiveData<float> markX, IPrimitiveData<float> markY, IPrimitiveData<float> markZ, IPrimitiveData<PingMarkTypeDescription> pingMarkType, IPrimitiveData<float> pingMarkX, IPrimitiveData<float> pingMarkY, IPrimitiveData<float> pingMarkZ, IPrimitiveData<long> pingMarkTs, IPrimitiveData<VehicleTypeDescription> inVehicleType, IPrimitiveData<CharacterControllerStateDescription> characterControllerState, IPrimitiveData<long> surrenderTs, IPrimitiveData<long> immuneEndTs, IPrimitiveData<long> holdingCellReleaseTs, IPrimitiveData<bool> isCopRewardBoxEmpty)
		{
		}

		public BattlePartyMemberData(IPrimitiveData<int> x, IPrimitiveData<int> y, IPrimitiveData<int> z, IPrimitiveData<int> rySector, LocationDescription locationDescription, LocationBoundsModel locationBoundsModel)
		{
		}
	}
}
