using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.References.Emotion;

namespace Models.Data;

public class EmotionsData : CompositeData
{
	public ReferenceMapData<EmotionSlotDescription, IPrimitiveData<EmotionDescription>> EmotionSlots { get; }

	public SetData<EmotionDescription> OwnedEmotions { get; }
}
