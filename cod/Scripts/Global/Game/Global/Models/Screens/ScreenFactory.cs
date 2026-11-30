using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Shared.Models.Screens;

namespace Game.Global.Models.Screens
{
	public class ScreenFactory : IScreenFactory
	{
		protected readonly Dictionary<IScreenModel, Func<ValueTuple<IUpdater, IRegisterDisposable>>> _dialogFactory;

		Dictionary<IScreenModel, Func<ValueTuple<IUpdater, IRegisterDisposable>>>.KeyCollection IScreenFactory.Models
		{
			get
			{
				return null;
			}
		}

		protected void Add(IScreenModel model, Func<ValueTuple<IUpdater, IRegisterDisposable>> action)
		{
		}

		ValueTuple<IUpdater, IRegisterDisposable> IScreenFactory.Generate(IScreenModel model)
		{
			return default(ValueTuple<IUpdater, IRegisterDisposable>);
		}

		public bool Contains(IScreenModel key)
		{
			return false;
		}
	}
}
