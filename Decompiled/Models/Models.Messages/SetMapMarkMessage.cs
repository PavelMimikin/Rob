using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class SetMapMarkMessage : Message
{
	private readonly IPrimitiveData<float> _x;

	private readonly IPrimitiveData<float> _y;

	private readonly IPrimitiveData<float> _z;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public override string Type => null;

	public SetMapMarkMessage(float x, float y, float z)
	{
	}

	public SetMapMarkMessage()
	{
	}
}
