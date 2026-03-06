namespace ClassLibrary
{
    public class DocumentMemento
    {
        public string Content { get; private set; }

        public DocumentMemento(string content)
        {
            Content = content;
        }
    }
    public class TextDocument
    {
        public string Content { get; set; } = string.Empty;

        public DocumentMemento Save()
        {
            return new DocumentMemento(Content);
        }

        public void Restore(DocumentMemento memento)
        {
            Content = memento.Content;
        }

        public void Print()
        {
            Console.WriteLine($"Поточний стан документа: \"{Content}\"");
        }
    }

    public class TextEditor
    {
        public TextDocument Document { get; private set; }
        private Stack<DocumentMemento> _history = new Stack<DocumentMemento>();

        public TextEditor()
        {
            Document = new TextDocument();
        }

        public void Type(string text)
        {
            SaveState();
            Document.Content += text;
        }

        private void SaveState()
        {
            _history.Push(Document.Save());
        }

        public void Undo()
        {
            if (_history.Count > 0)
            {
                var previousState = _history.Pop();
                Document.Restore(previousState);
                Console.WriteLine("Дія скасована (Undo).");
            }
            else
            {
                Console.WriteLine("Немає дій для скасування.");
            }
        }
    }
}