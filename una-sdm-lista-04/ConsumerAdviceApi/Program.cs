using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main (string [] args)
    {
        string url = "https://api.adviceslip.com/advice";
        using (HttpClient client = new HttpClient())
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync (url);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                AdviceResponse? adviceResponse = JsonSerializer.Deserialize<AdviceResponse>(json);    
                Console.WriteLine("Conselho de Hoje: ");

                if (adviceResponse != null && adviceResponse.slip != null)
                {
                    Console.WriteLine(adviceResponse.slip.advice);
                }
                else
                {
                    Console.WriteLine("Não foi possível obter o conselho!!");

                }



            }


            catch (Exception ex)
            {
                Console.WriteLine("Erro ao consumir a API: " + ex.Message);
            }

        }



    }
}

public class AdviceResponse
{
    public Slip? slip {get; set;}
}
public class Slip
{
    public string? advice {get; set;}
}