using System;

namespace OOP_in_C_
{
    class HTML : Information
    {
        public string DateOfCreation { get; set; }
        public string DateOfChange { get; set; }
        public string Size { get; set; }

        public HTML() { }

        public HTML(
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

        public HTML(string Name, string Author, string[] Keywords, string Theme, string Path)
            : base(Name, Author, Keywords, Theme, Path) { }

        public HTML(string Name) : base(Name) { }

        public override void PrintValues()
        {
            PrintDocumentType("HTML");
            base.PrintValues();
            PrintField("Дата создания: ", DateOfCreation);
            PrintField("Дата изменения: ", DateOfChange);
            PrintField("Размер файла: ", Size);
            Console.ResetColor();
        }
    }
}
