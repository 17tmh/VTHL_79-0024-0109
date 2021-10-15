namespace VthlLibrary.Vcon
{
    public interface IJsonToObjectConverter
    {
        // Use if MessageType of Json is unknown (because of user input)
        ParsingResult TryParseJson(string json, out IVconMessage output);
        // Use if MessageType of Json is know in principle (because of Filtering by RabbitMQ)
        ParsingResult TryParseJson<T>(string json, out T output) where T : IVconMessage;
    }
}