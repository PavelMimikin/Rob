using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages;

public class CheatTeleportMessage : Message
{
	private readonly IPrimitiveData<float> _x;

	private readonly IPrimitiveData<float> _y;

	private readonly IPrimitiveData<float> _z;

	private readonly IPrimitiveData<float> _lx;

	private readonly IPrimitiveData<float> _ly;

	private readonly IPrimitiveData<float> _lz;

	public override string Type => null;

	public float X => 0f;

	public float Y => 0f;

	public float Z => 0f;

	public float Lx => 0f;

	public float Ly => 0f;

	public float Lz => 0f;

	public CheatTeleportMessage(float x, float y, float z, float lx, float ly, float lz)
	{
	}

	public CheatTeleportMessage()
	{
	}
}
