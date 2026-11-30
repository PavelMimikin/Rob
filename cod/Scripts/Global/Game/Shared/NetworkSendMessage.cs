using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Ecs.Message;
using Network.Connection;

namespace Game.Shared
{
	public class NetworkSendMessage : IEquatable<NetworkSendMessage>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IRoomConnection RoomConnection { get; set; }

		public IMessage Message { get; set; }

		public bool ClearCommandAfterSending { get; set; }

		public NetworkSendMessage(IRoomConnection RoomConnection, IMessage Message, bool ClearCommandAfterSending = false)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(NetworkSendMessage left, NetworkSendMessage right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(NetworkSendMessage left, NetworkSendMessage right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(NetworkSendMessage other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NetworkSendMessage([System.Runtime.CompilerServices.Nullable(1)] NetworkSendMessage original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IRoomConnection RoomConnection, out IMessage Message, out bool ClearCommandAfterSending)
		{
			RoomConnection = null;
			Message = null;
			ClearCommandAfterSending = default(bool);
		}
	}
}
