using Chris82111.GitManager.GitHosting.Models;
using System.Text.RegularExpressions;

namespace Chris82111.GitManager.GitHosting.Helpers
{
    /// <summary>
    /// Provides helper methods for Git hosting assets.
    /// </summary>
    public class GitHostingAssetHelper
    {
        /// <summary>
        /// Finds assets whose names match the specified regular expression.
        /// </summary>
        /// <param name="list">The assets to search.</param>
        /// <param name="regex">The regular expression to match against asset names.</param>
        /// <returns>A list of matching assets and their corresponding regex matches.</returns>
        public static List<KeyValuePair<GitHostingAssetDto, Match>> Find(List<GitHostingAssetDto> list, Regex regex)
        {
            var result = new List<KeyValuePair<GitHostingAssetDto, Match>>();

            foreach(var  item in list)
            {
                var m = regex.Match(item.Name);
                if (m.Success)
                {
                    result.Add(new KeyValuePair<GitHostingAssetDto, Match>(item, m));
                }
            }

            return result;
        }
    }
}
