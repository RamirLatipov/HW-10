interface ICipher
{
    string Encode(string text);
    string Decode(string text);
}

// Поддерживаем русский (включая Ё) и английский алфавиты, каждый в двух регистрах.
abstract class Cipher : ICipher
{
    protected static readonly string[] Alphabets =
    {
        "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ",
        "абвгдеёжзийклмнопрстуфхцчшщъыьэюя",
        "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
        "abcdefghijklmnopqrstuvwxyz"
    };
    public abstract string Encode(string text);
    public abstract string Decode(string text);
}

class ACipher : Cipher
{
    private string Shift(string text, int offset)
    {
        char[] result = text.ToCharArray();
        for (int i = 0; i < result.Length; i++)
        {
            foreach (string alphabet in Alphabets)
            {
                int index = alphabet.IndexOf(result[i]);
                if (index >= 0)
                {
                    result[i] = alphabet[(index + offset + alphabet.Length) % alphabet.Length];
                    break;
                }
            }
        }
        return new string(result);
    }
    public override string Encode(string text) { return Shift(text, 1); }
    public override string Decode(string text) { return Shift(text, -1); }
}

class BCipher : Cipher
{
    private string ReverseAlphabet(string text)
    {
        char[] result = text.ToCharArray();
        for (int i = 0; i < result.Length; i++)
        {
            foreach (string alphabet in Alphabets)
            {
                int index = alphabet.IndexOf(result[i]);
                if (index >= 0)
                {
                    result[i] = alphabet[alphabet.Length - 1 - index];
                    break;
                }
            }
        }
        return new string(result);
    }
    public override string Encode(string text) { return ReverseAlphabet(text); }
    public override string Decode(string text) { return ReverseAlphabet(text); }
}
