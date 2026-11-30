using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class RealStackFrame : IStackFrame
	{
		[Nullable(1)]
		private readonly StackFrame _frame;

		public StackFrame Frame
		{
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public RealStackFrame(StackFrame frame)
		{
		}

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}

		public int GetFileColumnNumber()
		{
			return 0;
		}

		public int GetFileLineNumber()
		{
			return 0;
		}

		public string GetFileName()
		{
			return null;
		}

		public int GetILOffset()
		{
			return 0;
		}

		[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
		public MethodBase GetMethod()
		{
			return null;
		}

		public IntPtr GetNativeImageBase()
		{
			return (IntPtr)0;
		}

		public IntPtr GetNativeIP()
		{
			return (IntPtr)0;
		}

		public bool HasNativeImage()
		{
			return false;
		}
	}
}
