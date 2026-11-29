using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog;

public record MinMaxSliderModel(IText MinLabel, IText MaxLabel, int MinValue, int MaxValue, int CurrentValue, int Multiply) : SliderModel(0, 0, 0, 0, 0)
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

	public IText MinLabel { get; set; }

	public IText MaxLabel { get; set; }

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
	public virtual bool Equals(MinMaxSliderModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected MinMaxSliderModel(MinMaxSliderModel original)
		: base(0, 0, 0, 0, 0)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IText MinLabel, out IText MaxLabel, out int MinValue, out int MaxValue, out int CurrentValue, out int Multiply)
	{
		MinLabel = null;
		MaxLabel = null;
		MinValue = default;
		MaxValue = default;
		CurrentValue = default;
		Multiply = default;
	}
}
