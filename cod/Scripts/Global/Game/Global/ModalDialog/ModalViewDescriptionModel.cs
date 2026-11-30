using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.Identified;

namespace Game.Global.ModalDialog
{
	public class ModalViewDescriptionModel<T> : ModalComponentModel, IEquatable<ModalViewDescriptionModel<T>> where T : IIdentified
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

		public T Description { get; set; }

		public ModalViewDescriptionModel(T Description)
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

		[CompilerGenerated]
		public static bool operator !=([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ModalViewDescriptionModel<T> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ModalViewDescriptionModel<T> right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ModalViewDescriptionModel<T> left, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ModalViewDescriptionModel<T> right)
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

		[CompilerGenerated]
		public virtual bool Equals([System.Runtime.CompilerServices.Nullable(new byte[] { 2, 0 })] ModalViewDescriptionModel<T> other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalViewDescriptionModel([System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0 })] ModalViewDescriptionModel<T> original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out T Description)
		{
			Description = default(T);
		}
	}
}
