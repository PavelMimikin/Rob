using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class SetPlatformMessage : Message
{
	private readonly IPrimitiveData<PlatformDescription> _platform;

	public PlatformDescription Platform => null;

	public override string Type => null;

	public SetPlatformMessage(PlatformDescription platform)
	{
	}

	public SetPlatformMessage()
	{
	}
}
