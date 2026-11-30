using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class SliderCoinsInputFieldModel : SliderInputFieldModel, IEquatable<SliderCoinsInputFieldModel>
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public SliderCoinsInputFieldModel(LocalizedString Text, int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply, bool ThousandsSeparator = false)
			: base(null, 0, 0, 0, 0, 0)
		{
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(SliderCoinsInputFieldModel left, SliderCoinsInputFieldModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SliderCoinsInputFieldModel left, SliderCoinsInputFieldModel right)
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
		public sealed override bool Equals(SliderInputFieldModel other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(SliderCoinsInputFieldModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SliderCoinsInputFieldModel(SliderCoinsInputFieldModel original)
			: base(null, 0, 0, 0, 0, 0)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		[CompilerGenerated]
		public new void Deconstruct(out LocalizedString Text, out int MinValue, out int MaxValue, out int CurrentValue, out int MaxCurrentValue, out int Multiply, out bool ThousandsSeparator)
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
