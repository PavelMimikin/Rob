using System.Diagnostics;

namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal readonly struct SequencePoint : IEquatable<SequencePoint>
{
	public const int HiddenLine = 16707566;

	public DocumentHandle Document { get; } = default;

	public int Offset { get; } = 0;

	public int StartLine { get; } = 0;

	public int EndLine { get; } = 0;

	public int StartColumn { get; } = 0;

	public int EndColumn { get; } = 0;

	public bool IsHidden => false;

	internal SequencePoint(DocumentHandle document, int offset)
	{
	}

	internal SequencePoint(DocumentHandle document, int offset, int startLine, ushort startColumn, int endLine, ushort endColumn)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(SequencePoint other)
	{
		return false;
	}

	private string GetDebuggerDisplay()
	{
		return null;
	}
}
