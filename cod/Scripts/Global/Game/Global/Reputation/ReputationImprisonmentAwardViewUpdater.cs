using System.Collections.Generic;
using Content;
using Core;
using Core.Updater;
using Framework.Replication.Enum;
using Game.Common;
using Game.Global.ImprisonmentYears;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.References.Character.Customizer;
using Models.References.GlobalProgression;
using Models.References.Tattoo;
using UnityEngine;

namespace Game.Global.Reputation
{
	public class ReputationImprisonmentAwardViewUpdater : IUpdater
	{
		private readonly ReputationDialogModel _dialogModel;

		private readonly ReputationDialogView _view;

		private readonly ReputationViewModel _reputationViewModel;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly IComponentInstantiateContent<ReputationRewardView> _itemViewTemplate;

		private readonly IComponentInstantiateContent<ReputationRewardView> _finalItemViewTemplate;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears;

		private readonly CustomizerViewDescription _customizerViewDescription;

		private readonly ReadOnlyEnum<ImprisonmentAwardSetDescription> _imprisonmentAwardSetDescriptions;

		private ReputationRewardView _activeRewardView;

		private int _lastIndex;

		private CharacterSexDescription _lastCharacterSex;

		public ReputationImprisonmentAwardViewUpdater(ReputationDialogModel dialogModel, GlobalModel globalModel, ReputationViewModel reputationViewModel, SkinCenterModel skinCenterModel, IImprisonmentYearsReadonlyModel imprisonmentYears, ReputationDialogView view, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<ReputationRewardView> itemViewTemplate, IComponentInstantiateContent<ReputationRewardView> finalItemViewTemplate, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateOwner()
		{
		}

		private void UpdateSelectItem()
		{
		}

		private void UpdateAwardSet()
		{
		}

		private void Initialize(int index, ImprisonmentAwardItemDescription itemDescription)
		{
		}

		private static int CountItemsList(IReadOnlyList<ImprisonmentAwardItemDescription> itemsList, CharacterSexDescription sexDescription)
		{
			return 0;
		}

		private bool TryCreateReputationRewardView(ImprisonmentAwardItemDescription description, Transform container, int sectionsYears, int currentImprisonmentYears, int partIndex, int partAmount, TattooDescription tattooDescription, bool isFirst, bool isFinal)
		{
			return false;
		}

		private static float GetImprisonmentYearsProgress(int currentImprisonmentYears, int characterYears, int sectionsYears, int partIndex, int partAmount)
		{
			return 0f;
		}

		private void Dispose()
		{
		}
	}
}
