using Dictator.ConsoleInterface;

namespace Dictator.Web.Services;

/// <summary>
///     Reads the web edition's game seed from the page address, as in <c>https://…/Dictator/?seed=42</c>.
/// </summary>
public static class WebGameSeed
{
    /// <summary>
    ///     Gets the seed given in the address's <c>seed</c> query parameter. When there is none, or it is not a whole
    ///     number, a new seed is picked: a mistyped link still starts a game, and the page shows the seed in use.
    /// </summary>
    /// <param name="uri">The page's absolute address.</param>
    /// <returns>The seed to play with.</returns>
    public static GameSeed FromUri(string uri)
    {
        string? value = ReadQueryValue(uri, GameSeed.OptionName);

        if (value is not null)
        {
            try
            {
                return GameSeed.Resolve(value);
            }
            catch (FormatException)
            {
                // Fall through to a new seed.
            }
        }

        return GameSeed.Resolve(null!);
    }

    /// <summary>
    ///     Builds the address that replays a game with the given seed, keeping the rest of the page's address.
    /// </summary>
    /// <param name="uri">The page's absolute address.</param>
    /// <param name="seed">The seed to replay.</param>
    /// <returns>The address with its query set to <c>?seed=</c> and the seed.</returns>
    public static string BuildReplayUri(string uri, GameSeed seed)
    {
        var builder = new UriBuilder(uri)
        {
            Query = $"{GameSeed.OptionName}={seed.Value}",
            Fragment = string.Empty
        };

        return builder.Uri.AbsoluteUri;
    }

    private static string? ReadQueryValue(string uri, string name)
    {
        string query = new Uri(uri).Query.TrimStart('?');

        foreach (string pair in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] parts = pair.Split('=', 2);

            if (string.Equals(Uri.UnescapeDataString(parts[0]), name, StringComparison.OrdinalIgnoreCase))
            {
                return parts.Length == 2 ? Uri.UnescapeDataString(parts[1]) : string.Empty;
            }
        }

        return null;
    }
}
