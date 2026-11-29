using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.DataModels.PlaceholderModels;

public record IntPlaceholderModel(string Key, int Value) : IPlaceholderModel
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

	public int Value { get; set; }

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
	public virtual bool Equals(IntPlaceholderModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected IntPlaceholderModel(IntPlaceholderModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Key, out int Value)
	{
		Key = null;
		Value = default;
	}
}
