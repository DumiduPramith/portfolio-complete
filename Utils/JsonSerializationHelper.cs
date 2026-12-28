using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace porfolio_mongo_db.Utils
{
    public class JsonSerializationHelper
    {
        private static readonly JsonSerializerSettings _jsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new CustomContractResolver(),
            NullValueHandling = NullValueHandling.Ignore
        };

        public static string SerializeWithoutIsActive(object obj)
        {
            return JsonConvert.SerializeObject(obj, Formatting.Indented, _jsonSettings);
        }
    }

    // Custom Contract Resolver to Exclude 'IsActive'
    public class CustomContractResolver : CamelCasePropertyNamesContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            var properties = base.CreateProperties(type, memberSerialization);

            // Exclude the 'IsActive' property dynamically
            return properties.Where(p => p.PropertyName != "isActive").ToList();
        }
    }
}
