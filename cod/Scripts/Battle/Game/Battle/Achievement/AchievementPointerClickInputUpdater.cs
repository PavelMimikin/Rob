using System;
using Core.Updater;
using UI;

namespace Game.Battle.Achievement
{
	public class AchievementPointerClickInputUpdater : IUpdater
	{
		private readonly PointerButtonView _button;

		private readonly Action<PointerButtonView> _onClick;

		public AchievementPointerClickInputUpdater(PointerButtonView button, Action<PointerButtonView> onClick)
		{
		}

		public void Update()
		{
		}
	}
}
