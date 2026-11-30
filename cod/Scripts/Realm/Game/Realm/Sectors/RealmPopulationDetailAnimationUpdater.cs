using Core.Updater;
using Game.Realm.Detail;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmPopulationDetailAnimationUpdater : IUpdater
	{
		private static int _BaseColor;

		private readonly RealmDetailModel _detailModel;

		private readonly Material _defaultPopulationMaterial;

		private readonly Material _selfPopulationMaterial;

		private readonly AnimationCurve _detailAlphaAnimation;

		private readonly RealmGridView _realmSectorsView;

		private readonly float _maxProgress;

		private float _progress;

		private Color _selfPopulationColor;

		private Color _defaultPopulationColor;

		public RealmPopulationDetailAnimationUpdater(RealmDetailModel detailModel, Material defaultPopulationMaterial, Material selfPopulationMaterial, AnimationCurve detailAlphaAnimation, RealmGridView realmSectorsView)
		{
		}

		public void Update()
		{
		}

		private void SetByProgress(float progress)
		{
		}
	}
}
