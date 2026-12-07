using UnityEngine;
using UnityEngine.UI;

public class Cryptor : MonoBehaviour
{
    [SerializeField] private Text display;
    [SerializeField] private Button decryptButton;
    [SerializeField] private Button peelButton;
    [SerializeField] private Button correctButton;
    [SerializeField] private Button encryptButton;
    [SerializeField] private string text;

    private void Start()
    {
        decryptButton.onClick.AddListener(Decrypt);
        peelButton.onClick.AddListener(Peel);
        correctButton.onClick.AddListener(Correct);
        encryptButton.onClick.AddListener(Encrypt);
        Refresh();
    }

    public void Decrypt()
    {
        text = text.Replace('*', 'u'); 
        Refresh();
    }

    public void Correct()
    {
        text = text.Replace(">", "\n");
        Refresh(); 
    }
    public void Peel()
    {
        text = text.Replace("$", "");
        if (text.EndsWith("zzz")) text = text.Substring(0, text.Length - 3);
        Refresh();
    }
    public void Encrypt()
    {

        char[] chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            char c = chars[i];
            if (c >= 'a' && c <= 'z') chars[i] = (char)('a' + (c - 'a' + 3) % 26);
            else if (c >= 'A' && c <= 'Z') chars[i] = (char)('A' + (c - 'A' + 3) % 26);
        }
        System.Array.Reverse(chars);
        for (int i = 0; i < chars.Length; i++)
        {
            char c = chars[i];
            if (c >= 'a' && c <= 'z') chars[i] = (char)(c - 'a' + 'A');
            else if (c >= 'A' && c <= 'Z') chars[i] = (char)(c - 'A' + 'a');
        }
        text = new string(chars);
        Refresh();
    }

    private void Refresh()
    {
        if (display != null) display.text = text; 
        
    }
}

