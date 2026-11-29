using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog.DataModels.PlaceholderModels;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog.DataModels;

public record TextModel(LocalizedString LocalizedString, List<IPlaceholderModel> Placeholders = null)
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

	public LocalizedString LocalizedString { get; set; }

	public List<IPlaceholderModel> Placeholders { get; set; }

	public void Apply()
	{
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

	[CompilerGenerated]
	public virtual bool Equals(TextModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected TextModel(TextModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString LocalizedString, out List<IPlaceholderModel> Placeholders)
	{
		LocalizedString = null;
		Placeholders = null;
	}
}
