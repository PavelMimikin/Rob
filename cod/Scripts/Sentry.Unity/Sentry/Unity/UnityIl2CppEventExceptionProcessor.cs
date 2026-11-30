using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using Sentry.Protocol;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class UnityIl2CppEventExceptionProcessor : ISentryEventExceptionProcessor
	{
		[Nullable(0)]
		private class DebugImageInfo
		{
			public readonly DebugImage Image;

			public readonly long? StartAddress;

			public readonly long? EndAddress;

			public DebugImageInfo(DebugImage image)
			{
			}

			public bool ContainsAddress(long address)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CEnumerateChainedExceptions_003Ed__9 : IEnumerable<Exception>, IEnumerable, IEnumerator<Exception>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private Exception _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			private Exception exception;

			[Nullable(0)]
			public Exception _003C_003E3__exception;

			[Nullable(0)]
			public UnityIl2CppEventExceptionProcessor _003C_003E4__this;

			[Nullable(0)]
			private IEnumerator<Exception> _003C_003E7__wrap1;

			Exception IEnumerator<Exception>.Current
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
			public _003CEnumerateChainedExceptions_003Ed__9(int _003C_003E1__state)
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

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<Exception> IEnumerable<Exception>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private static SentryUnityOptions Options;

		private static ISentryUnityInfo UnityInfo;

		private readonly Il2CppMethods _il2CppMethods;

		private static readonly Lazy<List<DebugImageInfo>> DebugImagesSorted;

		public UnityIl2CppEventExceptionProcessor(SentryUnityOptions options)
		{
		}

		public void Process(Exception incomingException, SentryEvent sentryEvent)
		{
		}

		[NullableContext(2)]
		internal static string NormalizeUuid(string value)
		{
			return null;
		}

		[NullableContext(2)]
		private static DebugImage FindDebugImageContainingAddress(long instructionAddress)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CEnumerateChainedExceptions_003Ed__9))]
		private IEnumerable<Exception> EnumerateChainedExceptions(Exception exception)
		{
			return null;
		}

		private NativeStackTrace GetNativeStackTrace(Exception e)
		{
			return null;
		}

		private static bool IsPlatformSupportedBySentryNative(RuntimePlatform? platform = null)
		{
			return false;
		}

		private string GetPlatformDebugImageType(RuntimePlatform? platform = null)
		{
			return null;
		}
	}
}
