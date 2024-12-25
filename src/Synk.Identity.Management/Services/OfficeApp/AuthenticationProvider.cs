
using Microsoft.Identity.Client;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services.OfficeApp
{
    public class AuthenticationProvider : IAuthenticationProvider
    {
        IConfidentialClientApplication app;
        private IAccount _userAccount;
        string[] _spaces,_scopes;
        public AuthenticationProvider(string clientID,string tenantID,string secretKey,string []scopes)
        {
            //Set spaces
            _spaces = new string[]{ "https://graph.microsoft.com/.default" }; //constant may be need to changed in the future
            _scopes = scopes;
            app = ConfidentialClientApplicationBuilder.Create(clientID)
                    .WithClientSecret(secretKey)
                    .WithAuthority(new Uri($"https://login.microsoftonline.com/{tenantID}")) //Tenanet ID
                    .Build();
        }
        public async Task<string> GetToken()
        {
            if (_userAccount == null)
            {
                var result = await app.AcquireTokenForClient(_spaces)
                        .ExecuteAsync();
                _userAccount = result.Account;
                return result.AccessToken;
            }
            else
            {
                var result = await app
                        .AcquireTokenSilent(_scopes, _userAccount)
                        .ExecuteAsync();

                return result.AccessToken;
            }
        }
        public async Task AuthenticateRequestAsync(HttpRequestMessage request)
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("bearer", await GetToken());
        }

        public Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object> additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
