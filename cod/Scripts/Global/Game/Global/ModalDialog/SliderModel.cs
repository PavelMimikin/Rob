using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class SliderModel : ModalComponentModel, IEquatable<SliderModel>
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

		public int Multiply { get; set; }

		public int MinValue { get; set; }

		public int MaxValue { get; set; }

		public int CurrentValue { get; set; }

		public int MaxCurrentValue { get; set; }

		public SliderModel(int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply)
			: base(null)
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
		public static bool operator !=(SliderModel left, SliderModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SliderModel left, SliderModel right)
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
		public virtual bool Equals(SliderModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SliderModel(SliderModel original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int MinValue, out int MaxValue, out int CurrentValue, out int MaxCurrentValue, out int Multiply)
		{
			MinValue = default(int);
			MaxValue = default(int);
			CurrentValue = default(int);
			MaxCurrentValue = default(int);
			Multiply = default(int);
		}
	}
}
