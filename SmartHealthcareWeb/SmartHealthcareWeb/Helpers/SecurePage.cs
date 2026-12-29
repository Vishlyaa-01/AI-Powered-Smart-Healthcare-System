
using System;
using System.Security.Cryptography;
using System.Web.UI;

namespace SmartHealthcareWeb.Helpers
{
    public class SecurePage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            const string tokenKey = "ViewStateUserToken";

            if (Session != null)
            {
                string token =
                    Session[tokenKey] as string;

                if (string.IsNullOrEmpty(token))
                {
                    byte[] randomBytes = new byte[32];

                    using (RandomNumberGenerator rng =
                        RandomNumberGenerator.Create())
                    {
                        rng.GetBytes(randomBytes);
                    }

                    token =
                        Convert.ToBase64String(randomBytes);

                    Session[tokenKey] = token;
                }

                ViewStateUserKey = token;
            }

            base.OnInit(e);
        }
    }
}
