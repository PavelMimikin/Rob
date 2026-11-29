using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Shared;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog;

public record CommandReviveButtonModel(ReviveCommand Command, LocalizedString Title, bool WithCooldown) : ReviveButtonModel(null, WithCooldown: false)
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
	public virtual bool Equals(CommandReviveButtonModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CommandReviveButtonModel(CommandReviveButtonModel original)
		: base(null, WithCooldown: false)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out ReviveCommand Command, out LocalizedString Title, out bool WithCooldown)
	{
		Command = null;
		Title = null;
		WithCooldown = default;
	}
}
