using System.Security.Cryptography;
using System.Text;

namespace UrlShortener.Services;

public interface IShortCodeGenerator
{
	string Generate(int length = 7);
}

public class ShortCodeGenerator : IShortCodeGenerator
{
	private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

	public string Generate(int length = 7)
	{
		Span<byte> buffer = stackalloc byte[length];
		RandomNumberGenerator.Fill(buffer);
		var sb = new StringBuilder(length);
		for (int i = 0; i < length; i++)
		{
			int index = buffer[i] % Alphabet.Length;
			sb.Append(Alphabet[index]);
		}
		return sb.ToString();
	}
}


