using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1;

[MessagePackObject(false)]
public struct Rect
{
	[Key(0)]
	public float x { get; set; } = 0f;

	[Key(1)]
	public float y { get; set; } = 0f;

	[Key(2)]
	public float width { get; set; } = 0f;

	[Key(3)]
	public float height { get; set; } = 0f;

	[SerializationConstructor]
	public Rect(float x, float y, float width, float height)
	{
	}

	public Rect(Vector2 position, Vector2 size)
	{
	}

	public Rect(Rect source)
	{
	}
}
