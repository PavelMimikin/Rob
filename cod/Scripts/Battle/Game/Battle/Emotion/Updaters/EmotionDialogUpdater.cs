using Core;
using Core.Updater;
using Game.Battle.Emotion.Models;
using Game.Battle.Emotion.Views;
using Game.Global;
using Game.Global.SkinCenter.ViewDescriptions;
using Inputs;
using Models.Models.CrouchStandUp;
using UnityEngine;

namespace Game.Battle.Emotion.Updaters
{
	public class EmotionDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		private readonly EmotionDialogModel _model;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public EmotionDialogUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, InputActions.BattleActions inputActionsBattle, InputHandlersManager inputHandlersManager, Transform canvasParent, IRegisterDisposable disposable, CrouchStandUpModel crouchStandUpModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private static void Initialize(EmotionDialogView emotionDialogView, EmotionViewDescriptions emotionViewDescriptions, IBattleEntitiesModel battleEntitiesModel)
		{
		}
	}
}
