using Models.Data;
using Models.Models.MetalDetectorDestroy;
using Models.Models.MetalDetectorInitialize;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.MetalDetector;

namespace Models.Models.MetalDetector;

public class MetalDetectorModel
{
	public int Id { get; }

	public PhysicsBodyId DetectAreaBodyId { get; set; }

	public LocationMetalDetectorDescription Description { get; }

	public IPrimitiveModel<bool> IsSignal { get; }

	public MetalDetectorInitializeModel MetalDetectorInitializeModel { get; }

	public MetalDetectorDestroyModel MetalDetectorDestroyModel { get; }

	public MetalDetectorModel(int id, MetalDetectorData data)
	{
	}
}
