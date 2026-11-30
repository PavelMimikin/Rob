using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.CryptoWorkbench;
using Models.Models.CryptoWorkbenchDestroy;
using Models.Models.CryptoWorkbenchInitialize;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.CryptoFarm;

namespace Models.Models.CryptoWorkbenchModel
{
	public class CryptoWorkbenchPublicModel
	{
		[CompilerGenerated]
		private readonly PlotBuildingCryptoWorkbenchSlotDescription _003CPlotBuildingCryptoWorkbenchSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CryptoWorkbenchDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsSlotsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationCryptoWorkbenchDescription _003CLocationCryptoWorkbenchDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CryptoWorkbenchInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CryptoWorkbenchDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		public PlotBuildingCryptoWorkbenchSlotDescription PlotBuildingCryptoWorkbenchSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotBuildingCryptoWorkbenchSlotDescription_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsActive_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsSlotsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSlotsEmpty_003Ek__BackingField;
			}
		}

		public LocationCryptoWorkbenchDescription LocationCryptoWorkbenchDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationCryptoWorkbenchDescription_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchDestroyModel DestroyModel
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

		public CryptoWorkbenchPublicModel(PlotBuildingCryptoWorkbenchSlotDescription slot, CryptoWorkbenchDescription description, LocationCryptoWorkbenchDescription locationDescription, CryptoWorkbenchPublicData data)
		{
		}
	}
}
