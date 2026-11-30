using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Sentry.Protocol;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class DebugStackTrace : SentryStackTrace
	{
		[CompilerGenerated]
		private sealed class _003CCreateFrames_003Ed__15 : IEnumerable<SentryStackFrame>, IEnumerable, IEnumerator<SentryStackFrame>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private SentryStackFrame _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public DebugStackTrace _003C_003E4__this;

			[Nullable(0)]
			private StackTrace stackTrace;

			[Nullable(0)]
			public StackTrace _003C_003E3__stackTrace;

			private bool isCurrentStackTrace;

			public bool _003C_003E3__isCurrentStackTrace;

			[Nullable(new byte[] { 0, 2 })]
			private Func<string, bool> skipFrame;

			[Nullable(new byte[] { 0, 2 })]
			public Func<string, bool> _003C_003E3__skipFrame;

			private bool _003CfirstFrame_003E5__2;

			[Nullable(0)]
			private IEnumerator<RealStackFrame> _003C_003E7__wrap2;

			SentryStackFrame IEnumerator<SentryStackFrame>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CCreateFrames_003Ed__15(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<SentryStackFrame> IEnumerable<SentryStackFrame>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private readonly SentryOptions _options;

		private readonly Dictionary<Guid, int> _debugImageIndexByModule;

		private const int DebugImageMissing = -1;

		private bool _debugImagesMerged;

		private static readonly Regex RegexAsyncFunctionName;

		private static readonly Regex RegexAnonymousFunction;

		private static readonly Regex RegexAsyncReturn;

		private static readonly Regex RegexNativeAOTInfo;

		[CompilerGenerated]
		private readonly List<DebugImage> _003CDebugImages_003Ek__BackingField;

		protected List<DebugImage> DebugImages
		{
			[CompilerGenerated]
			get
			{
				return _003CDebugImages_003Ek__BackingField;
			}
		}

		internal DebugStackTrace(SentryOptions options)
		{
		}

		internal static DebugStackTrace Create(SentryOptions options, StackTrace stackTrace, bool isCurrentStackTrace, int skipFrames = 0)
		{
			return null;
		}

		internal static DebugStackTrace Create(SentryOptions options, StackTrace stackTrace, bool isCurrentStackTrace, [Nullable(new byte[] { 1, 2 })] Func<string, bool> skipFrame)
		{
			return null;
		}

		internal void MergeDebugImagesInto(SentryEvent @event)
		{
		}

		[IteratorStateMachine(typeof(_003CCreateFrames_003Ed__15))]
		[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
		private IEnumerable<SentryStackFrame> CreateFrames(StackTrace stackTrace, bool isCurrentStackTrace, [Nullable(new byte[] { 1, 2 })] Func<string, bool> skipFrame)
		{
			return null;
		}

		[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
		private SentryStackFrame TryCreateManagedFrame(IStackFrame stackFrame)
		{
			return null;
		}

		internal SentryStackFrame CreateFrame(IStackFrame stackFrame)
		{
			return null;
		}

		private static string GetRelativeAddressMode(int moduleIndex)
		{
			return null;
		}

		private static void DemangleAsyncFunctionName(SentryStackFrame frame)
		{
		}

		internal static void DemangleAnonymousFunction(SentryStackFrame frame)
		{
		}

		private static void DemangleLambdaReturnType(SentryStackFrame frame)
		{
		}

		[UnconditionalSuppressMessage("SingleFile", "IL3002: calling members marked with 'RequiresAssemblyFilesAttribute'", Justification = "Non-trimmable code is avoided at runtime")]
		private static System.Reflection.PortableExecutable.PEReader TryReadAssemblyFromDisk(Module module, SentryOptions options, [Nullable(2)] out string assemblyName)
		{
			assemblyName = null;
			return null;
		}

		private int? AddManagedModuleDebugImage(Module module)
		{
			return null;
		}

		internal static DebugImage GetManagedModuleDebugImage(Module module, SentryOptions options)
		{
			return null;
		}
	}
}
