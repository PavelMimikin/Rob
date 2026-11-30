using Models.References.Collection;

namespace Models.Models.CollectionTableDescriptionModel
{
	public interface ICollectionTableDescriptionModel
	{
		bool IsActive { get; }

		CollectionTableDescription Description { get; }

		void Set(bool isActive, CollectionTableDescription description);
	}
}
