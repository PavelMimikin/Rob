using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Content.Disposable;
using KdTree;
using UnityEngine;

namespace Game.Battle.ParticleUtility
{
	public class ParticleSpawner : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInterruptAsync_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ParticleSpawner _003C_003E4__this;

			public IDisposable disposable;

			public ParticleSystem particleSystem;

			public ParticleSystemStopBehavior stopBehavior;

			public CancellationTokenSource cancellationToken;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly PriorityQueue<ValueTuple<IDisposable, ParticleSystem>, float> _playingParticles;

		private readonly List<ValueTuple<IDisposable, ParticleSystem>> _detachedParticles;

		private readonly List<CancellationTokenSource> _interruptCancellationTokenSources;

		private readonly HashSet<IDisposable> _currentParticles;

		public void Play(IDisposableContent<ParticleSystem> content)
		{
		}

		public void Play(IDisposable disposable, ParticleSystem particleSystem)
		{
		}

		public bool IsPlaying(IDisposable particleSystem)
		{
			return false;
		}

		public void DetachAndDisposeWhenDead(IDisposableContent<ParticleSystem> content, Transform parent)
		{
		}

		public void DetachAndDisposeWhenDead(IDisposable disposable, ParticleSystem particleSystem, Transform parent)
		{
		}

		private void Update()
		{
		}

		public void Interrupt(IDisposable disposable, ParticleSystem particleSystem, ParticleSystemStopBehavior stopBehavior = (ParticleSystemStopBehavior)0)
		{
		}

		[AsyncStateMachine(typeof(_003CInterruptAsync_003Ed__11))]
		private void InterruptAsync(IDisposable disposable, ParticleSystem particleSystem, ParticleSystemStopBehavior stopBehavior, CancellationTokenSource cancellationToken)
		{
		}

		public void Clear()
		{
		}
	}
}
