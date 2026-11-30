using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Schema
{
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	internal class JsonSchemaNode
	{
		[CompilerGenerated]
		private readonly string _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyCollection<JsonSchema> _003CSchemas_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<string, JsonSchemaNode> _003CProperties_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<string, JsonSchemaNode> _003CPatternProperties_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<JsonSchemaNode> _003CItems_003Ek__BackingField;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public ReadOnlyCollection<JsonSchema> Schemas
		{
			[CompilerGenerated]
			get
			{
				return _003CSchemas_003Ek__BackingField;
			}
		}

		public Dictionary<string, JsonSchemaNode> Properties
		{
			[CompilerGenerated]
			get
			{
				return _003CProperties_003Ek__BackingField;
			}
		}

		public Dictionary<string, JsonSchemaNode> PatternProperties
		{
			[CompilerGenerated]
			get
			{
				return _003CPatternProperties_003Ek__BackingField;
			}
		}

		public List<JsonSchemaNode> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public JsonSchemaNode AdditionalProperties { get; set; }

		public JsonSchemaNode AdditionalItems { get; set; }

		public JsonSchemaNode(JsonSchema schema)
		{
		}

		private JsonSchemaNode(JsonSchemaNode source, JsonSchema schema)
		{
		}

		public JsonSchemaNode Combine(JsonSchema schema)
		{
			return null;
		}

		public static string GetId(IEnumerable<JsonSchema> schemata)
		{
			return null;
		}
	}
}
