using System.Collections.Generic;
using System.Diagnostics;
using Core;
using Core.Updater;

namespace Game.Global.GlobalDebug
{
	public class GlobalDebugUpdater
	{
		private static GlobalDebugUpdater _instance;

		private readonly List<IUpdater> _mainUpdaters;

		public static GlobalDebugUpdater Instance
		{
			get
			{
				return null;
			}
		}

		private GlobalDebugUpdater()
		{
		}

		[Conditional("DEVELOP")]
		public void AddMainUpdater(IUpdater updater, IRegisterDisposable registerDisposable = null)
		{
		}

		[Conditional("DEVELOP")]
		public void MainUpdate()
		{
		}

		[Conditional("DEVELOP")]
		public void Clear()
		{
		}
	}
}
