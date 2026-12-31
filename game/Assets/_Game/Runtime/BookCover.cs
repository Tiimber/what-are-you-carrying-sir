using TMPro;
using UnityEngine;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>Prints a title and an author on a book.</summary>
    public sealed class BookCover : MonoBehaviour
    {
        [SerializeField] private Renderer[] covers;
        [SerializeField] private TMP_Text[] titles;
        [SerializeField] private TMP_Text[] authors;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public Book Book { get; private set; }

        public void Print(Book book)
        {
            Book = book;
            int sum = 0;
            foreach (char letter in book.title) sum += letter;
            var colour = new MaterialPropertyBlock();
            colour.SetColor(BaseColor, Palette.BookCovers[sum % Palette.BookCovers.Length]);
            foreach (Renderer cover in covers) cover.SetPropertyBlock(colour);
            foreach (TMP_Text title in titles) title.text = book.title;
            foreach (TMP_Text author in authors) author.text = book.author;
        }
    }
}
