using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.Identified;

namespace Game.Global.ModalDialog;

public record ModalViewDescriptionModel<T>(T Description) : ModalComponentModel(null) where T : IIdentified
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

	public T Description { get; set; }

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
	public virtual bool Equals(ModalViewDescriptionModel<T>? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalViewDescriptionModel(ModalViewDescriptionModel<T> original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out T Description)
	{
		Description = default;
	}
}
