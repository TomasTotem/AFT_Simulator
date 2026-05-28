
using Microsoft.AspNetCore.Mvc;
using SimuladorAFT.Administrators;

namespace SimuladorAFT.Controllers.Authorization
{
    [Route("simulador-banred/")]
    [ApiController]
    public class TestRequestController: ControllerBase
    {
        [HttpPost]
        [Route("client/test_token")]
        public async Task<ActionResult<string>> TestToken()
        {
            HttpClient client = AftSimAdministrator.AftSimAdmin!.AuthService!.Client;
            string url = AftSimAdministrator.AftSimAdmin.aftUrl;
            string token = AftSimAdministrator.AftSimAdmin.AuthService.AccessToken!.access_token;

            try
            {
                client.DefaultRequestHeaders.Remove("Authorization");
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                HttpResponseMessage response = await client.PostAsync($"{url}aft-auth/v1/oauth2/testtoken", null);
                return Ok(response);
            }
            catch (Exception ex) 
            { 
                return BadRequest(ex.Message);
            }
            
        }
    }
}
