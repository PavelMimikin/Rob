using System;
using System.Collections.Generic;
using Framework.Async.Awaiter;
using Framework.Core.Unit;

namespace Models.Models.InitSteps
{
	public class InitStepsModel
	{
		private readonly Queue<InitStep> _steps;

		public void AddStep(int score, Action action)
		{
		}

		public IAwaiter<Unit> AddStepAndWait(int score, Action action)
		{
			return null;
		}

		public IAwaiter<T> AddStepAndWait<T>(int score, Func<T> action)
		{
			return null;
		}

		private void Do(Action action, IDeferred<Unit> deferred)
		{
		}

		private void AsyncDo<T>(Func<T> action, IDeferred<T> deferred)
		{
		}

		public bool TryDequeueStep(out InitStep step)
		{
			step = null;
			return false;
		}
	}
}
