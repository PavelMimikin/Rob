using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Shared;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	public class CommandReviveButtonModelWithHotKey : ReviveButtonModel, IEquatable<CommandReviveButtonModelWithHotKey>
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

		public ReviveCommand Command { get; set; }

		public InputAction HotKey { get; set; }

		public CommandReviveButtonModelWithHotKey(ReviveCommand Command, InputAction HotKey, LocalizedString Title, bool WithCooldown)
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
		public static bool operator !=(CommandReviveButtonModelWithHotKey left, CommandReviveButtonModelWithHotKey right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CommandReviveButtonModelWithHotKey left, CommandReviveButtonModelWithHotKey right)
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
		public virtual bool Equals(CommandReviveButtonModelWithHotKey other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CommandReviveButtonModelWithHotKey([System.Runtime.CompilerServices.Nullable(1)] CommandReviveButtonModelWithHotKey original)
			: base(null, false)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ReviveCommand Command, out InputAction HotKey, out LocalizedString Title, out bool WithCooldown)
		{
			Command = null;
			HotKey = null;
			Title = null;
			WithCooldown = default(bool);
		}
	}
}
