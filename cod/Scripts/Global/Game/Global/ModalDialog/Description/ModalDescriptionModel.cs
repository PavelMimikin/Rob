using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog.Views;
using UI;

namespace Game.Global.ModalDialog.Description
{
	public class ModalDescriptionModel : ModalComponentModel, IEquatable<ModalDescriptionModel>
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

		public IText Text { get; set; }

		public ModalAlignment ModalAlignment { get; set; }

		public ModalDescriptionModel(IText Text, ModalAlignment ModalAlignment)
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
		public static bool operator !=(ModalDescriptionModel left, ModalDescriptionModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalDescriptionModel left, ModalDescriptionModel right)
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
		public virtual bool Equals(ModalDescriptionModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalDescriptionModel([System.Runtime.CompilerServices.Nullable(1)] ModalDescriptionModel original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IText Text, out ModalAlignment ModalAlignment)
		{
			Text = null;
			ModalAlignment = default(ModalAlignment);
		}
	}
}
