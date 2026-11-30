using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI.InputValidators;

namespace Game.Global.ModalDialog
{
	public class InputValidationModel : IEquatable<InputValidationModel>
	{
		[CompilerGenerated]
		private static readonly InputValidationModel _003CEmpty_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int CharactersLimit { get; set; }

		public TextValidator Validator { get; set; }

		public NotificationValidationModel Advice { get; set; }

		public NotificationValidationModel Final { get; set; }

		public static InputValidationModel Empty
		{
			[CompilerGenerated]
			get
			{
				return _003CEmpty_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(InputValidationModel left, InputValidationModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(InputValidationModel left, InputValidationModel right)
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
		public virtual bool Equals(InputValidationModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected InputValidationModel([System.Runtime.CompilerServices.Nullable(1)] InputValidationModel original)
		{
		}

		public InputValidationModel()
		{
		}
	}
}
