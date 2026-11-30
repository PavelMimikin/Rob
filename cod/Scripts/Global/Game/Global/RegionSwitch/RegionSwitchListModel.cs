using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog;
using UI.Ping;

namespace Game.Global.RegionSwitch
{
	public class RegionSwitchListModel : ModalComponentModel, IEquatable<RegionSwitchListModel>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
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

		public RegionSwitchListModel(RegionsInfoModel Regions, RegionNamesViewDescription NamesViewDescription, PingViewDescriptions PingViewDescriptions, RegionSwitchStateModel State)
			: base(null)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(RegionSwitchListModel left, RegionSwitchListModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(RegionSwitchListModel left, RegionSwitchListModel right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public sealed override bool Equals(ModalComponentModel other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(RegionSwitchListModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RegionSwitchListModel([System.Runtime.CompilerServices.Nullable(1)] RegionSwitchListModel original)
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
}
