using System.Diagnostics;
using Game.Shared;

namespace Game.Global.Analytics
{
	public class PerformanceMonitoringSceneInfo
	{
		public ILoadScreen Screen { get; set; }

		public string SceneId { get; set; }

		public Stopwatch LoadingTime { get; set; }

		public bool IsLoaded { get; set; }

		public bool IsInBattle
		{
			get
			{
				return false;
			}
		}
	}
}
