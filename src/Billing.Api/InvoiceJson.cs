using Newtonsoft.Json;

namespace Billing.Api;

public static class InvoiceJson
{
    public static string Write(object invoice) => JsonConvert.SerializeObject(invoice);

    public static T? Read<T>(string json) => JsonConvert.DeserializeObject<T>(json);
}
