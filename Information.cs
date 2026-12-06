using System;

namespace OOP_in_C_
{
    class Information
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string[] Keywords { get; set; }
        public string Theme { get; set; }
        public string Path { get; set; }

        public Information(string Name, string Author, string[] Keywords, string Theme, string Path)
        {
            this.SetValues(Name, Author, Keywords, Theme, Path);
        }

        public Information(string Name) => this.Name = Name;

        public Information() { }

        public void SetValues(
            string Name,
            string Author,
            string[] Keywords,
            string Theme,
            string Path
        )
        {
            this.Name = Name;
            this.Author = Author;
            this.Keywords = Keywords;
            this.Theme = Theme;
            this.Path = Path;
        }

        protected virtual void Print(string Parameter, string ParameterValue)
        {
            Console.ResetColor();
            Console.Write(Parameter);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine(ParameterValue);
        }

        protected void PrintDocumentType(string fileType)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write("Тип файла: ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(fileType);
        }

        protected void PrintField(string label, string value, string fallback = "Не определен!")
        {
            Print(label, string.IsNullOrEmpty(value) ? fallback : value);
        }

        public virtual void PrintValues()
        {
            string keywordsText = Keywords != null ? string.Join(", ", Keywords) : string.Empty;

            PrintField("Имя: ", Name);
            PrintField("Автор: ", Author);
            PrintField("Ключевые слова: ", keywordsText);
            PrintField("Тематика: ", Theme);
            PrintField("Путь к файлу: ", Path);

            Console.ResetColor();
        }
    }
}
