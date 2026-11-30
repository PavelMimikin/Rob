using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IPeopleService : IReleasable
	{
		bool IsNeedToClear { get; set; }

		event Func<Task> OnUserCardChange;

		event Func<Task> OnClearedCard;

		event Func<Task> OnFilledCustomParams;

		void SendPeopleCard();

		void ClearCustomParams();

		long GetCustomParamsCount();

		string[] GetKeys();

		bool Contains(string key);

		void SetNull(string key);

		void RemoveNulls();

		bool Remove(string key);

		void Clear();

		bool SetValue(string key, bool value);

		bool SetValue(string key, long value);

		bool SetValue(string key, double value);

		bool SetValue(string key, string value);

		bool TryGetBool(string key, out bool result);

		bool TryGetLong(string key, out long result);

		bool TryGetDouble(string key, out double result);

		bool TryGetString(string key, out string result);

		bool TryGetAny(string key, out object result);

		object GetAny(string key);

		bool ContainsUpdates();

		void ReleaseUpdated();

		IReadOnlyDictionary<string, object> GetEntireParameters();

		IReadOnlyDictionary<string, object> GetUpdatedParameters();
	}
}
