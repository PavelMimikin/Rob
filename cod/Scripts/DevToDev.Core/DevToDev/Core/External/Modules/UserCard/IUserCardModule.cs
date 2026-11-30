using System.Threading.Tasks;

namespace DevToDev.Core.External.Modules.UserCard
{
	internal interface IUserCardModule
	{
		Task<object> Get(string key);

		Task Set(string key, bool value);

		Task Set(string key, long value);

		Task Set(string key, double value);

		Task Set(string key, string value);

		Task Unset(params string[] keys);

		Task Increment(string key, long value);

		Task Increment(string key, double value);

		Task ClearUser();
	}
}
