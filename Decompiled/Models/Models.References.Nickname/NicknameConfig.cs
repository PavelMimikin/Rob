using References.Attributes;

namespace Models.References.Nickname;

[BinarySerializable]
public class NicknameConfig
{
	public long RenameCooldown { get; }

	public NicknameConfig(long renameCooldown)
	{
	}
}
