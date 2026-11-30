using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog
{
	public class ModalInputFieldModel : ModalComponentModel, IEquatable<ModalInputFieldModel>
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

		public InputValidationModel Validation { get; set; }

		public ValueModel Value { get; set; }

		public IText Placeholder { get; set; }

		public ModalInputFieldModel(InputValidationModel Validation, ValueModel Value, IText Placeholder)
			: base(null)
		{
		}

		public Action WrapSubmitWithFinalValidation(Action submitInput)
		{
			return null;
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
		public static bool operator !=(ModalInputFieldModel left, ModalInputFieldModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ModalInputFieldModel left, ModalInputFieldModel right)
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
		public virtual bool Equals(ModalInputFieldModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ModalInputFieldModel([System.Runtime.CompilerServices.Nullable(1)] ModalInputFieldModel original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out InputValidationModel Validation, out ValueModel Value, out IText Placeholder)
		{
			Validation = null;
			Value = null;
			Placeholder = null;
		}
	}
}
