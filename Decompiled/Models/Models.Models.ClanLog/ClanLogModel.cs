using Framework.Replication.Data.Primitive;

namespace Models.Models.ClanLog;

public class ClanLogModel
{
	private readonly ByteArrayData _data;

	public bool HasData => false;

	public byte[] LogData => null;

	public ClanLogModel(ByteArrayData data)
	{
	}

	public void Set(byte[] bytes)
	{
	}

	public void Unset()
	{
	}
}
