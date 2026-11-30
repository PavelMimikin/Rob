using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.Storage;
using Models.Models.BreachStateEntity;
using Models.Models.DescriptionModel;
using Models.Models.InteractableObjectOpened;
using Models.Models.PrimitiveModel;
using Models.Models.StorageBoxDestroy;
using Models.Models.StorageBoxInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.Storage;

namespace Models.Models.StorageBox
{
	public class StorageBoxModel
	{
		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003CStorageBoxOpenedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StorageSlotDescription _003CSlotDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationStorageDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StorageBoxInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly StorageBoxDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CBreachStateEntityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		public InteractableObjectOpenedModel StorageBoxOpenedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageBoxOpenedModel_003Ek__BackingField;
			}
		}

		public StorageSlotDescription SlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotDescription_003Ek__BackingField;
			}
		}

		public DescriptionModel<LocationStorageDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public StorageBoxInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public StorageBoxDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEmpty_003Ek__BackingField;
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

		public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}

		public StorageBoxModel(StorageSlotDescription slotDescription, StorageBoxData data)
		{
		}
	}
}
