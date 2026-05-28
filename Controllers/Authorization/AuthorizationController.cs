using Microsoft.AspNetCore.Mvc;
using SimuladorAFT.Models;
using System.ComponentModel.DataAnnotations;
using SimuladorAFT.Administrators;

namespace SimuladorAFT.Controllers.Authorization
{
    

    [Route("simulador-banred/")]
    [ApiController]
    public class AuthorizationController : ControllerBase
    {
        public static string AFT_URL = "http://172.16.30.42:19001/";

        [HttpPost]
        [Consumes("application/json")]
        [Route("client/get-token")]
        public async Task<ActionResult<string>> GetToken([FromBody] GetTokenRequest getTokenRequest)
        {
            HttpClient client = new HttpClient();
            Console.Write("xd");
            Dictionary<string, string> credentials = new Dictionary<string, string>
            {
                {"client_id", getTokenRequest.client_id},
                {"client_secret", getTokenRequest.client_secret },
                {"scope", getTokenRequest.scope },
                {"grant_type", getTokenRequest.grant_type }
            };
            FormUrlEncodedContent content = new FormUrlEncodedContent(credentials);

            try
            {
                HttpResponseMessage response = await client.PostAsync($"{AFT_URL}aft-auth/v1/oauth2/token", content);
                var result = await response.Content.ReadFromJsonAsync<TokenFromAFT>();
                Console.Write($"{result.access_token}");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
