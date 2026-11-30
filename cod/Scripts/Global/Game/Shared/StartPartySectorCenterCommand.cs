using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Realm;

namespace Game.Shared
{
	public class StartPartySectorCenterCommand : INetworkCommand, IEquatable<StartPartySectorCenterCommand>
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

		public StartPartySectorCenterCommand(SectorDescription Sector)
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
		public static bool operator !=(StartPartySectorCenterCommand left, StartPartySectorCenterCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(StartPartySectorCenterCommand left, StartPartySectorCenterCommand right)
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
		public virtual bool Equals(StartPartySectorCenterCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StartPartySectorCenterCommand([System.Runtime.CompilerServices.Nullable(1)] StartPartySectorCenterCommand original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out SectorDescription Sector)
		{
			Sector = null;
		}
	}
}
