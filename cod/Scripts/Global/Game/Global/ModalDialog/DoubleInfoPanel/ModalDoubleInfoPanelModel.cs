using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.DoubleInfoPanel
{
	public class ModalDoubleInfoPanelModel : ModalComponentModel, IEquatable<ModalDoubleInfoPanelModel>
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

		public ModalInfoPanelModel LeftInfoIconPanel { get; set; }

		public ModalInfoPanelModel RightInfoIconPanel { get; set; }

		public ModalDoubleInfoPanelModel(ModalInfoPanelModel LeftInfoIconPanel, ModalInfoPanelModel RightInfoIconPanel)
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
		public static bool operator !=(ModalDoubleInfoPanelModel left, ModalDoubleInfoPanelModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalDoubleInfoPanelModel left, ModalDoubleInfoPanelModel right)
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
		public virtual bool Equals(ModalDoubleInfoPanelModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalDoubleInfoPanelModel([System.Runtime.CompilerServices.Nullable(1)] ModalDoubleInfoPanelModel original)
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
}
