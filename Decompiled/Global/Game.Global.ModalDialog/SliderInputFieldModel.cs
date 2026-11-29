using System;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Localization;

namespace Game.Global.ModalDialog;

public record SliderInputFieldModel(LocalizedString Text, int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply, bool ThousandsSeparator = false) : SliderModel(0, 0, 0, 0, 0)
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

	public LocalizedString Text { get; set; }

	public bool ThousandsSeparator { get; set; }

	public bool InputFieldChanged { get; set; }

	public bool IsFocused { get; set; }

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
	public virtual bool Equals(SliderInputFieldModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SliderInputFieldModel(SliderInputFieldModel original)
		: base(0, 0, 0, 0, 0)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString Text, out int MinValue, out int MaxValue, out int CurrentValue, out int MaxCurrentValue, out int Multiply, out bool ThousandsSeparator)
	{
		Text = null;
		MinValue = default;
		MaxValue = default;
		CurrentValue = default;
		MaxCurrentValue = default;
		Multiply = default;
		ThousandsSeparator = default;
	}
}
