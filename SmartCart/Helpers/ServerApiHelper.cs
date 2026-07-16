using System.Net;

namespace SmartCart.Helpers
{
    public static class ServerApiHelper
    {
        // check if ServerAPI is running
        public static bool IsServerAvailable()
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ApiRoutes.ServerState);
                request.Timeout = 1000;

                using HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                return response.StatusCode == HttpStatusCode.OK;
            }
            catch { return false; }
        }
    }
}
