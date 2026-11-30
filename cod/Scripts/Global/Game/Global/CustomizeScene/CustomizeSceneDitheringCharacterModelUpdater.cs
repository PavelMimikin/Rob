using Core.Updater;
using Game.Global.Dithering;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneDitheringCharacterModelUpdater : IUpdater
	{
		private const float _ditheringSpeed = 0.3f;

		private readonly DitheringModel _maleDithering;

		private readonly DitheringModel _femaleDithering;

		public CustomizeSceneDitheringCharacterModelUpdater(DitheringModel maleDithering, DitheringModel femaleDithering)
		{
		}

		public void Update()
		{
		}
	}
}
