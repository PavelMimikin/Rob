using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.DoubleInfoPanel;

public record ModalDoubleInfoPanelModel(ModalInfoPanelModel LeftInfoIconPanel, ModalInfoPanelModel RightInfoIconPanel) : ModalComponentModel(null)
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

	public ModalInfoPanelModel LeftInfoIconPanel { get; set; }

	public ModalInfoPanelModel RightInfoIconPanel { get; set; }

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
	public virtual bool Equals(ModalDoubleInfoPanelModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalDoubleInfoPanelModel(ModalDoubleInfoPanelModel original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out ModalInfoPanelModel LeftInfoIconPanel, out ModalInfoPanelModel RightInfoIconPanel)
	{
		LeftInfoIconPanel = null;
		RightInfoIconPanel = null;
	}
}
