using System;
using System.IO;
using TrabalhoFinalLp3.Application.Contracts.Resources;

namespace TrabalhoFinalLp3.Infrastructure.Resources
{
    public sealed class LocalAssetPathResolver : IAssetPathResolver
    {
        private readonly string contentDirectory;

        public LocalAssetPathResolver()
            : this(Directory.GetCurrentDirectory())
        {
        }

        public LocalAssetPathResolver(string contentDirectory)
        {
            if (string.IsNullOrWhiteSpace(contentDirectory))
                throw new ArgumentException("O diretório de recursos é obrigatório.", nameof(contentDirectory));
            this.contentDirectory = contentDirectory;
        }

        public string GetImagePath(string relativePath)
        {
            return GetPath("Imagens", relativePath);
        }

        public string GetPokemonSoundPath(string relativePath)
        {
            return GetPath("poksounds", relativePath);
        }

        public string GetEffectSoundPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(contentDirectory, NormalizeRelativePath(fileName)));
        }

        public string GetBattleMusicPath(int trackNumber)
        {
            return GetEffectSoundPath("battle" + trackNumber + ".MP3");
        }

        private string GetPath(string folder, string relativePath)
        {
            return Path.GetFullPath(Path.Combine(contentDirectory, folder, NormalizeRelativePath(relativePath)));
        }

        private static string NormalizeRelativePath(string path)
        {
            return (path ?? string.Empty).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
    }
}
