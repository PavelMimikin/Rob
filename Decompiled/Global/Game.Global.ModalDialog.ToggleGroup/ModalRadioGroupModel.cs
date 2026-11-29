using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog.ToggleGroup;

public record ModalRadioGroupModel(LocalizedString[] Labels, ModalRadioGroupSelectionModel Model) : ModalComponentModel(null)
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

	public LocalizedString[] Labels { get; set; }

	public ModalRadioGroupSelectionModel Model { get; set; }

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
	public virtual bool Equals(ModalRadioGroupModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalRadioGroupModel(ModalRadioGroupModel original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString[] Labels, out ModalRadioGroupSelectionModel Model)
	{
		Labels = null;
		Model = null;
	}
}
