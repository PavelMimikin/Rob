using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI;

namespace Game.Global.ModalDialog;

public record ModalInputFieldModel(InputValidationModel Validation, ValueModel Value, IText Placeholder) : ModalComponentModel(null)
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

	public InputValidationModel Validation { get; set; }

	public ValueModel Value { get; set; }

	public IText Placeholder { get; set; }

	public Action WrapSubmitWithFinalValidation(Action submitInput)
	{
		return null;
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

	[CompilerGenerated]
	public virtual bool Equals(ModalInputFieldModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ModalInputFieldModel(ModalInputFieldModel original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out InputValidationModel Validation, out ValueModel Value, out IText Placeholder)
	{
		Validation = null;
		Value = null;
		Placeholder = null;
	}
}
