using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;
using UnityEngine;

namespace Game.Global.ModalDialog.IconInfoPanel;

public record ModalIconInfoPanelModel : ModalComponentModel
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

	public IText NameLabel { get; private set; }

	public IText ValueLabel { get; private set; }

	public Sprite Icon { get; private set; }

	public ModalIconInfoPanelModel(IText nameLabel, IText valueLabel, Sprite icon)
		: base(null)
	{
	}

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
	public virtual bool Equals(ModalIconInfoPanelModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalIconInfoPanelModel(ModalIconInfoPanelModel original)
		: base(null)
	{
	}
}
