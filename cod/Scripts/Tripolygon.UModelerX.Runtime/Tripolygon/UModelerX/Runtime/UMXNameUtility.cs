using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXNameUtility
	{
		[CompilerGenerated]
		private sealed class _003CGetChildren_003Ed__5 : IEnumerable<Transform>, IEnumerable, IEnumerator<Transform>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private Transform _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Transform transform;

			public Transform _003C_003E3__transform;

			private GameObject[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			Transform IEnumerator<Transform>.Current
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
			public _003CGetChildren_003Ed__5(int _003C_003E1__state)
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

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<Transform> IEnumerable<Transform>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		public const string DefaultName = "UModelerX Object";

		public static string GenerateNewName<T>(IEnumerable<T> items, Func<T, string> selector, string defaultName)
		{
			return null;
		}

		public static bool IsAlreadyNamedObject(string name, string newName = "UModelerX Object")
		{
			return false;
		}

		public static string GenerateNewName(IEnumerable<string> names, string defaultName)
		{
			return null;
		}

		public static string GenerateNewName(Transform parentTransform = null, string name = "UModelerX Object")
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetChildren_003Ed__5))]
		private static IEnumerable<Transform> GetChildren(Transform transform)
		{
			return null;
		}
	}
}
