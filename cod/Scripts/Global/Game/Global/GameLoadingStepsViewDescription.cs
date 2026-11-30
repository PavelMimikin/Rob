using System.Collections.Generic;
using Analytics.GameStart;
using Game.Shared.Models;
using UnityEngine;

namespace Game.Global
{
	public class GameLoadingStepsViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<StartLoadingStepViewDescription> _startLoadingSteps;

		[SerializeField]
		private List<LoadingStepViewDescription> _loadingSteps;

		private readonly Dictionary<GameStartStep, StartLoadingStepViewDescription> _startLoadingStepsByStep;

		private readonly Dictionary<LoadingState, LoadingStepViewDescription> _loadingStepsByState;

		[field: SerializeField]
		[field: Range(0f, 100f)]
		public int StartLoadingShare { get; private set; }

		public IReadOnlyDictionary<GameStartStep, StartLoadingStepViewDescription> StartLoadingSteps
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<LoadingState, LoadingStepViewDescription> LoadingSteps
		{
			get
			{
				return null;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
