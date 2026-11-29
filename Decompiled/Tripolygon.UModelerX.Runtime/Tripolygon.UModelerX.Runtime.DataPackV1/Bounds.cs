using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(false)]
public struct Bounds
{
	[Key(0)]
	public Vector3 center { get; set; } = default;

	[IgnoreMember]
	public Vector3 extents { get; set; } = default;

	[Key(1)]
	public Vector3 size
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[SerializationConstructor]
	public Bounds(Vector3 center, Vector3 size)
	{
	}
}
