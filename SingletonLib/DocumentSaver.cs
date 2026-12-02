using System;
using System.IO;

namespace SingletonLib
{
    public class DocumentSaver
    {
        private static DocumentSaver instance;

        public string RepositoryPath { get; private set; }

        private DocumentSaver()
        {
            RepositoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
            Directory.CreateDirectory(RepositoryPath);
        }

        public static DocumentSaver GetInstance()
        {
            if (instance == null)
            {
                instance = new DocumentSaver();
            }
            return instance;
        }

        public void Save(string fileName, string text)
        {
            File.AppendAllText(Path.Combine(RepositoryPath, fileName), text);
        }

        public string Load(string fileName)
        {
            string path = Path.Combine(RepositoryPath, fileName);
            return File.Exists(path) ? File.ReadAllText(path) : "";
        }
    }
}
