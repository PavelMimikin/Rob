using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	public class ActionReviveButtonModel : ReviveButtonModel, IEquatable<ActionReviveButtonModel>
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

		public Action Action { get; set; }

		public ActionReviveButtonModel(Action Action, LocalizedString Title, bool WithCooldown)
			: base(null, false)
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
		public static bool operator !=(ActionReviveButtonModel left, ActionReviveButtonModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ActionReviveButtonModel left, ActionReviveButtonModel right)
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
		public sealed override bool Equals(ReviveButtonModel other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(ActionReviveButtonModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ActionReviveButtonModel([System.Runtime.CompilerServices.Nullable(1)] ActionReviveButtonModel original)
			: base(null, false)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Action Action, out LocalizedString Title, out bool WithCooldown)
		{
			Action = null;
			Title = null;
			WithCooldown = default(bool);
		}
	}
}
