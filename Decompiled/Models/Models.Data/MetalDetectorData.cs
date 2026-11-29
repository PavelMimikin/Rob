using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.MetalDetector;

namespace Models.Data;

public class MetalDetectorData : CompositeData
{
	public LocationMetalDetectorDescription Description { get; }

	public IPrimitiveData<bool> IsSignal { get; }

	public MetalDetectorData(LocationMetalDetectorDescription description)
	{
	}
}
