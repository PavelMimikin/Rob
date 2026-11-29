using Models.Data;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.SimpleDotPhysicsSourceModel;
using Models.Models.SimpleDotPhysicsStateModel;
using Models.Models.TransformModel;
using Models.References.Battle;
using Models.References.Character.Customizer;

namespace Models.Models.LootModel;

public class LootModel : ILootModel
{
	public int Id { get; }

	public IPrimitiveModel<int> SpawnTickIndex { get; }

	public ITransformModel Transform { get; }

	public IPositionModel InteractPositionModel { get; }

	public IPrimitiveModel<CharacterBagDescription> BagDescription { get; }

	public IPrimitiveModel<PlayerRoleDescription> Role { get; }

	public bool LootChanged { get; set; }

	public ISimpleDotPhysicsSourceModel PhysicsSource { get; }

	public ISimpleDotPhysicsStateModel PhysicsState { get; }

	public PhysicsAwakeObserverModel PhysicsAwakeObserver { get; }

	public LootModel(int id, LootData data)
	{
	}
}
