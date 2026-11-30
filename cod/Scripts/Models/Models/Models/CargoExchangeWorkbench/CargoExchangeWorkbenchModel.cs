using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbenchDestroy;
using Models.Models.CargoExchangeWorkbenchInitialize;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoWorkbench;

namespace Models.Models.CargoExchangeWorkbench
{
	public class CargoExchangeWorkbenchModel
	{
		[CompilerGenerated]
		private readonly PlotBuildingCargoWorkbenchSlotDescription _003CPlotBuildingCargoWorkbenchSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoExchangeWorkbenchDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationCargoExchangeWorkbenchDescription _003CLocationCargoExchangeWorkbenchDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoExchangeWorkbenchInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoExchangeWorkbenchDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> _003CSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription>> _003CSpeedupUpgradeSlotModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> _003CAdditionalSlotUpgradeSlotModels_003Ek__BackingField;

		public PlotBuildingCargoWorkbenchSlotDescription PlotBuildingCargoWorkbenchSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCargoWorkbenchSlotDescription_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public LocationCargoExchangeWorkbenchDescription LocationCargoExchangeWorkbenchDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationCargoExchangeWorkbenchDescription_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription>> SpeedupUpgradeSlotModels
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupUpgradeSlotModels_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradeSlotModels
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlotUpgradeSlotModels_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchModel(PlotBuildingCargoWorkbenchSlotDescription slot, CargoExchangeWorkbenchDescription description, LocationCargoExchangeWorkbenchDescription locationDescription, CargoExchangeWorkbenchData data)
		{
		}

		public bool TryGetEmptySlot(out CargoExchangeWorkbenchSlotModel slotModel)
		{
			slotModel = null;
			return false;
		}

		private bool IsSlotAvailable(CargoExchangeWorkbenchSlotModel slotModel)
		{
			return false;
		}
	}
}
