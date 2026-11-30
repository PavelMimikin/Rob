using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;
using Models.References.Realm;

namespace Game.Shared
{
	public class FindSettlementCommand : INetworkCommand, IEquatable<FindSettlementCommand>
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

		public SectorDescription Sector { get; set; }

		public SettlementDescription Settlement { get; set; }

		public FindSettlementCommand(SectorDescription Sector, SettlementDescription Settlement)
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
		public static bool operator !=(FindSettlementCommand left, FindSettlementCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(FindSettlementCommand left, FindSettlementCommand right)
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
		public virtual bool Equals(FindSettlementCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected FindSettlementCommand([System.Runtime.CompilerServices.Nullable(1)] FindSettlementCommand original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription Sector, out SettlementDescription Settlement)
		{
			Sector = null;
			Settlement = null;
		}
	}
}
