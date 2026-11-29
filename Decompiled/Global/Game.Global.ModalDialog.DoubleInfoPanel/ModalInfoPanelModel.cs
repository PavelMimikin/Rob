using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog.DoubleInfoPanel;

public record ModalInfoPanelModel(bool IsWarningPanelActive, LocalizedString Header, IText Text)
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

	public bool IsWarningPanelActive { get; set; }

	public LocalizedString Header { get; set; }

	public IText Text { get; set; }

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
	public virtual bool Equals(ModalInfoPanelModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalInfoPanelModel(ModalInfoPanelModel original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out bool IsWarningPanelActive, out LocalizedString Header, out IText Text)
	{
		IsWarningPanelActive = default;
		Header = null;
		Text = null;
	}
}
