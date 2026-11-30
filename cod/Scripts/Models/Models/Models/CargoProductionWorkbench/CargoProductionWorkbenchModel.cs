using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbenchDestroy;
using Models.Models.CargoProductionWorkbenchInitialize;
using Models.Models.CargoProductionWorkbenchResultCargoSlot;
using Models.Models.CargoProductionWorkbenchUpgrades;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.CargoProductionWorkbench;

namespace Models.Models.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchModel
	{
		[CompilerGenerated]
		private readonly CargoProductionWorkbenchSlotDescription _003CSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoProductionWorkbenchDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationCargoProductionWorkbenchDescription _003CLocationDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoProductionWorkbenchInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoProductionWorkbenchDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CargoProductionWorkbenchRecipeDescription> _003CRecipe_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CResultCountLeft_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoProductionWorkbenchUpgradesModel _003CUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoProductionWorkbenchResultCargoSlotDescription, CargoProductionWorkbenchResultCargoSlotModel> _003CResultCargoSlots_003Ek__BackingField;

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public CargoProductionWorkbenchSlotDescription SlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescription_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public LocationCargoProductionWorkbenchDescription LocationDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationDescription_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchDestroyModel DestroyModel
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

		public IPrimitiveModel<CargoProductionWorkbenchRecipeDescription> Recipe
		{
			[CompilerGenerated]
			get
			{
				return _003CRecipe_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> EndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> ResultCountLeft
		{
			[CompilerGenerated]
			get
			{
				return _003CResultCountLeft_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchUpgradesModel Upgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgrades_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<CargoProductionWorkbenchResultCargoSlotDescription, CargoProductionWorkbenchResultCargoSlotModel> ResultCargoSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CResultCargoSlots_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchModel(CargoProductionWorkbenchSlotDescription slot, CargoProductionWorkbenchDescription description, LocationCargoProductionWorkbenchDescription locationDescription, CargoProductionWorkbenchData data)
		{
		}
	}
}
