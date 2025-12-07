using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace SequorFrontend
{
    internal class Requests
    {
        private readonly HttpClient _httpClient;
        public Requests(string url)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(url)
            };
        }

        public async Task<List<DTOs.ProductionDto>> GetProductionAsync(string email)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<DTOs.ProductionsResponseDto>($"/api/orders/GetProduction?email={email}");
                    
                if (response == null)
                {
                    return [];
                }

                return response?.Productions ?? new List<DTOs.ProductionDto>(); ;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                throw new Exception($"Erro ao consultar ordens de prodcução! Erro: {ex.Message}");
            }
        }

        public async Task<List<DTOs.OrderResponseDto>> GetOrdersAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<DTOs.GetOrdersResponse>($"/api/orders/GetOrders");

                if (response == null)
                {
                    return [];
                }

                return response?.Orders ?? [];
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                throw new Exception($"Erro ao consultar ordens de prodcução! Erro: {ex.Message}");
            }
        }

        public async Task<DTOs.SetProductionReturnDto> SendProductionAsync(string email, DTOs.OrderResponseDto currentOrder, int quantity, string materialCode, double cycleTime)
        {
            try
            {
                string date = DateTime.Today.ToString("yyyy-MM-dd"); ;
                string time = DateTime.Now.ToString("HH:mm:ss");

                DTOs.SetProductionDto dto = new()
                {
                    Email = email,
                    Order = currentOrder.Order,
                    Quantity = quantity,
                    ProductionDate = date,
                    ProductionTime = time,
                    MaterialCode = materialCode,
                    CycleTime = cycleTime
                };

                var response = await _httpClient.PostAsJsonAsync("/api/orders/SetProduction", dto);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<DTOs.SetProductionReturnDto>();
                return result?.Type == "E" ? throw new Exception(result.Description) : result ?? throw new Exception("Erro inesperado. Contacte o time de suporte.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                throw new Exception($"Erro ao consultar ordens de prodcução! Erro: {ex.Message}");
            }
        }

    }
}
