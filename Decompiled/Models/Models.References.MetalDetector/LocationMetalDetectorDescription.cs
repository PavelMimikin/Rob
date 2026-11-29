using System;
using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MetalDetector;

[BinarySerializable]
public class LocationMetalDetectorDescription : MyEnumItem
{
	public int EntityId { get; }

	public Func<MetalDetectorDescription> DescriptionFunc { get; }

	public MetalDetectorDescription Description => null;

	public Vector3 Position { get; }

	public Quaternion Rotation { get; }

	public LocationMetalDetectorDescription(string id, int index, int entityId, Func<MetalDetectorDescription> descriptionFunc, Vector3 position, Quaternion rotation)
		: base(null, 0)
	{
	}

	public static LocationMetalDetectorDescription New(string id, int index, int entityId, MetalDetectorDescription description, Vector3 position, Quaternion rotation)
	{
		return null;
	}
}
