using Json.Schema;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace VthlLibrary.Vcon
{
    public static class VconHelper
    { 
        public static string SerializeToJson(this IVconMessage obj, bool indented = false)
        {
            return JsonSerializer.Serialize(obj, obj.GetType(), new JsonSerializerOptions() { WriteIndented = indented });
        }

        public static string SerializeToJson(this JsonSchema obj, bool indented = false)
        {
            return JsonSerializer.Serialize(obj, obj.GetType(), new JsonSerializerOptions() { WriteIndented = indented });
        }

        public static string GetAllNestedMessages(this ValidationResults result)
        {
            StringBuilder sb = new StringBuilder();

            foreach (var item in result.GetAllNestedResults())
            {
                if (item.Message is not null)
                {
                    sb.AppendLine($"{item.SchemaLocation.Source} : {item.Message}");
                }
            }

            return sb.ToString();
        }

        private static List<ValidationResults> GetAllNestedResults(this ValidationResults result)
        {
            List<ValidationResults> list = new List<ValidationResults>();
            int counter = 0;

            result.AddToList(list, ref counter);

            return list;
        }

        private static void AddToList(this ValidationResults result, List<ValidationResults> list, ref int counter)
        {
            list.Add(result);
            counter++;

            foreach (var item in result.NestedResults)
            {
                item.AddToList(list, ref counter);
            }
        }

        public static double GetUs(this Stopwatch s)
        {
            return (double)s.ElapsedTicks / (double)Stopwatch.Frequency * (double)1000000;
        }

    }
}
