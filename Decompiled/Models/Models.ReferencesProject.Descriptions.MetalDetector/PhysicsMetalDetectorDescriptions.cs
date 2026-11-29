using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Enum;
using Models.References.MetalDetector;

namespace Models.ReferencesProject.Descriptions.MetalDetector;

public static class PhysicsMetalDetectorDescriptions
{
	private static readonly Enum<PhysicsMetalDetectorDescription> _enum;

	public static ReadOnlyEnum<PhysicsMetalDetectorDescription> Enum => null;

	public static PhysicsMetalDetectorDescription MetalDetectorDescription1 { get; }

	public static PhysicsMetalDetectorDescription MetalDetectorDescription2 { get; }

	public static PhysicsMetalDetectorDescription MetalDetectorDescription3 { get; }

	private static PhysicsMetalDetectorDescription New(Vector3 detectAreaSize, IReadOnlyList<PhysicBoxDescription> colliders)
	{
		return null;
	}
}
