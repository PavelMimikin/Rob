using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	public class ReviveButtonModel : IEquatable<ReviveButtonModel>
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

		public LocalizedString Title { get; set; }

		public bool WithCooldown { get; set; }

		public bool IsHidden { get; set; }

		public ReviveButtonModel(LocalizedString Title, bool WithCooldown)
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
		public static bool operator !=(ReviveButtonModel left, ReviveButtonModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ReviveButtonModel left, ReviveButtonModel right)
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
		public virtual bool Equals(ReviveButtonModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ReviveButtonModel([System.Runtime.CompilerServices.Nullable(1)] ReviveButtonModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Title, out bool WithCooldown)
		{
			Title = null;
			WithCooldown = default(bool);
		}
	}
}
