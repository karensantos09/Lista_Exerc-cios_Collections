internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("\n********** Atividade 01 **********\n");

        List<string> tarefas = new List<string>();
        tarefas.Add("Lavar a louça");
        tarefas.Add("Lavar o banheiro");
        tarefas.Add("Lavar o quintal");
        tarefas.Add("Fazer a janta");

        tarefas.Insert(2, "Estender roupas");

        tarefas[4] = "Dormir";

        bool achou = tarefas.Contains("\"Lavar o carro\"");
        if (achou)
            Console.WriteLine("A tarefa existe");
        else
            Console.WriteLine("A tarefa não existe");
        tarefas.Remove("Lavar o banheiro");

        foreach (string item in tarefas)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\n********** Atividade 02 **********\n");
        {
            Dictionary<string, string> agenda = new Dictionary<string, string>();

            // 2) Insira pelo menos 5 contatos (nome e telefone)
            agenda["Maria"] = "11999990000";
            agenda["João"] = "11988880000";
            agenda["Ana"] = "11977770000";
            agenda["Carlos"] = "11966660000";
            agenda["Fernanda"] = "11955550000";

            Console.WriteLine("Contatos adicionados à agenda!");

            // 3) Altere o telefone de um contato específico
            agenda["Maria"] = "11900001111";
            Console.WriteLine("\nTelefone de Maria atualizado!");

            // 4) Pesquise se um nome (ex.: 'Maria') existe na agenda e, se existir, exiba o telefone
            string nomeProcurado = "Maria";
            if (agenda.ContainsKey(nomeProcurado))
            {
                Console.WriteLine($"\nTelefone de {nomeProcurado}: {agenda[nomeProcurado]}");
            }
            else
            {
                Console.WriteLine($"\n{nomeProcurado} não está na agenda.");
            }

            // 5) Remova um contato pelo nome
            string nomeParaRemover = "Ana";
            if (agenda.Remove(nomeParaRemover))
            {
                Console.WriteLine($"\nContato {nomeParaRemover} removido da agenda!");
            }
            else
            {
                Console.WriteLine($"\nContato {nomeParaRemover} não encontrado para remover.");
            }

            // 6) Exiba todos os contatos restantes (nome e telefone)
            Console.WriteLine("\nContatos restantes na agenda:");
            foreach (var contato in agenda)
            {
                Console.WriteLine($"Nome: {contato.Key}, Telefone: {contato.Value}");
            }
        }

        Console.WriteLine("\n********** Atividade 03 **********");

        Queue<string> fila = new Queue<string>();

        fila.Enqueue("Leonardo");
        fila.Enqueue("Karen");
        fila.Enqueue("Carlos");
        fila.Enqueue("Diana");
        fila.Enqueue("Eduardo");


        Console.WriteLine($"\nPróximo da fila: {fila.Peek()}");
        string atendido = fila.Dequeue();
        Console.WriteLine($"\nAtendendo: {atendido}");

        bool existe = fila.Contains("Karen");
        if (existe)
            Console.WriteLine("\nCarlos está na fila.");
        else
            Console.WriteLine("\nCarlos não está na fila.");

        Console.WriteLine("\nFila atual:");
        foreach (string pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }

        Console.WriteLine("********** Atividade 04 **********");
        Stack<string> historico = new Stack<string>();

        historico.Push("www.google.com");
        historico.Push("www.youtube.com");
        historico.Push("www.github.com");
        historico.Push("www.stackoverflow.com");
        historico.Push("www.microsoft.com");

        Console.WriteLine($"\nPágina atual: {historico.Peek()}");

        string paginaAnterior = historico.Pop();
        Console.WriteLine($"\nVoltando para a página: {paginaAnterior}");

        bool visitou = historico.Contains("www.github.com");
        if (visitou)
            Console.WriteLine("\nA página foi visitada");
        else
            Console.WriteLine("\nA página não foi visitada");

        Console.WriteLine("\nHistórico de navegação atual:");
        foreach (string url in historico)
        {
            Console.WriteLine(url);
        }
    }
}

