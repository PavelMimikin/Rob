using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Storages
{
	internal abstract class DbModel
	{
		internal const string ID_KEY = "id";

		private readonly Dictionary<string, object> data;

		private readonly Dictionary<string, object> serializableDataCache;

		private readonly Dictionary<string, JObject> jsonDataCache;

		public bool IsStored
		{
			get
			{
				return false;
			}
		}

		public long Id
		{
			get
			{
				return 0L;
			}
			internal set
			{
			}
		}

		public bool IsDirty { get; internal set; }

		internal IReadOnlyDictionary<string, object> GetData()
		{
			return null;
		}

		internal void SetData(IReadOnlyDictionary<string, object> loadData)
		{
		}

		internal void ClearData()
		{
		}

		internal bool HasValue(string columnName)
		{
			return false;
		}

		protected bool IsNull(string columnName)
		{
			return false;
		}

		protected bool GetBool(string columnName, bool defaultValue = false)
		{
			return false;
		}

		protected long GetLong(string columnName, long defaultValue = 0L)
		{
			return 0L;
		}

		protected double GetDouble(string columnName, double defaultValue = 0.0)
		{
			return 0.0;
		}

		protected string GetString(string columnName, string defaultValue = null)
		{
			return null;
		}

		protected T GetSerializable<T>(string columnName, T defaultValue = default(T))
		{
			return default(T);
		}

		protected JObject GetJson(string columnName, JObject defaultValue = null)
		{
			return null;
		}

		protected void SetNull(string columnName)
		{
		}

		protected void SetBool(string columnName, bool value)
		{
		}

		protected void SetLong(string columnName, long value)
		{
		}

		protected void SetDouble(string columnName, double value)
		{
		}

		protected void SetString(string columnName, string value)
		{
		}

		protected void SetSerializable<T>(string columnName, T value)
		{
		}

		protected void SetJson(string columnName, JObject json)
		{
		}

		private void SetValue(string columnName, object value)
		{
		}

		public void Update()
		{
		}
	}
}
