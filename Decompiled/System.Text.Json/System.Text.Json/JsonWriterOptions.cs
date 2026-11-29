using System.Text.Encodings.Web;

namespace System.Text.Json;

public struct JsonWriterOptions
{
	private static readonly string s_alternateNewLine;

	private int _maxDepth;

	private int _optionsMask;

	public JavaScriptEncoder? Encoder { get; set; }

	public bool Indented
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public char IndentCharacter
	{
		readonly get
		{
			return '\0';
		}
		set
		{
		}
	}

	public int IndentSize
	{
		readonly get
		{
			return 0;
		}
		set
		{
		}
	}

	public int MaxDepth
	{
		readonly get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool SkipValidation
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string NewLine
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal bool IndentedOrNotSkipValidation => false;

	private static int EncodeIndentSize(int value)
	{
		return 0;
	}
}
