using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog.Hints;

public record ModalCatchyHintModel() : ModalComponentModel(null)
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

	public IText Hint;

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
	public virtual bool Equals(ModalCatchyHintModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalCatchyHintModel(ModalCatchyHintModel original)
		: base(null)
	{
	}
}
