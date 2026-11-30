using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Settings;

namespace Game.Battle
{
	public class BattleTextureQualityUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private TextureQuality _textureQuality;

		private bool _isChangedQualityMax;

		public BattleTextureQualityUpdater(BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private bool IsChangedQualityMax()
		{
			return false;
		}

		private void ApplyChangedQuality()
		{
		}
	}
}
