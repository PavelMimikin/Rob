using System.Diagnostics;

namespace TMPro;

[DebuggerDisplay("{DebuggerDisplay()}")]
internal struct TextProcessingElement
{
	private TextProcessingElementType m_ElementType = TextProcessingElementType.Undefined;

	private int m_StartIndex = 0;

	private int m_Length = 0;

	private CharacterElement m_CharacterElement = default;

	private MarkupElement m_MarkupElement = default;

	public TextProcessingElementType ElementType
	{
		get
		{
			return TextProcessingElementType.Undefined;
		}
		set
		{
		}
	}

	public int StartIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Length
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public CharacterElement CharacterElement => default;

	public MarkupElement MarkupElement
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public static TextProcessingElement Undefined => default;

	public TextProcessingElement(TextProcessingElementType elementType, int startIndex, int length)
	{
	}

	public TextProcessingElement(TMP_TextElement textElement, int startIndex, int length)
	{
	}

	public TextProcessingElement(CharacterElement characterElement, int startIndex, int length)
	{
	}

	public TextProcessingElement(MarkupElement markupElement)
	{
	}

	private string DebuggerDisplay()
	{
		return null;
	}
}
