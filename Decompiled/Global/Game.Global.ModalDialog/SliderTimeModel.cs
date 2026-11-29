using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog;

public record SliderTimeModel(IText ValueLabel, IText MinLabel, IText MaxLabel, int MinValue, int MaxValue, int CurrentValue) : MinMaxSliderModel(null, null, 0, 0, 0, 0)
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

	public IText ValueLabel { get; set; }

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

	[CompilerGenerated]
	public virtual bool Equals(SliderTimeModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SliderTimeModel(SliderTimeModel original)
		: base(null, null, 0, 0, 0, 0)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IText ValueLabel, out IText MinLabel, out IText MaxLabel, out int MinValue, out int MaxValue, out int CurrentValue)
	{
		ValueLabel = null;
		MinLabel = null;
		MaxLabel = null;
		MinValue = default;
		MaxValue = default;
		CurrentValue = default;
	}
}
