using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog
{
	public class SliderInputFieldModel : SliderModel, IEquatable<SliderInputFieldModel>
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

		public LocalizedString Text { get; set; }

		public bool ThousandsSeparator { get; set; }

		public bool InputFieldChanged { get; set; }

		public bool IsFocused { get; set; }

		public SliderInputFieldModel(LocalizedString Text, int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply, bool ThousandsSeparator = false)
			: base(0, 0, 0, 0, 0)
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
		public static bool operator !=(SliderInputFieldModel left, SliderInputFieldModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SliderInputFieldModel left, SliderInputFieldModel right)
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
		public sealed override bool Equals(SliderModel other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(SliderInputFieldModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SliderInputFieldModel([System.Runtime.CompilerServices.Nullable(1)] SliderInputFieldModel original)
			: base(0, 0, 0, 0, 0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LocalizedString Text, out int MinValue, out int MaxValue, out int CurrentValue, out int MaxCurrentValue, out int Multiply, out bool ThousandsSeparator)
		{
			Text = null;
			MinValue = default(int);
			MaxValue = default(int);
			CurrentValue = default(int);
			MaxCurrentValue = default(int);
			Multiply = default(int);
			ThousandsSeparator = default(bool);
		}
	}
}
