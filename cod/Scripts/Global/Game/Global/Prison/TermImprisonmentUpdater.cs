using System;
using Core.Updater;

namespace Game.Global.Prison
{
	public class TermImprisonmentUpdater : IUpdater
	{
		private readonly TermImprisonmentView _termImprisonmentView;

		private readonly Func<int> _sourceImprisonmentYears;

		private int _lastTerm;

		public TermImprisonmentUpdater(TermImprisonmentView termImprisonmentView, Func<int> sourceImprisonmentYears)
		{
		}

		public void Update()
		{
		}
	}
}
