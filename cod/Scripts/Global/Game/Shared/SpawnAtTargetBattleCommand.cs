using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;

namespace Game.Shared
{
	public class SpawnAtTargetBattleCommand : ReviveCommand, IEquatable<SpawnAtTargetBattleCommand>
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

		public UserTargetBattleDescription Description { get; set; }

		public SpawnAtTargetBattleCommand(UserTargetBattleDescription Description)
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
		public static bool operator !=(SpawnAtTargetBattleCommand left, SpawnAtTargetBattleCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SpawnAtTargetBattleCommand left, SpawnAtTargetBattleCommand right)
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
		public sealed override bool Equals(ReviveCommand other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(SpawnAtTargetBattleCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SpawnAtTargetBattleCommand([System.Runtime.CompilerServices.Nullable(1)] SpawnAtTargetBattleCommand original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out UserTargetBattleDescription Description)
		{
			Description = null;
		}
	}
}
