using Models.Models.PhysicsAwakeObserver;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.SimpleDotPhysicsSourceModel;
using Models.Models.SimpleDotPhysicsStateModel;
using Models.Models.TransformModel;
using Models.References.Battle;
using Models.References.Character.Customizer;

namespace Models.Models.LootModel
{
	public interface ILootModel
	{
		int Id { get; }

		IPrimitiveModel<int> SpawnTickIndex { get; }

		ITransformModel Transform { get; }

		IPositionModel InteractPositionModel { get; }

		IPrimitiveModel<CharacterBagDescription> BagDescription { get; }

		IPrimitiveModel<PlayerRoleDescription> Role { get; }

		bool LootChanged { get; set; }

		ISimpleDotPhysicsSourceModel PhysicsSource { get; }

		ISimpleDotPhysicsStateModel PhysicsState { get; }

		PhysicsAwakeObserverModel PhysicsAwakeObserver { get; }
	}
}
