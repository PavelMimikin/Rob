using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.BinaryStream;

namespace ClientCore.BattleIncomingPackets;

public record UpdateDiffBattleIncomingPacket(long FromTickIndex, long TickIndex, IBinaryReadStream Stream) : BattleDataPacket(0L, null)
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

	public long FromTickIndex { get; set; }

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
	public virtual bool Equals(UpdateDiffBattleIncomingPacket? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected UpdateDiffBattleIncomingPacket(UpdateDiffBattleIncomingPacket original)
		: base(0L, null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out long FromTickIndex, out long TickIndex, out IBinaryReadStream Stream)
	{
		FromTickIndex = default;
		TickIndex = default;
		Stream = null;
	}
}
