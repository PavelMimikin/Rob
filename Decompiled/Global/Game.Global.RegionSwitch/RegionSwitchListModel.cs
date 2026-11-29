using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog;
using UI.Ping;

namespace Game.Global.RegionSwitch;

public record RegionSwitchListModel(RegionsInfoModel Regions, RegionNamesViewDescription NamesViewDescription, PingViewDescriptions PingViewDescriptions, RegionSwitchStateModel State) : ModalComponentModel(null)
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

	public RegionsInfoModel Regions { get; set; }

	public RegionNamesViewDescription NamesViewDescription { get; set; }

	public PingViewDescriptions PingViewDescriptions { get; set; }

	public RegionSwitchStateModel State { get; set; }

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
	public virtual bool Equals(RegionSwitchListModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RegionSwitchListModel(RegionSwitchListModel original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out RegionsInfoModel Regions, out RegionNamesViewDescription NamesViewDescription, out PingViewDescriptions PingViewDescriptions, out RegionSwitchStateModel State)
	{
		Regions = null;
		NamesViewDescription = null;
		PingViewDescriptions = null;
		State = null;
	}
}
