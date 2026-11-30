using System.Text;
using Core;
using Core.Updater;
using Models.Models.InteractRaycast;

namespace Game.Battle.Target.Debug
{
	public class TargetSystemDebugRendererUpdater : IUpdater
	{
		private const float InteractAreaGameLabelDistance = 1.5f;

		private readonly BattleScreenView _battleScreenView;

		private readonly TargetSubsystemsResultModel _resultModel;

		private readonly PreferredTargetModel _preferredTargetModel;

		private readonly StringBuilder _stringBuilder;

		private readonly TargetSystemDebugRendererLabelDrawer _labelDrawer;

		private readonly TargetSystemDebugRendererGizmosDrawer _gizmosDrawer;

		public TargetSystemDebugRendererUpdater(BattleModel battleModel, BattleScreenView battleScreenView, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
