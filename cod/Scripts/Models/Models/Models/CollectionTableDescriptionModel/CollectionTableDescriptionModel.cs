using Models.References.Collection;

namespace Models.Models.CollectionTableDescriptionModel
{
	public class CollectionTableDescriptionModel : ICollectionTableDescriptionModel
	{
		public bool IsActive { get; private set; }

		public CollectionTableDescription Description { get; private set; }

		public void Set(bool isActive, CollectionTableDescription description)
		{
		}
	}
}
