namespace EsTree
{
    internal class Program
    {
        public class Node
        {
            public string Path { get; set; }
            public List<Node> Children { get; set; }
            public List<FileInfo> Files { get; set; }
            public long TotalSize { get; set; }

            public Node(string path)
            {
                Path = path;
                Children = new List<Node>();
                Files = new List<FileInfo>();
                TotalSize = 0;
            }
        }
        public class Tree
        {
            public Node Root { get; private set; }

            public Tree(string path)
            {
                Root = BuildTree(path);
            }

            private Node BuildTree(string path)
            {
                Node node = new Node(path);

                try
                {
                    // Aggiunge file
                    foreach (string file in Directory.GetFiles(path))
                    {
                        FileInfo fi = new FileInfo(file);
                        node.Files.Add(fi);
                        node.TotalSize += fi.Length;
                    }

                    // Aggiunge sottocartelle (figli)
                    foreach (string dir in Directory.GetDirectories(path))
                    {
                        Node child = BuildTree(dir); // ricorsione
                        node.Children.Add(child);
                        node.TotalSize += child.TotalSize;
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    // ignora cartelle senza accesso
                }

                return node;
            }

            public void Print()
            {
                PrintNode(Root, 0);
            }

            private void PrintNode(Node node, int level)
            {
                Console.WriteLine(new string(' ', level * 2) +
                                  "|- " + Path.GetFileName(node.Path) +
                                  $" ({FormatSize(node.TotalSize)})");

                foreach (Node child in node.Children)
                {
                    PrintNode(child, level + 1);
                }
            }

            public string FormatSize(long bytes)
            {
                double size = bytes;
                string[] suffix = { "B", "KB", "MB", "GB", "TB" };
                int i = 0;

                while (size >= 1024 && i < suffix.Length - 1)
                {
                    size /= 1024;
                    i++;
                }

                return $"{size:0.00} {suffix[i]}";
            }
        }
        static void Main(string[] args)
        {
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            Tree tree = new Tree(documentsPath);

            Console.WriteLine("Struttura ad albero:\n");
            tree.Print();

            Console.WriteLine("\nDimensione totale: " + tree.FormatSize(tree.Root.TotalSize));
            Console.ReadLine();
        }
    }
}