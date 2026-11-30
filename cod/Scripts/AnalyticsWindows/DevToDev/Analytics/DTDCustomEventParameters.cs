using System.Collections.Generic;

namespace DevToDev.Analytics
{
	public sealed class DTDCustomEventParameters
	{
		private readonly Dictionary<string, object> parameters;

		public IReadOnlyDictionary<string, object> GetAllParameters()
		{
			return null;
		}

		private bool KeyIsValid(string key)
		{
			return false;
		}

		public void Add(string key, bool value)
		{
		}

		public void Add(string key, long value)
		{
		}

		public void Add(string key, string value)
		{
		}

		public void Add(string key, double value)
		{
		}

		private void AddParameter(string key, object value)
		{
		}

		internal DTDCustomEventParameters Clone()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
