using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog;

public record SliderModel(int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply) : ModalComponentModel(null)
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
	public virtual bool Equals(SliderModel? other)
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
		MinValue = default;
		MaxValue = default;
		CurrentValue = default;
		MaxCurrentValue = default;
		Multiply = default;
	}
}
