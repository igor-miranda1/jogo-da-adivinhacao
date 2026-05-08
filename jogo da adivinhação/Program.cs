Random random = new Random();

int numeroSecreto = random.Next(1, 101);

Console.WriteLine("Bem-vindo ao jogo da adivinhação!");

Console.WriteLine("Tente adivinhar o número secreto entre 1 e 100.");

int numeroTentativas = 0;

while (true)

{
    string entradaUsuario = Console.ReadLine();
    if (!int.TryParse(entradaUsuario, out int numeroUsuario))
    {
        Console.WriteLine("Entrada inválida! Por favor, digite um número inteiro.");
        continue;
    }

    if (numeroUsuario < 1 || numeroUsuario > 100)
    {
        Console.WriteLine("Digite um número entre 1 e 100!");
        continue;
    }

    numeroTentativas++;

    if (numeroUsuario < numeroSecreto)
    {
        Console.WriteLine("Palpite muito baixo! Tente novamente.");
    }
    else if (numeroUsuario > numeroSecreto)
    {
        Console.WriteLine("Palpite muito alto! Tente novamente");
    }
    else if (numeroUsuario == numeroSecreto)
    {
        Console.WriteLine("Parabéns! Você adivinhou o número secreto!");
        Console.WriteLine($"Número de tentativas: {numeroTentativas}");
        break;
    }
}

