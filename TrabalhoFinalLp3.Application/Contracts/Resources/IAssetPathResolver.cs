namespace TrabalhoFinalLp3.Application.Contracts.Resources
{
    public interface IAssetPathResolver
    {
        string GetImagePath(string relativePath);
        string GetPokemonSoundPath(string relativePath);
        string GetEffectSoundPath(string fileName);
        string GetBattleMusicPath(int trackNumber);
    }
}
