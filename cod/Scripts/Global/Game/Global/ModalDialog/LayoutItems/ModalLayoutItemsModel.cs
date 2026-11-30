using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.LayoutItems
{
	public class ModalLayoutItemsModel : ModalComponentModel, IEquatable<ModalLayoutItemsModel>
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

		public IReadOnlyList<ModalLayoutItemModel> Items { get; set; }

		public ModalLayoutItemsModel(IReadOnlyList<ModalLayoutItemModel> Items)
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
		public static bool operator !=(ModalLayoutItemsModel left, ModalLayoutItemsModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalLayoutItemsModel left, ModalLayoutItemsModel right)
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
		public virtual bool Equals(ModalLayoutItemsModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalLayoutItemsModel([System.Runtime.CompilerServices.Nullable(1)] ModalLayoutItemsModel original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyList<ModalLayoutItemModel> Items)
		{
			Items = null;
		}
	}
}
