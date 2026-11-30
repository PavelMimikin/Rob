namespace DevToDev.Core.Internal.Storages
{
	internal interface IRepository<TModel> where TModel : DbModel, new()
	{
		TModel[] GetAll();

		TModel Get(long id);

		bool Contains(TModel entry);

		void Add(TModel entry);

		void Update(TModel entry);

		bool Remove(TModel entry);

		void Clear();
	}
}
