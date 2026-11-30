using System.Collections.Generic;
using DevToDev.Core.External.Dependencies.Database;

namespace DevToDev.Core.Internal.Storages
{
	internal class DbRepository<TModel> : IRepository<TModel> where TModel : DbModel, new()
	{
		private readonly IDatabase database;

		private readonly string tableName;

		private readonly List<TModel> cache;

		private bool loaded;

		internal DbRepository(IDatabase database, string tableName)
		{
		}

		public TModel[] GetAll()
		{
			return null;
		}

		public TModel Get(long id)
		{
			return null;
		}

		public bool Contains(TModel entry)
		{
			return false;
		}

		public void Add(TModel entry)
		{
		}

		public void Update(TModel entry)
		{
		}

		public bool Remove(TModel entry)
		{
			return false;
		}

		public void Clear()
		{
		}

		public void UpdateDirty()
		{
		}

		private void EnsureLoaded()
		{
		}
	}
}
