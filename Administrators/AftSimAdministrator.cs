using SimuladorAFT.Services;

namespace SimuladorAFT.Administrators
{
    public class AftSimAdministrator
    {
        public static string client_id = "1234";
        public static string client_secret = "4321";
        public static string scope = "read write trust";
        public static string grant_type = "client_credentials";

        public static AftSimAdministrator? AftSimAdmin;

        public AuthorizationService? AuthService;
        public string aftUrl = "http://172.16.30.42:19001/";

        public async static void init()
        {
            AftSimAdmin = new AftSimAdministrator
            {
                AuthService = new AuthorizationService(scope, client_id, client_secret, grant_type)
            };
            await AftSimAdmin.AuthService.Start();
        }
    }
}
