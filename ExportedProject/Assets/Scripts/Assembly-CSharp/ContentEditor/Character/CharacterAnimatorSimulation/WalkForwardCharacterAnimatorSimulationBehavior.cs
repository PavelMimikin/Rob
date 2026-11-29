using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ContentEditor.Character.CharacterAnimatorSimulation
{
	public class WalkForwardCharacterAnimatorSimulationBehavior : CharacterAnimatorSimulationBehavior
	{
		[CompilerGenerated]
		private sealed class _003CExecute_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CharacterAnimatorSimulationController controller;

			public WalkForwardCharacterAnimatorSimulationBehavior _003C_003E4__this;

			private Animator _003Canimator_003E5__2;

			private float _003Celapsed_003E5__3;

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
			public _003CExecute_003Ed__11(int _003C_003E1__state)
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

		private static readonly int MoveSpeed;

		private static readonly int VelocityX;

		private static readonly int VelocityY;

		private static readonly int MovementInputActive;

		private static readonly int StartStopMode;

		private static readonly int Grounded;

		[SerializeField]
		private string _behaviorName;

		[SerializeField]
		private float _duration;

		[SerializeField]
		private float _animationSpeed;

		public override string BehaviorName => null;

		[IteratorStateMachine(typeof(_003CExecute_003Ed__11))]
		public override IEnumerator Execute(CharacterAnimatorSimulationController controller)
		{
			return null;
		}
	}
}
