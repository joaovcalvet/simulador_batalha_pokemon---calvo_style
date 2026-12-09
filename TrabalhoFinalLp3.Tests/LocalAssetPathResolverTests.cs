using Microsoft.VisualStudio.TestTools.UnitTesting;
using TrabalhoFinalLp3.Infrastructure.Resources;

namespace TrabalhoFinalLp3.Tests
{
    [TestClass]
    public class LocalAssetPathResolverTests
    {
        [TestMethod]
        public void Resolver_UsesCurrentAssetFolderLayout()
        {
            var resolver = new LocalAssetPathResolver(@"C:\App");

            Assert.AreEqual(@"C:\App\Imagens\25.png", resolver.GetImagePath(@"\25.png"));
            Assert.AreEqual(@"C:\App\poksounds\pikachucry.mp3", resolver.GetPokemonSoundPath(@"\pikachucry.mp3"));
            Assert.AreEqual(@"C:\App\btn.MP3", resolver.GetEffectSoundPath("btn.MP3"));
            Assert.AreEqual(@"C:\App\battle2.MP3", resolver.GetBattleMusicPath(2));
        }
    }
}
