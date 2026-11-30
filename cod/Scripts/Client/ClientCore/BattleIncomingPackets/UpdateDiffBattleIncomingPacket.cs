using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.BinaryStream;

namespace ClientCore.BattleIncomingPackets
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class UpdateDiffBattleIncomingPacket : BattleDataPacket, IEquatable<UpdateDiffBattleIncomingPacket>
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

		[System.Runtime.CompilerServices.NullableContext(0)]
		public UpdateDiffBattleIncomingPacket(long FromTickIndex, long TickIndex, IBinaryReadStream Stream)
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
		public static bool operator !=(UpdateDiffBattleIncomingPacket left, UpdateDiffBattleIncomingPacket right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(UpdateDiffBattleIncomingPacket left, UpdateDiffBattleIncomingPacket right)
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
		public virtual bool Equals(UpdateDiffBattleIncomingPacket other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UpdateDiffBattleIncomingPacket(UpdateDiffBattleIncomingPacket original)
			: base(0L, null)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		[CompilerGenerated]
		public void Deconstruct(out long FromTickIndex, out long TickIndex, out IBinaryReadStream Stream)
		{
			FromTickIndex = default(long);
			TickIndex = default(long);
			Stream = null;
		}
	}
}
