using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.References.Emotion;

namespace Models.Data
{
	public class EmotionsData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<EmotionSlotDescription, IPrimitiveData<EmotionDescription>> _003CEmotionSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<EmotionDescription> _003COwnedEmotions_003Ek__BackingField;

		public ReferenceMapData<EmotionSlotDescription, IPrimitiveData<EmotionDescription>> EmotionSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionSlots_003Ek__BackingField;
			}
		}

		public SetData<EmotionDescription> OwnedEmotions
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedEmotions_003Ek__BackingField;
			}
		}
	}
}
