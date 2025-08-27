namespace UnityAssetStudio.Exporters.Spine.Utility
{
    public interface IStringSanitizer
    {
        string Encode(string value);

        string Decode(string value);
    }
}
