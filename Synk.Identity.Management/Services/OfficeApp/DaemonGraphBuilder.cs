using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CL.ActiveEngine.Workflow.ADSync.Services.OfficeApp
{
    public class DaemonGraphBuilder
    {
        string _appID, _tenantID,_secretKey;
        string[] _scopes;
        public DaemonGraphBuilder SetAppId(string appID)
        {
            _appID = appID;
            return this;
        }
        public DaemonGraphBuilder SetTenantId(string tenantID)
        {
            _tenantID = tenantID;
            return this;
        }
        public DaemonGraphBuilder SetClientSecret(string secretKey)
        {
            _secretKey = secretKey;
            return this;
        }
        public DaemonGraphBuilder SetAppScopes(string [] scopes)
        {
            _scopes = scopes;
            return this;
        }
        public GraphServiceClient Build()
        {
            //Call Authenticatino provider
            var provider = new AuthenticationProvider(_appID, _tenantID, _secretKey, _scopes);
            GraphServiceClient _client = new GraphServiceClient(provider);
            return _client;
        }
    }
}
