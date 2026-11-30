using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.PlotContainer;
using Models.Models.BreachStateEntity;
using Models.Models.InteractableObjectOpened;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.References.PlotContainers;

namespace Models.Models.PlotContainer
{
	public class PlotContainerModel
	{
		[CompilerGenerated]
		private readonly LocationPlotContainerDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003CPlotContainerOpenedModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotContainerInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotContainerDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CInteractPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachStateEntityModel _003CBreachStateEntityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		public LocationPlotContainerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public InteractableObjectOpenedModel PlotContainerOpenedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotContainerOpenedModel_003Ek__BackingField;
			}
		}

		public PlotContainerInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public PlotContainerDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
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

		public PlotContainerModel(LocationPlotContainerDescription description, PlotContainerData data)
		{
		}
	}
}
