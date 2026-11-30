using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog
{
	public class SliderTimeModel : MinMaxSliderModel, IEquatable<SliderTimeModel>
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

		public IText ValueLabel { get; set; }

		public SliderTimeModel(IText ValueLabel, IText MinLabel, IText MaxLabel, int MinValue, int MaxValue, int CurrentValue)
			: base(null, null, 0, 0, 0, 0)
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
		public static bool operator !=(SliderTimeModel left, SliderTimeModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SliderTimeModel left, SliderTimeModel right)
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
		public sealed override bool Equals(MinMaxSliderModel other)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(SliderTimeModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SliderTimeModel([System.Runtime.CompilerServices.Nullable(1)] SliderTimeModel original)
			: base(null, null, 0, 0, 0, 0)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IText ValueLabel, out IText MinLabel, out IText MaxLabel, out int MinValue, out int MaxValue, out int CurrentValue)
		{
			ValueLabel = null;
			MinLabel = null;
			MaxLabel = null;
			MinValue = default(int);
			MaxValue = default(int);
			CurrentValue = default(int);
		}
	}
}
