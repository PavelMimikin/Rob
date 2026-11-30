using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.BinaryStream;

namespace ClientCore.BattleIncomingPackets
{
	public abstract class BattleDataPacket : IEquatable<BattleDataPacket>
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

		public long TickIndex { get; set; }

		public IBinaryReadStream Stream { get; set; }

		protected BattleDataPacket(long TickIndex, IBinaryReadStream Stream)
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
		public static bool operator !=(BattleDataPacket left, BattleDataPacket right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(BattleDataPacket left, BattleDataPacket right)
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
		public virtual bool Equals(BattleDataPacket other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BattleDataPacket([System.Runtime.CompilerServices.Nullable(1)] BattleDataPacket original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long TickIndex, out IBinaryReadStream Stream)
		{
			TickIndex = default(long);
			Stream = null;
		}
	}
}
