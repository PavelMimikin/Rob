using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Backends.Json.ABTests
{
	internal class ExpirationDateConverter : JsonConverter<ABTestsExperimentConditionJson[]>
	{
		public override ABTestsExperimentConditionJson[] ReadJson(JsonReader reader, Type objectType, ABTestsExperimentConditionJson[] existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return null;
		}

		public override void WriteJson(JsonWriter writer, ABTestsExperimentConditionJson[] value, JsonSerializer serializer)
		{
		}

		private ABTestsExperimentConditionJson[] GetConditions(string eventCode, JObject conditionJObject, string parentKey)
		{
			return null;
		}

		private ABTestsExperimentConditionJson CreateCondition(string eventCode, string key, object value)
		{
			return null;
		}
	}
}
