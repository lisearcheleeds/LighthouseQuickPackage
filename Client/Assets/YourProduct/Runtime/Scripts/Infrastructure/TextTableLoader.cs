using System.Collections.Generic;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using LighthouseExtends.TextTable;
using UnityEngine;
using UnityEngine.Networking;

namespace YourProduct.Infrastructure
{
    public sealed class TextTableLoader : ITextTableLoader
    {
        // Add the name of every new table here: a folder in StreamingAssets cannot be listed on Android and WebGL.
        static readonly string[] TableNames = { "Global" };

        public async UniTask<IReadOnlyDictionary<string, string>> LoadAsync(string languageCode, CancellationToken cancellationToken)
        {
            var texts = new Dictionary<string, string>();
            foreach (var tableName in TableNames)
            {
                var path = $"{Application.streamingAssetsPath}/TextTables/{tableName}.{languageCode}.tsv";
                AddTexts(await ReadFile(path, cancellationToken), texts);
            }

            return texts;
        }

        static async UniTask<string> ReadFile(string path, CancellationToken cancellationToken)
        {
            // On Android and WebGL the path is a URL, which only UnityWebRequest can read.
            if (!path.Contains("://"))
            {
                return File.ReadAllText(path);
            }

            using var request = UnityWebRequest.Get(path);
            await request.SendWebRequest().ToUniTask(cancellationToken: cancellationToken);
            return request.downloadHandler.text;
        }

        static void AddTexts(string tsv, Dictionary<string, string> texts)
        {
            var lines = tsv.Split('\n');

            // The first line is the header.
            for (var i = 1; i < lines.Length; i++)
            {
                var line = lines[i].TrimEnd('\r');
                var tab = line.IndexOf('\t');
                if (tab > 0)
                {
                    texts[line.Substring(0, tab)] = line.Substring(tab + 1);
                }
            }
        }
    }
}
