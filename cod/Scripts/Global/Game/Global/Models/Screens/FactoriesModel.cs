using System.Collections.Generic;

namespace Game.Global.Models.Screens
{
	public class FactoriesModel
	{
		private readonly HashSet<IScreenFactory> _factories;

		public IScreenFactory NeedUnregister { get; set; }

		public HashSet<IScreenFactory> Factories
		{
			get
			{
				return null;
			}
		}

		public void Register(IScreenFactory factory)
		{
		}

		private void LogModelsIntersection(IScreenFactory factory)
		{
		}

		public void Unregister()
		{
		}
	}
}
