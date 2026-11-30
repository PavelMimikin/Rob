using System.Collections;
using System.Collections.Generic;
using System.Collections.Generic.Enumerable;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Diagnostics
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class EnhancedStackTrace : StackTrace, IEnumerable<EnhancedStackFrame>, IEnumerable
	{
		[NullableContext(0)]
		internal enum GeneratedNameKind
		{
			None = 0,
			ThisProxyField = 52,
			HoistedLocalField = 53,
			DisplayClassLocalOrField = 56,
			LambdaMethod = 98,
			LambdaDisplayClass = 99,
			StateMachineType = 100,
			LocalFunction = 103,
			AwaiterField = 117,
			HoistedSynthesizedLocalField = 115,
			StateMachineStateField = 49,
			IteratorCurrentBackingField = 50,
			StateMachineParameterProxyField = 51,
			ReusableHoistedLocalField = 55,
			LambdaCacheField = 57,
			FixedBufferField = 101,
			AnonymousType = 102,
			TransparentIdentifier = 104,
			AnonymousTypeField = 105,
			AutoPropertyBackingField = 107,
			IteratorCurrentThreadIdField = 108,
			IteratorFinallyMethod = 109,
			BaseMethodWrapper = 110,
			AsyncBuilderField = 116,
			DynamicCallSiteContainerType = 111,
			DynamicCallSiteField = 112
		}

		private readonly List<EnhancedStackFrame> _frames;

		[Nullable(2)]
		private static readonly Type StackTraceHiddenAttributeType;

		[Nullable(2)]
		private static readonly Type AsyncIteratorStateMachineAttributeType;

		public override int FrameCount
		{
			get
			{
				return 0;
			}
		}

		public static EnhancedStackTrace Current()
		{
			return null;
		}

		public EnhancedStackTrace(Exception e)
		{
		}

		public EnhancedStackTrace(StackTrace stackTrace)
		{
		}

		public override StackFrame GetFrame(int index)
		{
			return null;
		}

		public override StackFrame[] GetFrames()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		internal void Append(StringBuilder sb)
		{
		}

		private EnumerableIList<EnhancedStackFrame> GetEnumerator()
		{
			return default(EnumerableIList<EnhancedStackFrame>);
		}

		IEnumerator<EnhancedStackFrame> IEnumerable<EnhancedStackFrame>.GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public static string TryGetFullPath(string filePath)
		{
			return null;
		}

		static EnhancedStackTrace()
		{
		}

		private static List<EnhancedStackFrame> GetFrames(Exception exception)
		{
			return null;
		}

		public static List<EnhancedStackFrame> GetFrames(StackTrace stackTrace)
		{
			return null;
		}

		public static ResolvedMethod GetMethodDisplayString(MethodBase originMethod)
		{
			return null;
		}

		private static bool IsFSharpAsync(MethodBase method)
		{
			return false;
		}

		private static bool TryResolveGeneratedName(ref MethodBase method, [Nullable(2)] out Type type, out string methodName, [Nullable(2)] out string subMethodName, out GeneratedNameKind kind, out int? ordinal)
		{
			type = null;
			methodName = null;
			subMethodName = null;
			kind = default(GeneratedNameKind);
			ordinal = null;
			return false;
		}

		private static bool TryResolveSourceMethod(IEnumerable<MethodBase> candidateMethods, GeneratedNameKind kind, [Nullable(2)] string matchHint, ref MethodBase method, [Nullable(2)] ref Type type, out int? ordinal)
		{
			ordinal = null;
			return false;
		}

		private static void GetOrdinal(MethodBase method, ref int? ordinal)
		{
		}

		private static string GetMatchHint(GeneratedNameKind kind, MethodBase method)
		{
			return null;
		}

		internal static bool TryParseGeneratedName(string name, out GeneratedNameKind kind, out int openBracketOffset, out int closeBracketOffset)
		{
			kind = default(GeneratedNameKind);
			openBracketOffset = default(int);
			closeBracketOffset = default(int);
			return false;
		}

		private static int IndexOfBalancedParenthesis(string str, int openingOffset, char closing)
		{
			return 0;
		}

		private static string GetPrefix(ParameterInfo parameter)
		{
			return null;
		}

		private static ResolvedParameter GetParameter(ParameterInfo parameter)
		{
			return null;
		}

		private static ResolvedParameter GetValueTupleParameter([Nullable(new byte[] { 1, 2 })] IList<string> tupleNames, string prefix, [Nullable(2)] string name, Type parameterType)
		{
			return null;
		}

		private static string GetValueTupleParameterName(IList<string> tupleNames, Type parameterType)
		{
			return null;
		}

		private static bool ShowInStackTrace(MethodBase method)
		{
			return false;
		}

		private static bool IsStackTraceHidden(MemberInfo memberInfo)
		{
			return false;
		}

		private static bool TryResolveStateMachineMethod(ref MethodBase method, out Type declaringType)
		{
			declaringType = null;
			return false;
		}
	}
}
