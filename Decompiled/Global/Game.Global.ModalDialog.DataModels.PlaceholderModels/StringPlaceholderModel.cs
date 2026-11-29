using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.DataModels.PlaceholderModels;

public record StringPlaceholderModel(string Key, string Value) : IPlaceholderModel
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

	public string Key { get; set; }

	public string Value { get; set; }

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
	public virtual bool Equals(StringPlaceholderModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected StringPlaceholderModel(StringPlaceholderModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Key, out string Value)
	{
		Key = null;
		Value = null;
	}
}
