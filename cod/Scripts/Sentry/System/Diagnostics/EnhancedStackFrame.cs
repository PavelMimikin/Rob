using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Diagnostics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class EnhancedStackFrame : StackFrame
	{
		[Nullable(2)]
		private readonly string _fileName;

		private readonly int _lineNumber;

		private readonly int _colNumber;

		[CompilerGenerated]
		private readonly StackFrame _003CStackFrame_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ResolvedMethod _003CMethodInfo_003Ek__BackingField;

		public StackFrame StackFrame
		{
			[CompilerGenerated]
			get
			{
				return _003CStackFrame_003Ek__BackingField;
			}
		}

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

		public ResolvedMethod MethodInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CMethodInfo_003Ek__BackingField;
			}
		}

		internal EnhancedStackFrame(StackFrame stackFrame, ResolvedMethod methodInfo, [Nullable(2)] string fileName, int lineNumber, int colNumber)
		{
		}

		internal bool IsEquivalent(ResolvedMethod methodInfo, [Nullable(2)] string fileName, int lineNumber, int colNumber)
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

		[NullableContext(2)]
		public override string GetFileName()
		{
			return null;
		}

		public override int GetILOffset()
		{
			return 0;
		}

		[NullableContext(2)]
		public override MethodBase GetMethod()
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
}
