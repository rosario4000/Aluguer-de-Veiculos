using veiculo01;

class Program
{
    static void Main(string[] args)
    {
        List<Veiculo> veiculos = new List<Veiculo>();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ALUGUER DE AUTOMÓVEIS ===");
            Console.WriteLine("1 - Inserir novo veículo");
            Console.WriteLine("2 - Listar veículos");
            Console.WriteLine("3 - Atualizar quilometragem (simular aluguer)");
            Console.WriteLine("0 - Sair");
            Console.Write("Opção: ");
            string op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    InserirVeiculo(veiculos);
                    break;

                case "2":
                    ListarVeiculos(veiculos);
                    break;

                case "3":
                    AtualizarKms(veiculos);
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Opção inválida. Enter para continuar...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    static void InserirVeiculo(List<Veiculo> veiculos)
    {
        Console.Clear();
        Console.WriteLine("=== INSERIR VEÍCULO ===");

        try
        {
            string matricula = LerTextoObrigatorio("Matrícula: ");
            string marca = LerTexto("Marca: ");
            string modelo = LerTexto("Modelo: ");
            int ano = LerInt("Ano de Fabricação: ", min: 1886);
            double kms = LerDouble("Quilometragem inicial: ", min: 0);

            // opcional: evitar matrícula duplicada
            if (veiculos.Exists(v => v.Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Já existe um veículo com essa matrícula. Enter para voltar...");
                Console.ReadLine();
                return;
            }

            Veiculo v = new Veiculo(matricula, marca, modelo, ano, kms);
            veiculos.Add(v);

            Console.WriteLine("\nVeículo inserido com sucesso. Enter para continuar...");
            Console.ReadLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nErro: {ex.Message}");
            Console.WriteLine("Enter para continuar...");
            Console.ReadLine();
        }
    }

    static void ListarVeiculos(List<Veiculo> veiculos)
    {
        Console.Clear();
        Console.WriteLine("=== LISTA DE VEÍCULOS ===\n");

        if (veiculos.Count == 0)
        {
            Console.WriteLine("Nenhum veículo registado.");
        }
        else
        {
            for (int i = 0; i < veiculos.Count; i++)
            {
                Console.WriteLine($"[{i}]");
                Console.WriteLine(veiculos[i].ApresentarDados());
                Console.WriteLine("---------------------------");
            }
        }

        Console.WriteLine("\nEnter para continuar...");
        Console.ReadLine();
    }

    static void AtualizarKms(List<Veiculo> veiculos)
    {
        Console.Clear();
        Console.WriteLine("=== ATUALIZAR QUILOMETRAGEM ===");

        if (veiculos.Count == 0)
        {
            Console.WriteLine("Não há veículos para atualizar. Enter para continuar...");
            Console.ReadLine();
            return;
        }

        ListarVeiculosParaEscolha(veiculos);

        int idx = LerInt($"Escolhe o índice do veículo (0 a {veiculos.Count - 1}): ", min: 0, max: veiculos.Count - 1);
        double km = LerDouble("Km percorridos neste aluguer: ", min: 0.0000001);

        try
        {
            veiculos[idx].ActualizarQuilometragem(km);
            Console.WriteLine("\nQuilometragem atualizada com sucesso!");
            Console.WriteLine("\nDados atualizados:");
            Console.WriteLine(veiculos[idx].ApresentarDados());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nErro: {ex.Message}");
        }

        Console.WriteLine("\nEnter para continuar...");
        Console.ReadLine();
    }

    static void ListarVeiculosParaEscolha(List<Veiculo> veiculos)
    {
        Console.WriteLine();
        for (int i = 0; i < veiculos.Count; i++)
        {
            Console.WriteLine($"[{i}] {veiculos[i].Matricula} - {veiculos[i].Marca} {veiculos[i].Modelo}");
        }
        Console.WriteLine();
    }

    static string LerTexto(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? "";
    }

    static string LerTextoObrigatorio(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine()?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(s)) return s;
            Console.WriteLine("Campo obrigatório. Tenta novamente.");
        }
    }

    static int LerInt(string prompt, int? min = null, int? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();

            if (!int.TryParse(s, out int v))
            {
                Console.WriteLine("Valor inválido. Introduz um número inteiro.");
                continue;
            }

            if (min.HasValue && v < min.Value)
            {
                Console.WriteLine($"Valor inválido. Mínimo: {min.Value}");
                continue;
            }

            if (max.HasValue && v > max.Value)
            {
                Console.WriteLine($"Valor inválido. Máximo: {max.Value}");
                continue;
            }

            return v;
        }
    }

    static double LerDouble(string prompt, double? min = null, double? max = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();

            if (!double.TryParse(s, out double v))
            {
                Console.WriteLine("Valor inválido. Introduz um número (ex: 12,5 ou 12.5 dependendo do teu sistema).");
                continue;
            }

            if (min.HasValue && v < min.Value)
            {
                Console.WriteLine($"Valor inválido. Mínimo: {min.Value}");
                continue;
            }

            if (max.HasValue && v > max.Value)
            {
                Console.WriteLine($"Valor inválido. Máximo: {max.Value}");
                continue;
            }

            return v;
        }
    }
}
