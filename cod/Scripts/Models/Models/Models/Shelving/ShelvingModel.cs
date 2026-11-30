using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.Shelving;
using Models.Models.BreachStateEntity;
using Models.Models.CargoInventory;
using Models.Models.DescriptionModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.ShelvingDestroy;
using Models.Models.ShelvingInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.Shelving;

namespace Models.Models.Shelving
{
	public class ShelvingModel
	{
		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003CShelvingOpenedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationShelvingDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryModel _003CCargoInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShelvingInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ShelvingDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CBreachStateEntityModel_003Ek__BackingField;

		public InteractableObjectOpenedModel ShelvingOpenedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingOpenedModel_003Ek__BackingField;
			}
		}

		public DescriptionModel<LocationShelvingDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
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

		public ShelvingInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public ShelvingDestroyModel DestroyModel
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

		public BreachStateEntityModel BreachStateEntityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachStateEntityModel_003Ek__BackingField;
			}
		}

		public ShelvingModel(ShelvingData data)
		{
		}
	}
}
