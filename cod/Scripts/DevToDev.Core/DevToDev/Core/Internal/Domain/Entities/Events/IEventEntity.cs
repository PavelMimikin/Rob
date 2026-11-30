using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities.Events
{
	internal interface IEventEntity
	{
		string GetCode();

		JObject GetJson();
	}
}
