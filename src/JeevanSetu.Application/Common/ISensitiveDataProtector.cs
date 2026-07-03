namespace JeevanSetu.Application.Common
{
    public interface ISensitiveDataProtector
    {
        string Hash(string value);
    }
}
