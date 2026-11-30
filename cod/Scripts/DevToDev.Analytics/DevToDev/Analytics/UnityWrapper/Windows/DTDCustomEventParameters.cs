using System.Collections.Generic;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	internal sealed class DTDCustomEventParameters
	{
		private readonly Dictionary<string, object> parameters;

		public void Add(string key, bool value)
		{
		}

		public void Add(string key, long value)
		{
		}

		public void Add(string key, double value)
		{
		}

		public void Add(string key, string value)
		{
		}

		public IReadOnlyDictionary<string, object> GetAllParameters()
		{
			return null;
		}

		private void SetAfterValidation<T>(string key, T value)
		{
		}

		private bool ValidateKey(string key)
		{
			return false;
		}

		internal DTDCustomEventParameters Clone()
		{
			return null;
		}

		internal IReadOnlyDictionary<string, object> GetParameters()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
