using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.BinaryStream;

namespace ClientCore.BattleIncomingPackets;

public abstract record BattleDataPacket(long TickIndex, IBinaryReadStream Stream)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public long TickIndex { get; set; }

	public IBinaryReadStream Stream { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(BattleDataPacket? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected BattleDataPacket(BattleDataPacket original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out long TickIndex, out IBinaryReadStream Stream)
	{
		TickIndex = default;
		Stream = null;
	}
}
