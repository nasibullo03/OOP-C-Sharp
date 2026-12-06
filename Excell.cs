using System;

namespace OOP_in_C_
{
    class Excell : Information
    {
        public string DateOfCreation { get; set; }
        public string DateOfChange { get; set; }
        public string Size { get; set; }
        public string Password { get; set; }

        public Excell() { }

        public Excell(
            string Name,
            string Author,
            string[] Keywords,
            string Theme,
            string Path,
            string DateOfCreation,
            string DateOfChange,
            string Size,
            string Password
        ) : base(Name, Author, Keywords, Theme, Path)
        {
            this.DateOfCreation = DateOfCreation;
            this.DateOfChange = DateOfChange;
            this.Size = Size;
            this.Password = Password;
        }

        public Excell(string Name, string Author, string[] Keywords, string Theme, string Path)
            : base(Name, Author, Keywords, Theme, Path) { }

        public Excell(string Name) : base(Name) { }

        public override void PrintValues()
        {
            PrintDocumentType("EXL");
            base.PrintValues();
            PrintField("Дата создания: ", DateOfCreation);
            PrintField("Дата изменения: ", DateOfChange);
            PrintField("Размер файла: ", Size);
            PrintField("Пароль: ", Password, "Не существует!");
            Console.ResetColor();
        }
    }
}
