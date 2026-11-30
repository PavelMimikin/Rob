using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References;

namespace Models.Data
{
	public class TutorialStepData : ReferenceData<TutorialStepDescription>
	{
		public TutorialStepData()
			: base((IEnum<TutorialStepDescription>)null)
		{
		}
	}
}
