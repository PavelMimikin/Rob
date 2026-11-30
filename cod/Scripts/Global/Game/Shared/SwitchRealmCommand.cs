using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global;

namespace Game.Shared
{
	public class SwitchRealmCommand : INetworkCommand, IEquatable<SwitchRealmCommand>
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

		public RealmEntry DestinationRealm { get; set; }

		public SwitchRealmCommand(RealmEntry DestinationRealm)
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
		public static bool operator !=(SwitchRealmCommand left, SwitchRealmCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SwitchRealmCommand left, SwitchRealmCommand right)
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
		public virtual bool Equals(SwitchRealmCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SwitchRealmCommand([System.Runtime.CompilerServices.Nullable(1)] SwitchRealmCommand original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out RealmEntry DestinationRealm)
		{
			DestinationRealm = null;
		}
	}
}
