using System.Net.Http.Headers;
using System.Text;

namespace Phantom
{
    internal sealed class HttpLoginer : ILoginer
    {
        private const double TIMEOUT_SECONDS = 5;

        private readonly HttpClient _client = new HttpClient();

        private readonly string _username;
        private readonly string _host;
        private readonly int _port;

        public string Username => _username;
        public string Host => _host;
        public int Port => _port;

        public HttpLoginer(string username, string host, int port = 80)
        {
            if (username == null)
                throw new ArgumentNullException(nameof(username));

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException(nameof(username) + " cannot be empty", nameof(username));

            if (port < 1 || port > 65535)
                throw new ArgumentOutOfRangeException(nameof(port), nameof(port) + " must be between 1 and 65535");

            if (Uri.CheckHostName(host) == UriHostNameType.Unknown)
                throw new ArgumentException(nameof(host) + " is not valid", nameof(host));

            _username = username;
            _host = host;
            _port = port;

            _client.Timeout = TimeSpan.FromSeconds(TIMEOUT_SECONDS);
        }

        public bool TryToLogin(string password)
        {
            UriBuilder builder = new UriBuilder();

            builder.Scheme = "http";
            builder.Host = _host;
            builder.Port = _port;

            Uri uri = builder.Uri;

            string encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_username}:{password}"));

            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri);

            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", encodedCredentials);
            try
            {
                using HttpResponseMessage response = _client.Send(request);

                return response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (HttpRequestException e)
            {
                throw new LoginException("No answer. Maybe the parameters you entered are not right", e);
            }
            catch (TaskCanceledException e)
            {
                throw new LoginException("No answer. Maybe the parameters you entered are not right", e);
            }
        }

        public override string ToString()
        {
            return $"Username:{_username}, Host:{_host}, Port:{_port}";
        }

        public override bool Equals(object? obj)
        {
            return obj is HttpLoginer loginer &&
                   _username == loginer._username &&
                   string.Equals(_host, loginer._host, StringComparison.OrdinalIgnoreCase) &&
                   _port == loginer._port;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_username, StringComparer.OrdinalIgnoreCase.GetHashCode(_host), _port);
        }
    }
}
