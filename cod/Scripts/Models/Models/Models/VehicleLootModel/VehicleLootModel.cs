using System.Runtime.CompilerServices;
using Models.Data.VehicleLoot;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.SimpleDotPhysicsSourceModel;
using Models.Models.SimpleDotPhysicsStateModel;
using Models.Models.TransformModel;

namespace Models.Models.VehicleLootModel
{
	public class VehicleLootModel : IVehicleLootModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CSpawnTickIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITransformModel _003CTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CInteractPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISimpleDotPhysicsSourceModel _003CPhysicsSource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISimpleDotPhysicsStateModel _003CPhysicsState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PhysicsAwakeObserverModel _003CPhysicsAwakeObserver_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> SpawnTickIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnTickIndex_003Ek__BackingField;
			}
		}

		public ITransformModel Transform
		{
			[CompilerGenerated]
			get
			{
				return _003CTransform_003Ek__BackingField;
			}
		}

		public IPositionModel InteractPositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPositionModel_003Ek__BackingField;
			}
		}

		public bool LootChanged { get; set; }

		public IPrimitiveModel<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public ISimpleDotPhysicsSourceModel PhysicsSource
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsSource_003Ek__BackingField;
			}
		}

		public ISimpleDotPhysicsStateModel PhysicsState
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsState_003Ek__BackingField;
			}
		}

		public PhysicsAwakeObserverModel PhysicsAwakeObserver
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsAwakeObserver_003Ek__BackingField;
			}
		}

		public VehicleLootModel(int id, VehicleLootData data)
		{
		}
	}
}
