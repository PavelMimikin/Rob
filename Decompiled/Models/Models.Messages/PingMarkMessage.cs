using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class PingMarkMessage : Message
{
	private readonly IPrimitiveData<PingMarkTypeDescription> _type;

	private readonly IPrimitiveData<float> _x;

	private readonly IPrimitiveData<float> _y;

	private readonly IPrimitiveData<float> _z;

	public PingMarkTypeDescription MarkType => null;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public override string Type => null;

	public PingMarkMessage(PingMarkTypeDescription type, float x, float y, float z)
	{
	}

	public PingMarkMessage()
	{
	}
}
