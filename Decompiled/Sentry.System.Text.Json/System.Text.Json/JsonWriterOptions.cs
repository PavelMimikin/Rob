using System.Text.Encodings.Web;

namespace System.Text.Json;

internal struct JsonWriterOptions
{
	internal const int DefaultMaxDepth = 1000;

	private int _maxDepth;

	private int _optionsMask;

	private const int IndentBit = 1;

	private const int SkipValidationBit = 2;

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

	internal bool IndentedOrNotSkipValidation => false;
}
