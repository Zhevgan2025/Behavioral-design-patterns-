using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BehavioralPatternsLab.behavioral.patterns
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }


    public class TextEditor
    {
        public string Text { get; private set; } = "";

        public void add(string s) => Text += s;

        public void RemoveLast(int count)
        {
            if (count <= 0) return;
            if (count > Text.Length) count = Text.Length;
            Text = Text.Substring(0, Text.Length - count);
        }

    }

    public class AddTextCommand : ICommand
    {
        public readonly TextEditor _editor;
        public readonly string _text;

        public AddTextCommand(TextEditor editor, string text)
        {
            _editor = editor;
            _text = text;

        }
        public void Execute() => _editor.add(_text);

        public void Undo() => _editor.RemoveLast(_text.Length);
    }


    public class CommandInvoker
    {
        private readonly Stack<ICommand> _history = new();

        public void Execute(ICommand command)
        {
            command.Execute();
            _history.Push(command);
        }

        public void UndoLast()
        {
            if (_history.Count == 0) return;
            var cmd = _history.Pop();
            cmd.Undo();
        }

    }
    internal class Program
    {
        static void Main()
        {
            var editor = new TextEditor();
            var invoker = new CommandInvoker();
            invoker.Execute(new AddTextCommand(editor, "Hello "));
            invoker.Execute(new AddTextCommand(editor, "world!"));
            Console.WriteLine(editor.Text);
            invoker.UndoLast();
            Console.WriteLine("After undo: " + editor.Text);
        }
    }
}
