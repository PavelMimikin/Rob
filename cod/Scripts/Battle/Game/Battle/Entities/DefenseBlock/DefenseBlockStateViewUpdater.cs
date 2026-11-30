using Core.Updater;
using Framework.Core.Now;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.DefenseBlock
{
	public class DefenseBlockStateViewUpdater : IUpdater
	{
		private readonly IDefenseBlockView _view;

		private readonly DefenseBlockPublicModel _defenseBlock;

		private readonly INow _now;

		public DefenseBlockStateViewUpdater(IDefenseBlockView view, DefenseBlockPublicModel defenseBlock, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
