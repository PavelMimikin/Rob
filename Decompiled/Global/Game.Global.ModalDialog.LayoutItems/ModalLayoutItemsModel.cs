using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.LayoutItems;

public record ModalLayoutItemsModel(IReadOnlyList<ModalLayoutItemModel> Items) : ModalComponentModel(null)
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

	public IReadOnlyList<ModalLayoutItemModel> Items { get; set; }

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
	public virtual bool Equals(ModalLayoutItemsModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalLayoutItemsModel(ModalLayoutItemsModel original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<ModalLayoutItemModel> Items)
	{
		Items = null;
	}
}
