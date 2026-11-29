using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Ecs.Message;
using Network.Connection;

namespace Game.Shared;

public record NetworkSendMessage(IRoomConnection RoomConnection, IMessage Message, bool ClearCommandAfterSending = false)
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

	public IRoomConnection RoomConnection { get; set; }

	public IMessage Message { get; set; }

	public bool ClearCommandAfterSending { get; set; }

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
	public virtual bool Equals(NetworkSendMessage? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected NetworkSendMessage(NetworkSendMessage original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IRoomConnection RoomConnection, out IMessage Message, out bool ClearCommandAfterSending)
	{
		RoomConnection = null;
		Message = null;
		ClearCommandAfterSending = default;
	}
}
