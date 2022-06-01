using Json.Schema;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Request;
using VthlLibrary.Vcon.Messages.Response;

namespace VthlLibrary.Vcon
{
    public enum ParsingResult
    {
        ValidVconMessage,
        JsonSyntaxError,
        VconMessageSyntaxError,
    }

    public class JsonToObjectConverter : IJsonToObjectConverter
    {
        List<Type> _vconMessageTypesList = new List<Type>();
        Dictionary<Type, JsonSchema> _vconMessageSchemas = new Dictionary<Type, JsonSchema>();

        MethodInfo _deserialize;

        const string _requestPattern = @"\w*Request";
        const string _responsePattern = @"\w*Response";
        const string _asyncPattern = @"\w*Async";

        public JsonToObjectConverter()
        {
            // Fill the list with types
            _vconMessageTypesList.Add(typeof(ControlAndStatusRequest));
            _vconMessageTypesList.Add(typeof(ControlAndStatusResponse));
            _vconMessageTypesList.Add(typeof(ObjectRequest));
            _vconMessageTypesList.Add(typeof(ObjectResponse));
            _vconMessageTypesList.Add(typeof(BitRequest));
            _vconMessageTypesList.Add(typeof(BitResponse));
            _vconMessageTypesList.Add(typeof(ObjectSubscribeRequest));
            _vconMessageTypesList.Add(typeof(BitSubscribeRequest));
            _vconMessageTypesList.Add(typeof(SubscribeResponse));
            _vconMessageTypesList.Add(typeof(MeasurementRequest));
            _vconMessageTypesList.Add(typeof(MeasurementResponse));
            _vconMessageTypesList.Add(typeof(MeasurementDataAsync));
            _vconMessageTypesList.Add(typeof(SubscriptionDataAsync));
            _vconMessageTypesList.Add(typeof(UnsubscribeRequest));
            _vconMessageTypesList.Add(typeof(UnsubscribeResponse));

            // Fill the dictionary using the types and refelection
            foreach (var type in _vconMessageTypesList)
            {
                JsonSchema schema = (JsonSchema)type.GetField("MessageSchema").GetValue(null);
                _vconMessageSchemas.Add(type, schema);
            }

            _deserialize = typeof(JsonSerializer).GetMethod("Deserialize", 1, new Type[] { typeof(string), typeof(JsonSerializerOptions) });
        }

        // TODO: Use the C# dynamic keyword (in combination with exception handling) to streamline the use of refelction here!

        public ParsingResult TryParseJson<T>(string json, out T output) where T : IVconMessage
        {
            ParsingResult result = ParsingResult.VconMessageSyntaxError;
            output = default;

            try
            {
                using (JsonDocument jsonDocument = JsonDocument.Parse(json))
                {
                    if (_vconMessageSchemas[typeof(T)].Validate(jsonDocument.RootElement).IsValid)
                    {
                        output = JsonSerializer.Deserialize<T>(json);
                        result = ParsingResult.ValidVconMessage;
                    }
                }
            }
            catch (JsonException)
            {
                result = ParsingResult.JsonSyntaxError;
            }
            catch (Exception)
            {
                result = ParsingResult.VconMessageSyntaxError;
            }

            return result;
        }

        public ParsingResult TryParseJson(string json, out IVconMessage output)
        {
            ParsingResult result = ParsingResult.VconMessageSyntaxError;
            output = null;

            try
            {
                using (JsonDocument jsonDocument = JsonDocument.Parse(json))
                {
                    if (jsonDocument.RootElement.TryGetProperty("Header", out JsonElement headerProperty))
                    {
                        if (headerProperty.TryGetProperty("Type", out JsonElement typeProperty))
                        {
                            string typeAsString = typeProperty.GetString();
                            if (Regex.IsMatch(typeAsString, _requestPattern))
                            {
                                typeAsString = $"{typeof(ControlAndStatusRequest).Namespace}.{typeAsString}";
                            }
                            else if (Regex.IsMatch(typeAsString, _responsePattern))
                            {
                                typeAsString = $"{typeof(ControlAndStatusResponse).Namespace}.{typeAsString}";
                            }
                            else if (Regex.IsMatch(typeAsString, _asyncPattern))
                            {
                                typeAsString = $"{typeof(SubscriptionDataAsync).Namespace}.{typeAsString}";
                            }

                            Type typeAsType = typeof(ControlAndStatusRequest).Assembly.GetType(typeAsString, true);

                            if (_vconMessageSchemas[typeAsType].Validate(jsonDocument.RootElement).IsValid)
                            {
                                output = (IVconMessage)_deserialize.MakeGenericMethod(new[] { typeAsType }).Invoke(null, new[] { json, null });
                                result = ParsingResult.ValidVconMessage;
                            }
                        }
                    }
                }
            }
            catch (JsonException)
            {
                result = ParsingResult.JsonSyntaxError;
            }
            catch (Exception)
            {
                result = ParsingResult.VconMessageSyntaxError;
            }

            return result;
        }


        public Type[] GetTypesArray()
        {
            return _vconMessageTypesList.ToArray();
        }

        public string GetJsonSchemaByType(Type type)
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
