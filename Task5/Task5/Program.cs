using System;
using System.Collections.Generic;

namespace DesignPatterns.MementoTask
{
    public interface IMemento
    {
        string GetName();
        DateTime GetDate();
    }

    public class TextDocumentMemento : IMemento
    {
        private readonly string _state;
        private readonly DateTime _date;

        public TextDocumentMemento(string state)
        {
            _state = state;
            _date = DateTime.Now;
        }

        public string GetState() => _state;

        public string GetName() => $"{_date:HH:mm:ss} - Збережений стан ({_state.Length} символів)";
        public DateTime GetDate() => _date;
    }

    public class TextDocument
    {
        private string _content = "";

        public void Type(string text)
        {
            _content += text;
        }

        public string GetContent()
        {
            return _content;
        }

        public IMemento Save()
        {
            return new TextDocumentMemento(_content);
        }

        public void Restore(IMemento memento)
        {
            if (!(memento is TextDocumentMemento concreteMemento))
            {
                throw new Exception("Невідомий клас Memento");
            }

            _content = concreteMemento.GetState();
        }
    }

    public class TextEditor
    {
        private Stack<IMemento> _history = new Stack<IMemento>();
        private TextDocument _document;

        public TextEditor(TextDocument document)
        {
            _document = document;
        }

        public void Backup()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[TextEditor] Збереження стану документа...");
            Console.ResetColor();

            _history.Push(_document.Save());
        }

        public void Undo()
        {
            if (_history.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[TextEditor] Історія порожня. Немає що скасовувати.");
                Console.ResetColor();
                return;
            }

            var memento = _history.Pop();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n[TextEditor] Відновлення стану до: {memento.GetName()}");
            Console.ResetColor();

            try
            {
                _document.Restore(memento);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Помилка відновлення: {e.Message}");
            }
        }

        public void ShowHistory()
        {
            Console.WriteLine("\nІсторія збережень:");
            foreach (var memento in _history)
            {
                Console.WriteLine(memento.GetName());
            }
            Console.WriteLine("-------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Текстовий редактор (Патерн Мементо):\n");

            var document = new TextDocument();
            var editor = new TextEditor(document);

            Console.WriteLine("Дія: Вводимо текст 'Привіт, '");
            document.Type("Привіт, ");
            editor.Backup();

            Console.WriteLine("Дія: Вводимо текст 'світ! '");
            document.Type("світ! ");
            editor.Backup();

            Console.WriteLine("Дія: Вводимо помилковий текст 'Абвгд...'");
            document.Type("Абвгд...");

            Console.WriteLine($"\nПОТОЧНИЙ ТЕКСТ: \"{document.GetContent()}\"");

            editor.ShowHistory();

            editor.Undo();
            Console.WriteLine($"ПОТОЧНИЙ ТЕКСТ: \"{document.GetContent()}\"");

            editor.Undo();
            Console.WriteLine($"ПОТОЧНИЙ ТЕКСТ: \"{document.GetContent()}\"");

            editor.Undo();

            Console.ReadLine();
        }
    }
}