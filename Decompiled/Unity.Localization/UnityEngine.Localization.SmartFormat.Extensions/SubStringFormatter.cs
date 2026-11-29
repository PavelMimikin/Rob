using System;
using UnityEngine.Localization.SmartFormat.Core.Extensions;

namespace UnityEngine.Localization.SmartFormat.Extensions;

[Serializable]
public class SubStringFormatter : FormatterBase
{
	public enum SubStringOutOfRangeBehavior
	{
		ReturnEmptyString,
		ReturnStartIndexToEndOfString,
		ThrowException
	}

	[SerializeField]
	private char m_ParameterDelimiter;

	[SerializeField]
	private string m_NullDisplayString;

	[SerializeField]
	private SubStringOutOfRangeBehavior m_OutOfRangeBehavior;

	public SubStringOutOfRangeBehavior OutOfRangeBehavior
	{
		get
		{
			return SubStringOutOfRangeBehavior.ReturnEmptyString;
		}
		set
		{
		}
	}

	public override string[] DefaultNames => null;

	public char ParameterDelimiter
	{
		get
		{
			return '\0';
		}
		set
		{
		}
	}

	public string NullDisplayString
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool TryEvaluateFormat(IFormattingInfo formattingInfo)
	{
		return false;
	}
}
