using System.Collections;
using System.Collections.Generic;
using Models.Models.TimeEffect;
using Models.References.TimeEffect;

namespace Models.Models.TimeEffectsModel
{
	public interface ITimeEffectsModel : IEnumerable<TimeEffectModel>, IEnumerable
	{
		TimeEffectModel this[TimeEffectTypeDescription description] { get; }

		bool HasActiveEffects { get; }

		bool TryGetNearestActiveEffect(out TimeEffectModel model);

		void Start(TimeEffectDescription effect, long now);

		void Tick(TimeEffectModel model);

		void Stop(TimeEffectModel model);

		void StopAll();
	}
}
