namespace AgenciaTurismo.Services
{
    public class LogService
    {
        private readonly List<string> _logs = new();
        private readonly object _lock = new();

        public void RegistrarLog(string mensagem)
        {
            Action<string> log = LogToConsole;

            log += LogToFile;
            log += LogToMemory;

            string registro = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss}  - {mensagem}";
            
            lock (_lock)
            {
                log(registro);
            }
        }

        private void LogToConsole(string mensagem)
        {
            Console.WriteLine(mensagem);
        }

        private void LogToFile(string mensagem)
        {
            string caminho = Path.Combine(
                Directory.GetCurrentDirectory(),
                "logs.txt");

            File.AppendAllText(caminho, mensagem + Environment.NewLine);
        }

        private void LogToMemory(string mensagem)
        {
            _logs.Add(mensagem);
        }

        public List<string> ObterLogs()
        {
            lock (_lock)
            {
                return _logs.ToList();
            }
        }
    }
}
