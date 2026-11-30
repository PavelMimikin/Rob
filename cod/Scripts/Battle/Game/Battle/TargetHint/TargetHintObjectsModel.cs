using System.Collections.Generic;
using Game.Battle.UiUpdater;
using Game.Targets;
using Models.References.Location;
using Models.RegularGrid;
using UnityEngine;

namespace Game.Battle.TargetHint
{
	public class TargetHintObjectsModel
	{
		private const int _colliders3DGridCellSize = 30;

		public readonly List<ITargetObject> HintsAdded;

		public readonly List<ITargetObject> HintsRemoved;

		public readonly Dictionary<ITargetObject, HintParamsModel> HintParameters;

		public readonly HashSet<Collider> TargetHintBlockingGlasses;

		private readonly Models.RegularGrid.RegularGrid _regularGrid;

		private readonly Dictionary<ITargetObject, int> _dynamicObjects;

		private readonly Dictionary<int, ITargetObject> _targetHintIndexes;

		private readonly List<int> _activeIndexes;

		private readonly Dictionary<ITargetObject, int> _targetObjectToIndex;

		private int _indexCounter;

		public TargetHintObjectsModel(LocationSpatialDescription spatialProperties)
		{
		}

		public void AddHint(ITargetObject targetObject, HintParamsModel hintParamsModel)
		{
		}

		public void RemoveHint(ITargetObject targetObject)
		{
		}

		public void Add(ITargetObject targetObject)
		{
		}

		public void AddWithDynamicRegularGridPosition(ITargetObject targetObject)
		{
		}

		private int GetOrCreateTargetObjectIndex(ITargetObject targetObject)
		{
			return 0;
		}

		private void AddTargetObject(ITargetObject targetObject, bool isDynamic)
		{
		}

		public void GetClosestTargetHints(Vector3 position, List<ITargetObject> results)
		{
		}

		public bool ContainsTargetObject(ITargetObject targetObject)
		{
			return false;
		}

		public void Remove(ITargetObject targetObject)
		{
		}

		public void Clear()
		{
		}
	}
}
