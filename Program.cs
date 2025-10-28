using System.Text.Json;

Console.WriteLine("Podaj kwotę w złotówkach: ");
decimal pln = Convert.ToDecimal(Console.ReadLine());
using (var client = new HttpClient())
{
    string api = "https://api.nbp.pl/api/exchangerates/rates/c/usd?format=json";
    string json = client.GetStringAsync(api).Result;
    using (JsonDocument doc = JsonDocument.Parse(json))
    {
        decimal kurs = doc.RootElement
            .GetProperty("rates")[0]
            .GetProperty("ask")
            .GetDecimal();
        decimal usd = Math.Round(pln / kurs, 3);
        Console.WriteLine(pln + " pln po kursie na dolary = " + usd);
        Console.ReadKey();
    }
}