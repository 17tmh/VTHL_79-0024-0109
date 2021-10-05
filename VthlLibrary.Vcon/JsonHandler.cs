using Json.Schema;
using Json.Schema.Generation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon
{
    public enum ParsingResult
    {
        ValidVconMessage,
        JsonSyntaxError,
        VconMessageSyntaxError,
    }

    public class JsonHandler : IJsonHandler
    {
        List<Type> _vconMessageTypesList = new List<Type>();
        Dictionary<Type, JsonSchema> _vconMessageSchemas = new Dictionary<Type, JsonSchema>();

        MethodInfo _deserialize;

        public JsonHandler()
        {
            // Fill the list with types
            _vconMessageTypesList.Add(typeof(VconControl));
            _vconMessageTypesList.Add(typeof(VconStatus));
            _vconMessageTypesList.Add(typeof(VconDirectRequest));
            _vconMessageTypesList.Add(typeof(VconDirectResponse));
            _vconMessageTypesList.Add(typeof(VconSubscribeRequest));
            _vconMessageTypesList.Add(typeof(VconSubscribeResponse));
            _vconMessageTypesList.Add(typeof(VconPeriodicData));
            _vconMessageTypesList.Add(typeof(VconUnsubscribeRequest));
            _vconMessageTypesList.Add(typeof(VconUnsubscribeResponse));

            // Fill the dictionary using the types
            foreach (var type in _vconMessageTypesList)
            {
                // Add AdditionalProperties = false !!!
                JsonSchema schema = new JsonSchemaBuilder().FromType(type).AdditionalProperties(false);
                _vconMessageSchemas.Add(type, schema);
            }

            _deserialize = typeof(JsonSerializer).GetMethod("Deserialize", 1, new Type[] { typeof(string), typeof(JsonSerializerOptions) });
        }

        public ParsingResult TryParseJson<T>(string json, out T output)
        {
            ParsingResult result = ParsingResult.VconMessageSyntaxError;
            output = default;

            try
            {
                using(JsonDocument jsonDocument = JsonDocument.Parse(json))
                {
                    if (_vconMessageSchemas[typeof(T)].Validate(jsonDocument.RootElement).IsValid)
                    {
                        // Validation okay, so deserialization should work.
                        output = JsonSerializer.Deserialize<T>(json);
                        result = ParsingResult.ValidVconMessage;
                    }
                    else
                    {
                        result = ParsingResult.VconMessageSyntaxError;
                    }
                }
            }
            catch (JsonException)
            {
                result = ParsingResult.JsonSyntaxError;
            }

            return result;
        }

        public ParsingResult TryParseJson(string json, out IVconMessage output)
        {
            ParsingResult result = ParsingResult.VconMessageSyntaxError;
            output = default;
            string typeAsString;
            Type typeAsType;

            try
            {
                using (JsonDocument jsonDocument = JsonDocument.Parse(json))
                {
                    if (jsonDocument.RootElement.TryGetProperty("Header", out JsonElement header))
                    {
                        if (header.TryGetProperty("Type", out JsonElement type))
                        {
                            typeAsString = $"{ typeof(VconControl).Namespace}.Vcon{ type.GetString()}";
                            typeAsType = typeof(VconControl).Assembly.GetType(typeAsString);

                            if (_vconMessageSchemas[typeAsType].Validate(jsonDocument.RootElement).IsValid)
                            {
                                // Validation okay, so deserialization should work.
                                output = (IVconMessage)_deserialize.MakeGenericMethod(new[] { typeAsType }).Invoke(null, new[] { json, null });
                                result = ParsingResult.ValidVconMessage;
                            }

                        }
                    }
                }
            }
            catch (InvalidOperationException)
            {
                result = ParsingResult.VconMessageSyntaxError;
            }
            catch (JsonException)
            {
                result = ParsingResult.JsonSyntaxError;
            }

            return result;
        }




public Type[] GetTypesArray()
        {
            return _vconMessageTypesList.ToArray();
        }

        public string GetJsonSchema(Type type)
        {
            if (_vconMessageSchemas.ContainsKey(type))
            {
                return _vconMessageSchemas[type].SerializeToJson(true);
            }
            else
            {
                return null;
            }
        }
    }
}
