using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog;

public record ActionReviveButtonModel(Action Action, LocalizedString Title, bool WithCooldown) : ReviveButtonModel(null, WithCooldown: false)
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

	public Action Action { get; set; }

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
	public virtual bool Equals(ActionReviveButtonModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ActionReviveButtonModel(ActionReviveButtonModel original)
		: base(null, WithCooldown: false)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out Action Action, out LocalizedString Title, out bool WithCooldown)
	{
		Action = null;
		Title = null;
		WithCooldown = default;
	}
}
