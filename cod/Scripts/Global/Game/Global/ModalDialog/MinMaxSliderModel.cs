using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog
{
	public class MinMaxSliderModel : SliderModel, IEquatable<MinMaxSliderModel>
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

		public IText MinLabel { get; set; }

		public IText MaxLabel { get; set; }

		public MinMaxSliderModel(IText MinLabel, IText MaxLabel, int MinValue, int MaxValue, int CurrentValue, int Multiply)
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
		public static bool operator !=(MinMaxSliderModel left, MinMaxSliderModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(MinMaxSliderModel left, MinMaxSliderModel right)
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
		public virtual bool Equals(MinMaxSliderModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MinMaxSliderModel([System.Runtime.CompilerServices.Nullable(1)] MinMaxSliderModel original)
			: base(0, 0, 0, 0, 0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IText MinLabel, out IText MaxLabel, out int MinValue, out int MaxValue, out int CurrentValue, out int Multiply)
		{
			MinLabel = null;
			MaxLabel = null;
			MinValue = default(int);
			MaxValue = default(int);
			CurrentValue = default(int);
			Multiply = default(int);
		}
	}
}
