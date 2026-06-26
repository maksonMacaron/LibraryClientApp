namespace LibraryClient
{
    public enum BookStatus
    {
        Доступна,
        Выдана,
        Забронирована,
        НаРемонте,
        Списана
    }

    public class BookItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string Isbn { get; set; } = string.Empty;

        public int PublicationYear { get; set; }

        public string InventoryNumber { get; set; } = string.Empty;

        public BookStatus Status { get; set; }
    }
}