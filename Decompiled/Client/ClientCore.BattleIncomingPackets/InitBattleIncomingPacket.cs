using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.BinaryStream;

namespace ClientCore.BattleIncomingPackets;

public record InitBattleIncomingPacket(long TickIndex, IBinaryReadStream Stream) : BattleDataPacket(0L, null)
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(InitBattleIncomingPacket? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected InitBattleIncomingPacket(InitBattleIncomingPacket original)
		: base(0L, null)
	{
	}

	[CompilerGenerated]
	public new void Deconstruct(out long TickIndex, out IBinaryReadStream Stream)
	{
		TickIndex = default;
		Stream = null;
	}
}
