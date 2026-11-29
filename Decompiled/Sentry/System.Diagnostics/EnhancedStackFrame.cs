using System.Reflection;

namespace System.Diagnostics;

internal class EnhancedStackFrame : StackFrame
{
	private readonly string? _fileName;

	private readonly int _lineNumber;

	private readonly int _colNumber;

	public StackFrame StackFrame { get; }

	public bool IsRecursive
	{
		get
		{
			return false;
		}
		internal set
		{
		}
	}

	public ResolvedMethod MethodInfo { get; }

	internal EnhancedStackFrame(StackFrame stackFrame, ResolvedMethod methodInfo, string? fileName, int lineNumber, int colNumber)
	{
	}

	internal bool IsEquivalent(ResolvedMethod methodInfo, string? fileName, int lineNumber, int colNumber)
	{
		return false;
	}

	public override int GetFileColumnNumber()
	{
		return 0;
	}

	public override int GetFileLineNumber()
	{
		return 0;
	}

	public override string? GetFileName()
	{
		return null;
	}

	public override int GetILOffset()
	{
		return 0;
	}

	public override MethodBase? GetMethod()
	{
		return null;
	}

	public override int GetNativeOffset()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
