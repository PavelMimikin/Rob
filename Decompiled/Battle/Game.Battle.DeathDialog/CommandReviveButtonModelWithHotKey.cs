using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Shared;
using UnityEngine.InputSystem;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog;

public record CommandReviveButtonModelWithHotKey(ReviveCommand Command, InputAction HotKey, LocalizedString Title, bool WithCooldown) : ReviveButtonModel(null, WithCooldown: false)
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

	public ReviveCommand Command { get; set; }

	public InputAction HotKey { get; set; }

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

	[CompilerGenerated]
	public virtual bool Equals(CommandReviveButtonModelWithHotKey? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CommandReviveButtonModelWithHotKey(CommandReviveButtonModelWithHotKey original)
		: base(null, WithCooldown: false)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out ReviveCommand Command, out InputAction HotKey, out LocalizedString Title, out bool WithCooldown)
	{
		Command = null;
		HotKey = null;
		Title = null;
		WithCooldown = default;
	}
}
