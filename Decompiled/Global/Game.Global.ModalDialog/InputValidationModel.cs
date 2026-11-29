using System;
using System.Runtime.CompilerServices;
using System.Text;
using UI.InputValidators;

namespace Game.Global.ModalDialog;

public record InputValidationModel
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public int CharactersLimit { get; set; }

	public TextValidator Validator { get; set; }

	public NotificationValidationModel Advice { get; set; }

	public NotificationValidationModel Final { get; set; }

	public static InputValidationModel Empty { get; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(InputValidationModel? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected InputValidationModel(InputValidationModel original)
	{
	}
}
