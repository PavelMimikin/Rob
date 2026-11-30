using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.ClanBattle;

namespace Game.Battle.Map
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class BuildingProtector : IEquatable<BuildingProtector>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class NoProtector : BuildingProtector, IEquatable<NoProtector>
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
			public static bool operator !=(NoProtector left, NoProtector right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(NoProtector left, NoProtector right)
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
			public sealed override bool Equals(BuildingProtector other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(NoProtector other)
			{
				return false;
			}

			[CompilerGenerated]
			protected NoProtector(NoProtector original)
				: base(null)
			{
			}

			public NoProtector()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class BusinessProtector : BuildingProtector, IEquatable<BusinessProtector>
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

			public ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription { get; set; }

			public BusinessProtector(ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription)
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
			public static bool operator !=(BusinessProtector left, BusinessProtector right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(BusinessProtector left, BusinessProtector right)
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
			public sealed override bool Equals(BuildingProtector other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(BusinessProtector other)
			{
				return false;
			}

			[CompilerGenerated]
			protected BusinessProtector([System.Runtime.CompilerServices.Nullable(1)] BusinessProtector original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ClanConquestObjectTypeDescription ClanConquestObjectTypeDescription)
			{
				ClanConquestObjectTypeDescription = null;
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
		public static bool operator !=(BuildingProtector left, BuildingProtector right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(BuildingProtector left, BuildingProtector right)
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
		public virtual bool Equals(BuildingProtector other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BuildingProtector(BuildingProtector original)
		{
		}

		protected BuildingProtector()
		{
		}
	}
}
