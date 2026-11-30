using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Clan;

namespace Game.Global.Clan.ClanSearch
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ClanSearchFilter : IEquatable<ClanSearchFilter>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class ByName : ClanSearchFilter, IEquatable<ByName>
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
			public static bool operator !=(ByName left, ByName right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ByName left, ByName right)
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
			public sealed override bool Equals(ClanSearchFilter other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ByName other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ByName(ByName original)
				: base(null)
			{
			}

			public ByName()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class ByParameters : ClanSearchFilter, IEquatable<ByParameters>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public bool OpenedOnly { get; set; }

			public ClanLanguageDescription Language { get; set; }

			public ByParameters(bool OpenedOnly, ClanLanguageDescription Language)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ByParameters left, ByParameters right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ByParameters left, ByParameters right)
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
			public sealed override bool Equals(ClanSearchFilter other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ByParameters other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ByParameters([System.Runtime.CompilerServices.Nullable(1)] ByParameters original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out bool OpenedOnly, out ClanLanguageDescription Language)
			{
				OpenedOnly = default(bool);
				Language = null;
			}
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(ClanSearchFilter left, ClanSearchFilter right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ClanSearchFilter left, ClanSearchFilter right)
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
		public virtual bool Equals(ClanSearchFilter other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ClanSearchFilter(ClanSearchFilter original)
		{
		}

		protected ClanSearchFilter()
		{
		}
	}
}
