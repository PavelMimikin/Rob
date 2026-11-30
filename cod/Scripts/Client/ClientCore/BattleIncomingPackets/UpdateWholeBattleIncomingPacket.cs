using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.BinaryStream;

namespace ClientCore.BattleIncomingPackets
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class UpdateWholeBattleIncomingPacket : BattleDataPacket, IEquatable<UpdateWholeBattleIncomingPacket>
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

		[System.Runtime.CompilerServices.NullableContext(0)]
		public UpdateWholeBattleIncomingPacket(long TickIndex, IBinaryReadStream Stream)
			: base(0L, null)
		{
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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(UpdateWholeBattleIncomingPacket left, UpdateWholeBattleIncomingPacket right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(UpdateWholeBattleIncomingPacket left, UpdateWholeBattleIncomingPacket right)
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
		public sealed override bool Equals(BattleDataPacket other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(UpdateWholeBattleIncomingPacket other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UpdateWholeBattleIncomingPacket(UpdateWholeBattleIncomingPacket original)
			: base(0L, null)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		[CompilerGenerated]
		public new void Deconstruct(out long TickIndex, out IBinaryReadStream Stream)
		{
			TickIndex = default(long);
			Stream = null;
		}
	}
}
