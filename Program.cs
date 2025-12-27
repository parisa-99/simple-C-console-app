using System;
using System.Collections.Generic;
using System.Linq;

namespace SimpleChat
{
    public class Message
    {
        public string Sender { get; }
        public string Text { get; }
        public DateTime Timestamp { get; }

        public Message(string sender, string text)
        {
            Sender = sender;
            Text = text;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm}] {Sender}: {Text}";
        }
    }

    public class ChatSession
    {
        private readonly List<Message> _messages = new();

        public IReadOnlyList<Message> Messages => _messages;

        public void AddMessage(string sender, string text)
        {
            _messages.Add(new Message(sender, text));
        }

        public IEnumerable<Message> GetRecent(int n)
        {
            if (n <= 0) yield break;
            int start = Math.Max(0, _messages.Count - n);
            for (int i = start; i < _messages.Count; i++)
                yield return _messages[i];
        }

        public IEnumerable<Message> GetAll() => _messages;

        public void Clear() => _messages.Clear();
    }

    public class ConsoleUI
    {
        private readonly ChatSession _session;
        private readonly string _userName;

        public ConsoleUI(ChatSession session, string userName)
        {
            _session = session;
            _userName = userName;
        }

        public void Run()
        {
            PrintWelcome();

            while (true)
            {
                Console.Write("> ");
                var line = Console.ReadLine();
                if (line == null) break; // EOF

                line = line.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                if (line.StartsWith("/"))
                {
                    if (!HandleCommand(line)) break;
                }
                else
                {
                    _session.AddMessage(_userName, line);
                    RenderRecent();
                }
            }

            Console.WriteLine("Goodbye!");
        }

        private void PrintWelcome()
        {
            Console.Clear();
            Console.WriteLine($"Simple Chat — user: {_userName}");
            Console.WriteLine("Type messages to add them to the chat.");
            Console.WriteLine("Commands: /help /history /clear /exit");
            Console.WriteLine();
        }

        private void RenderRecent(int count = 10)
        {
            Console.Clear();
            Console.WriteLine($"Simple Chat — user: {_userName}");
            Console.WriteLine();
            foreach (var msg in _session.GetRecent(count))
            {
                Console.WriteLine(msg.ToString());
            }
            Console.WriteLine();
        }

        private void RenderAll()
        {
            Console.Clear();
            Console.WriteLine($"Simple Chat — user: {_userName} (full history)");
            Console.WriteLine();
            foreach (var msg in _session.GetAll())
            {
                Console.WriteLine(msg.ToString());
            }
            Console.WriteLine();
        }

        // Returns false when the loop should exit
        private bool HandleCommand(string cmd)
        {
            switch (cmd.ToLowerInvariant())
            {
                case "/exit":
                    return false;
                case "/help":
                    Console.WriteLine("Commands:");
                    Console.WriteLine("  /help    - show this help");
                    Console.WriteLine("  /history - show full chat history");
                    Console.WriteLine("  /clear   - clear in-memory history");
                    Console.WriteLine("  /exit    - quit the program");
                    break;
                case "/history":
                    RenderAll();
                    break;
                case "/clear":
                    _session.Clear();
                    Console.Clear();
                    Console.WriteLine("Chat cleared.");
                    break;
                default:
                    Console.WriteLine($"Unknown command: {cmd}. Type /help.");
                    break;
            }

            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your name: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = "User";

            var session = new ChatSession();
            var ui = new ConsoleUI(session, name);
            ui.Run();
        }
    }
}
