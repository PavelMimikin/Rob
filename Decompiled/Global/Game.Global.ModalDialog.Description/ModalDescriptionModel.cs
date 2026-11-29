using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog.Views;
using UI;

namespace Game.Global.ModalDialog.Description;

public record ModalDescriptionModel(IText Text, ModalAlignment ModalAlignment) : ModalComponentModel(null)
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

	public IText Text { get; set; }

	public ModalAlignment ModalAlignment { get; set; }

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
	public virtual bool Equals(ModalDescriptionModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalDescriptionModel(ModalDescriptionModel original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IText Text, out ModalAlignment ModalAlignment)
	{
		Text = null;
		ModalAlignment = default;
	}
}
