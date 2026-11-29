using References.Attributes;

namespace Models.References.PersonalDisconnectTimer;

[BinarySerializable]
public class PersonalDisconnectTimerConfig
{
	public long PlayerLifeTime { get; }

	public long PlayerShownLifeTime { get; }

	public PersonalDisconnectTimerConfig(long playerLifeTime, long playerShownLifeTime)
	{
	}
}
