using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.Models.CargoChargeWorkbenchDestroy;
using Models.Models.CargoChargeWorkbenchInitialize;
using Models.Models.CargoChargeWorkbenchUpgrades;
using Models.Models.CargoInventory;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.CargoChargeWorkbench;

namespace Models.Models.CargoChargeWorkbench
{
	public class CargoChargeWorkbenchModel
	{
		[CompilerGenerated]
		private readonly PlotBuildingCargoChargeWorkbenchSlotDescription _003CPlotBuildingCargoChargeWorkbenchSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoChargeWorkbenchDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationCargoChargeWorkbenchDescription _003CLocationCargoChargeWorkbenchDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoChargeWorkbenchInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoChargeWorkbenchDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryModel _003CCargoInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CLastUpdateTsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoChargeWorkbenchUpgradesModel _003CUpgrades_003Ek__BackingField;

		public PlotBuildingCargoChargeWorkbenchSlotDescription PlotBuildingCargoChargeWorkbenchSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCargoChargeWorkbenchSlotDescription_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public LocationCargoChargeWorkbenchDescription LocationCargoChargeWorkbenchDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationCargoChargeWorkbenchDescription_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchDestroyModel DestroyModel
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

		public CargoInventoryModel CargoInventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> LastUpdateTsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLastUpdateTsModel_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchUpgradesModel Upgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgrades_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchModel(PlotSlotDescription plotSlotDescription, PlotBuildingCargoChargeWorkbenchSlotDescription slot, CargoChargeWorkbenchDescription description, LocationCargoChargeWorkbenchDescription locationDescription, CargoChargeWorkbenchData data)
		{
		}
	}
}
