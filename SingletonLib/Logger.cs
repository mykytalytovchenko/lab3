using System;

namespace SingletonLib
{
    public class Logger
    {
        private static Logger instance;

        public DocumentSaver Saver { get; private set; }
        public string FileName { get; private set; }

        private Logger()
        {
            Saver = DocumentSaver.GetInstance();
            FileName = "log.txt";
        }

        public static Logger GetInstance()
        {
            if (instance == null)
            {
                instance = new Logger();
            }
            return instance;
        }

        public void Log(string message)
        {
            Saver.Save(FileName, DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "  " + message + Environment.NewLine);
        }

        public string ReadLog()
        {
            return Saver.Load(FileName);
        }
    }
}
