using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.PrimitiveModel;
using Models.References.Emotion;

namespace Models.Models.EmotionSlots
{
	public class EmotionSlotsModel
	{
		private readonly Dictionary<EmotionSlotDescription, IPrimitiveModel<EmotionDescription>> _models;

		public IPrimitiveModel<EmotionDescription> this[EmotionSlotDescription slot]
		{
			get
			{
				return null;
			}
		}

		public EmotionSlotsModel(ReferenceMapData<EmotionSlotDescription, IPrimitiveData<EmotionDescription>> data)
		{
		}

		public void Clear()
		{
		}
	}
}
