using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Cop;

namespace Game.Shared
{
	public class ReviveWithCopPresetCommand : ReviveCommand, IEquatable<ReviveWithCopPresetCommand>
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

		public CopPresetDescription CopPreset { get; set; }

		public ReviveWithCopPresetCommand(CopPresetDescription CopPreset)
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
		public static bool operator !=(ReviveWithCopPresetCommand left, ReviveWithCopPresetCommand right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ReviveWithCopPresetCommand left, ReviveWithCopPresetCommand right)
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
		public virtual bool Equals(ReviveWithCopPresetCommand other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ReviveWithCopPresetCommand([System.Runtime.CompilerServices.Nullable(1)] ReviveWithCopPresetCommand original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CopPresetDescription CopPreset)
		{
			CopPreset = null;
		}
	}
}
