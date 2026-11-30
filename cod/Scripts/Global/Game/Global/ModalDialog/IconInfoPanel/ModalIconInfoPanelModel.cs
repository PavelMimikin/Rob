using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;
using UnityEngine;

namespace Game.Global.ModalDialog.IconInfoPanel
{
	public class ModalIconInfoPanelModel : ModalComponentModel, IEquatable<ModalIconInfoPanelModel>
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

		public IText NameLabel { get; private set; }

		public IText ValueLabel { get; private set; }

		public Sprite Icon { get; private set; }

		public ModalIconInfoPanelModel(IText nameLabel, IText valueLabel, Sprite icon)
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
		public static bool operator !=(ModalIconInfoPanelModel left, ModalIconInfoPanelModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalIconInfoPanelModel left, ModalIconInfoPanelModel right)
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
		public virtual bool Equals(ModalIconInfoPanelModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalIconInfoPanelModel([System.Runtime.CompilerServices.Nullable(1)] ModalIconInfoPanelModel original)
			: base(null)
		{
		}
	}
}
