using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> tarefas = new List<string>();
        bool continuar = true;

        while (continuar)
        {
            
            Console.Clear();
            Console.WriteLine("Gerenciador de Tarefas");
            Console.WriteLine("----------------------");
            Console.WriteLine($"Número de tarefas cadastradas: {tarefas.Count}");
            Console.WriteLine("1. Adicionar Tarefa");
            Console.WriteLine("2. Listar Tarefas");
            Console.WriteLine("3. Remover Tarefa");
            Console.WriteLine("4. Sair");
            Console.WriteLine("Escolha uma opção:");

            
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    AdicionarTarefa(tarefas);
                    break;
                case "2":
                    ListarTarefas(tarefas);
                    break;
                case "3":
                    RemoverTarefa(tarefas);
                    break;
                case "4":
                    Console.WriteLine("Saindo... Até logo!");
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opção inválida. Pressione qualquer tecla para tentar novamente.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    
    static void AdicionarTarefa(List<string> tarefas)
    {
        Console.Clear();
        Console.WriteLine("Digite o nome da tarefa:");
        string tarefa = Console.ReadLine();

        if (tarefas.Contains(tarefa))
        {
            Console.WriteLine("Tarefa já existe! Não é possível adicionar duplicatas.");
        }
        else
        {
            tarefas.Add(tarefa);
            Console.WriteLine($"Tarefa '{tarefa}' adicionada com sucesso!");
        }
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }

    
    static void ListarTarefas(List<string> tarefas)
    {
        Console.Clear();
        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada.");
        }
        else
        {
            Console.WriteLine("Tarefas cadastradas:");
            for (int i = 0; i < tarefas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tarefas[i]}");
            }
        }
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }

    
    static void RemoverTarefa(List<string> tarefas)
    {
        Console.Clear();
        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada para remover.");
            Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
            return;
        }

        
        ListarTarefas(tarefas);

        Console.WriteLine("Digite o número da tarefa que deseja remover:");
        if (int.TryParse(Console.ReadLine(), out int numeroTarefa) && numeroTarefa > 0 && numeroTarefa <= tarefas.Count)
        {
            string tarefaRemovida = tarefas[numeroTarefa - 1];
            tarefas.RemoveAt(numeroTarefa - 1);
            Console.WriteLine($"Tarefa '{tarefaRemovida}' removida com sucesso!");
        }
        else
        {
            Console.WriteLine("Número de tarefa inválido.");
        }
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }
}
