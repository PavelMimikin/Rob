using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Location;

namespace Game.Shared
{
	public class FindRobberyCommand : INetworkCommand, IEquatable<FindRobberyCommand>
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

		public LocationDescription Description { get; set; }

		public FindRobberyCommand(LocationDescription Description)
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
		public static bool operator !=(FindRobberyCommand left, FindRobberyCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(FindRobberyCommand left, FindRobberyCommand right)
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
		public virtual bool Equals(FindRobberyCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected FindRobberyCommand([System.Runtime.CompilerServices.Nullable(1)] FindRobberyCommand original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocationDescription Description)
		{
			Description = null;
		}
	}
}
