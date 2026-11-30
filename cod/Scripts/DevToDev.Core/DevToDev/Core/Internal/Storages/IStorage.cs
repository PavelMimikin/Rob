using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Storages
{
	internal interface IStorage : IReleasable
	{
		bool IsInitialized { get; }

		string GetSdkFolderPath();

		Task Initialize(string appKey);

		IRepository<TModel> CreateRepository<TModel>(string tableName) where TModel : DbModel, new();
	}
}
