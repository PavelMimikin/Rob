using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog.ToggleGroup
{
	public class ModalRadioGroupModel : ModalComponentModel, IEquatable<ModalRadioGroupModel>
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

		public LocalizedString[] Labels { get; set; }

		public ModalRadioGroupSelectionModel Model { get; set; }

		public ModalRadioGroupModel(LocalizedString[] Labels, ModalRadioGroupSelectionModel Model)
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
		public static bool operator !=(ModalRadioGroupModel left, ModalRadioGroupModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalRadioGroupModel left, ModalRadioGroupModel right)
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
		public virtual bool Equals(ModalRadioGroupModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalRadioGroupModel([System.Runtime.CompilerServices.Nullable(1)] ModalRadioGroupModel original)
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
}
