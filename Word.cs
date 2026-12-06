using System;

namespace OOP_in_C_
{
    class Word : Information
    {
        public string DateOfCreation { get; set; }
        public string DateOfChange { get; set; }
        public string Size { get; set; }
        public string Password { get; set; }

        public Word() { }

        public Word(
            string Name,
            string Author,
            string[] Keywords,
            string Theme,
            string Path,
            string DateOfCreation,
            string DateOfChange,
            string Size
        ) : base(Name, Author, Keywords, Theme, Path)
        {
            this.DateOfCreation = DateOfCreation;
            this.DateOfChange = DateOfChange;
            this.Size = Size;
        }

        public Word(string Name, string Author, string[] Keywords, string Theme, string Path)
            : base(Name, Author, Keywords, Theme, Path) { }

        public Word(string Name) : base(Name) { }

        public override void PrintValues()
        {
            PrintDocumentType("DOC");
            base.PrintValues();
            PrintField("Дата создания: ", DateOfCreation);
            PrintField("Дата изменения: ", DateOfChange);
            PrintField("Размер файла: ", Size);
            PrintField("Пароль: ", Password, "Не существует!");
            Console.ResetColor();
        }
    }
}
