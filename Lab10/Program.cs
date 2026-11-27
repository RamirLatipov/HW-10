using System.Text;
class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Упражнение 10.1. Шифрование строк. Ввод не требуется."); string text = "Привет, Мир! Ёж, Яя Zz"; Console.WriteLine("Исходный текст: " + text); ICipher[] ciphers = { new ACipher(), new BCipher() }; foreach (ICipher cipher in ciphers) { string encoded = cipher.Encode(text); Console.WriteLine(cipher.GetType().Name + ": " + encoded); Console.WriteLine("Обратно: " + cipher.Decode(encoded)); }
    }
}
