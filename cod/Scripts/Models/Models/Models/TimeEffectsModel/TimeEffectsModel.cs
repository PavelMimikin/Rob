using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.TimeEffect;
using Models.Models.TimeEffect;
using Models.References.TimeEffect;

namespace Models.Models.TimeEffectsModel
{
	public class TimeEffectsModel : ITimeEffectsModel, IEnumerable<TimeEffectModel>, IEnumerable
	{
		private class TimeEffectComparer : Comparer<TimeEffectModel>
		{
			public override int Compare(TimeEffectModel first, TimeEffectModel second)
			{
				return 0;
			}
		}

		private readonly Dictionary<TimeEffectTypeDescription, TimeEffectModel> _models;

		private readonly SortedSet<TimeEffectModel> _activeEffects;

		public TimeEffectModel this[TimeEffectTypeDescription description]
		{
			get
			{
				return null;
			}
		}

		public bool HasActiveEffects
		{
			get
			{
				return false;
			}
		}

		public TimeEffectsModel(ReferenceMapData<TimeEffectTypeDescription, TimeEffectData> data)
		{
		}

		public bool TryGetNearestActiveEffect(out TimeEffectModel model)
		{
			model = null;
			return false;
		}

		public void Start(TimeEffectDescription effect, long now)
		{
		}

		public void Tick(TimeEffectModel model)
		{
		}

		public void Stop(TimeEffectModel model)
		{
		}

		public void StopAll()
		{
		}

		public IEnumerator<TimeEffectModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
