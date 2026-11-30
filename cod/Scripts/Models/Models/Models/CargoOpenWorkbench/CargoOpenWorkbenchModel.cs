using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.CargoOpenWorkbenchDestroy;
using Models.Models.CargoOpenWorkbenchInitialize;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.CargoOpenWorkbenchUpgrades;
using Models.Physics.PhysicsBodies;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;

namespace Models.Models.CargoOpenWorkbench
{
	public class CargoOpenWorkbenchModel
	{
		[CompilerGenerated]
		private readonly PlotBuildingCargoWorkbenchSlotDescription _003CPlotBuildingCargoWorkbenchSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoOpenWorkbenchDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationCargoOpenWorkbenchDescription _003CLocationCargoOpenWorkbenchDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotModel> _003CSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoOpenWorkbenchInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoOpenWorkbenchDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoOpenWorkbenchUpgradesModel _003CUpgradesModel_003Ek__BackingField;

		public PlotBuildingCargoWorkbenchSlotDescription PlotBuildingCargoWorkbenchSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCargoWorkbenchSlotDescription_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public LocationCargoOpenWorkbenchDescription LocationCargoOpenWorkbenchDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationCargoOpenWorkbenchDescription_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotModel> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchDestroyModel DestroyModel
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

		public CargoOpenWorkbenchUpgradesModel UpgradesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradesModel_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchModel(PlotBuildingCargoWorkbenchSlotDescription slot, CargoOpenWorkbenchDescription description, LocationCargoOpenWorkbenchDescription locationDescription, CargoOpenWorkbenchData data)
		{
		}

		public bool TryGetEmptySlot(out CargoOpenWorkbenchSlotModel slotModel)
		{
			slotModel = null;
			return false;
		}

		private bool IsSlotAvailable(CargoOpenWorkbenchSlotDescription slot)
		{
			return false;
		}
	}
}
