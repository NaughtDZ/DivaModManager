using System;
using Octokit;

namespace DivaModManager
{
    internal static class GitHubClientFactory
    {
        // Anonymous GitHub API calls are limited to 60/hour per IP, which is easy to
        // exhaust behind a shared connection. An optional token raises that to 5000/hour.
        public static GitHubClient Create(string productName = "DivaModManager")
        {
            var client = new GitHubClient(new ProductHeaderValue(productName));
            var token = Environment.GetEnvironmentVariable("DMM_GITHUB_TOKEN");
            if (string.IsNullOrWhiteSpace(token))
                token = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
            if (!string.IsNullOrWhiteSpace(token))
                client.Credentials = new Credentials(token);
            return client;
        }
    }
}
