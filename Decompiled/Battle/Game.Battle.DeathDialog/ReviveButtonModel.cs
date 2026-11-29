using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog;

public record ReviveButtonModel(LocalizedString Title, bool WithCooldown)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public LocalizedString Title { get; set; }

	public bool WithCooldown { get; set; }

	public bool IsHidden { get; set; }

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

	[CompilerGenerated]
	public virtual bool Equals(ReviveButtonModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ReviveButtonModel(ReviveButtonModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString Title, out bool WithCooldown)
	{
		Title = null;
		WithCooldown = default;
	}
}
