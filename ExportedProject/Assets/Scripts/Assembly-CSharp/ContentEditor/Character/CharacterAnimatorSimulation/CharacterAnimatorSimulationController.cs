using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ContentEditor.Character.CharacterAnimatorSimulation
{
	public class CharacterAnimatorSimulationController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CRunBehaviorRoutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CharacterAnimatorSimulationBehavior behavior;

			public CharacterAnimatorSimulationController _003C_003E4__this;

			object IEnumerator<object>.Current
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
			public _003CRunBehaviorRoutine_003Ed__14(int _003C_003E1__state)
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
		}

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private Transform _characterTransform;

		private CharacterAnimatorSimulationBehavior[] _behaviors;

		private Coroutine _activeSimulation;

		public Animator Animator => null;

		public Transform CharacterTransform => null;

		public CharacterAnimatorSimulationBehavior[] Behaviors => null;

		private void Awake()
		{
		}

		public void CollectBehaviors()
		{
		}

		public void RunBehavior(CharacterAnimatorSimulationBehavior behavior)
		{
		}

		public void StopActiveSimulation()
		{
		}

		[IteratorStateMachine(typeof(_003CRunBehaviorRoutine_003Ed__14))]
		private IEnumerator RunBehaviorRoutine(CharacterAnimatorSimulationBehavior behavior)
		{
			return null;
		}
	}
}
