using Framework.Replication.Data.Primitive;
using Models.References.Emotion;

namespace Models.Models.Emotion
{
	public class EmotionModel
	{
		private readonly IPrimitiveData<EmotionDescription> _emotion;

		private readonly IPrimitiveData<long> _endTs;

		public EmotionDescription Description
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public long PreCastDuration { get; set; }

		public long CastDuration { get; set; }

		public EmotionModel(IPrimitiveData<EmotionDescription> emotion, IPrimitiveData<long> endTs)
		{
		}
	}
}
