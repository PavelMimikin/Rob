using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;

namespace Game.Shared
{
	public class SwitchRegionCommand : INetworkCommand, IEquatable<SwitchRegionCommand>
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

		public RegionClusterDescription Region { get; set; }

		public SwitchRegionCommand(RegionClusterDescription Region)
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
		public static bool operator !=(SwitchRegionCommand left, SwitchRegionCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SwitchRegionCommand left, SwitchRegionCommand right)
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
		public virtual bool Equals(SwitchRegionCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SwitchRegionCommand([System.Runtime.CompilerServices.Nullable(1)] SwitchRegionCommand original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out RegionClusterDescription Region)
		{
			Region = null;
		}
	}
}
