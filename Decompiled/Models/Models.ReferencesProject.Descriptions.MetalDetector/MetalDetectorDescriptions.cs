using Framework.Replication.Enum;
using Models.References.MetalDetector;

namespace Models.ReferencesProject.Descriptions.MetalDetector;

public static class MetalDetectorDescriptions
{
	private static readonly Enum<MetalDetectorDescription> _enum;

	public static ReadOnlyEnum<MetalDetectorDescription> Enum => null;

	public static MetalDetectorDescription MetalDetector1 { get; }

	public static MetalDetectorDescription MetalDetector2 { get; }

	public static MetalDetectorDescription MetalDetector3 { get; }

	private static MetalDetectorDescription New(string id, PhysicsMetalDetectorDescription physicsDescription)
	{
		return null;
	}
}
