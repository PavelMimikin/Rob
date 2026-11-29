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

namespace Models.Data.Party;

public class BattlePartyMemberData : CompositeData
{
	public IPrimitiveData<int> X { get; }

	public IPrimitiveData<int> Y { get; }

	public IPrimitiveData<int> Z { get; }

	public IPrimitiveData<int> RySector { get; }

	public IPrimitiveData<int> EntityId { get; }

	public IPrimitiveData<int> Health { get; }

	public IPrimitiveData<int> Armor { get; }

	public IPrimitiveData<InventoryItemDescription> EquipArmorItem { get; }

	public IPrimitiveData<PlayerRoleDescription> PublicRoleDescription { get; }

	public IPrimitiveData<int> HideObjectEntityId { get; }

	public IPrimitiveData<long> ArrestTs { get; }

	public IPrimitiveData<ArrestStateDescription> ArrestState { get; }

	public IPrimitiveData<long> InterruptArrestingTs { get; }

	public IPrimitiveData<PartyReadyCheckStatusDescription> ReadyCheckStatus { get; }

	public IPrimitiveData<long> KnockoutEndTs { get; }

	public IPrimitiveData<KnockoutPhaseDescription> KnockoutPhase { get; }

	public IPrimitiveData<long> ReviveEndTs { get; }

	public IPrimitiveData<VehicleSeatSlotDescription> InVehicleSeatSlot { get; }

	public IPrimitiveData<VehicleTypeDescription> InVehicleType { get; }

	public IPrimitiveData<int> InVehicleEntityId { get; }

	public IPrimitiveData<bool> HasMark { get; }

	public IPrimitiveData<float> MarkX { get; }

	public IPrimitiveData<float> MarkY { get; }

	public IPrimitiveData<float> MarkZ { get; }

	public IPrimitiveData<PingMarkTypeDescription> PingMarkType { get; }

	public IPrimitiveData<float> PingMarkX { get; }

	public IPrimitiveData<float> PingMarkY { get; }

	public IPrimitiveData<float> PingMarkZ { get; }

	public IPrimitiveData<long> PingMarkTs { get; }

	public IPrimitiveData<CharacterControllerStateDescription> CharacterControllerState { get; }

	public IPrimitiveData<long> SurrenderTs { get; }

	public IPrimitiveData<long> ImmuneEndTs { get; }

	public IPrimitiveData<long> HoldingCellReleaseTs { get; }

	public IPrimitiveData<bool> IsCopRewardBoxEmpty { get; }

	public BattlePartyMemberData(IPrimitiveData<int> x, IPrimitiveData<int> y, IPrimitiveData<int> z, IPrimitiveData<int> rySector, IPrimitiveData<int> health, IPrimitiveData<int> armor, IPrimitiveData<InventoryItemDescription> equipArmorItem, IPrimitiveData<PlayerRoleDescription> publicRoleDescription, IPrimitiveData<int> hideObjectEntityId, IPrimitiveData<long> arrestTs, IPrimitiveData<ArrestStateDescription> arrestState, IPrimitiveData<long> interruptArrestingTs, IPrimitiveData<PartyReadyCheckStatusDescription> readyCheckStatus, IPrimitiveData<long> knockoutEndTs, IPrimitiveData<KnockoutPhaseDescription> knockoutPhase, IPrimitiveData<long> reviveEndTs, IPrimitiveData<VehicleSeatSlotDescription> inVehicleSeatSlot, IPrimitiveData<int> inVehicleEntityId, IPrimitiveData<bool> hasMark, IPrimitiveData<float> markX, IPrimitiveData<float> markY, IPrimitiveData<float> markZ, IPrimitiveData<PingMarkTypeDescription> pingMarkType, IPrimitiveData<float> pingMarkX, IPrimitiveData<float> pingMarkY, IPrimitiveData<float> pingMarkZ, IPrimitiveData<long> pingMarkTs, IPrimitiveData<VehicleTypeDescription> inVehicleType, IPrimitiveData<CharacterControllerStateDescription> characterControllerState, IPrimitiveData<long> surrenderTs, IPrimitiveData<long> immuneEndTs, IPrimitiveData<long> holdingCellReleaseTs, IPrimitiveData<bool> isCopRewardBoxEmpty)
	{
	}

	public BattlePartyMemberData(IPrimitiveData<int> x, IPrimitiveData<int> y, IPrimitiveData<int> z, IPrimitiveData<int> rySector, LocationDescription locationDescription, LocationBoundsModel locationBoundsModel)
	{
	}
}
