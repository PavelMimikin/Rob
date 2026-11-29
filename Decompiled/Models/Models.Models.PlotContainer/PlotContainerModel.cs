using System.Collections.Generic;
using Models.Data.Settlement.PlotContainer;
using Models.Models.BreachStateEntity;
using Models.Models.InteractableObjectOpened;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.References.PlotContainers;

namespace Models.Models.PlotContainer;

public class PlotContainerModel
{
	public LocationPlotContainerDescription Description { get; }

	public InteractDescription InteractDescription { get; }

	public InteractableObjectOpenedModel PlotContainerOpenedModel { get; }

	public PlotContainerInitializeModel InitializeModel { get; }

	public PlotContainerDestroyModel DestroyModel { get; }

	public IPositionModel InteractPositionModel { get; }

	public IPrimitiveModel<bool> IsEmpty { get; }

	public BreachStateEntityModel BreachStateEntityModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public PlotContainerModel(LocationPlotContainerDescription description, PlotContainerData data)
	{
	}
}
