using Menu;

namespace ColorConfig.MenuUI
{
    public interface ICopyPasteConfig
    {
        bool ShouldCopyPaste { get; }
        string? Clipboard { get; set; }
        string? Copy();
        void Paste(string? clipboard);

    }
    public struct CopyPasteInput(bool cpy = false, bool paste = false)
    {
        public bool cpy = cpy, pste = paste;
    }
}
