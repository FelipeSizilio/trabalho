using System;
using System.Collections.Generic;

namespace trabalho_p2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("--- Exemplo de Polimorfismo (C#) ---");

            // Podemos tratar ambos os objetos de forma unificada como o tipo base 'Treino'.
            List<Treino> treinosDoMes = new List<Treino>
            {
                // Instância de TreinoDeForca
                new TreinoDeForca
                {
                    TreinoId = 1,
                    Data = DateTime.Now.AddDays(-2),
                    Nome = "Pernas Pesado",
                    DuracaoMinutos = 75,
                    VolumeTotalKg = 8500, // Alto Volume
                    // Nome da propriedade corrigido para MediaRepeticoes
                    MediaRepeticoes = 2 // Perto da falha (RIR 2)
                },
                // Instância de TreinoDeCardio
                new TreinoCardio
                {
                    TreinoId = 2,
                    Data = DateTime.Now.AddDays(-1),
                    Nome = "Corrida Lenta",
                    DuracaoMinutos = 45,
                    DistanciaKm = 6.0,
                    FrequenciaCardiacaMedia = 135
                },
                // Outra instância de TreinoDeForca
                new TreinoDeForca
                {
                    TreinoId = 3,
                    Data = DateTime.Now,
                    Nome = "Braços Leve",
                    DuracaoMinutos = 50,
                    VolumeTotalKg = 4000,
                    // Nome da propriedade corrigido para MediaRepeticoes
                    MediaRepeticoes = 4 // Leve (RIR 4)
                }
            };


            Console.WriteLine("\nCalculando o Esforço Percebido (RPE) para cada treino:");
            foreach (var treino in treinosDoMes)
            {
                // A chamada é a mesma, mas o resultado é diferente
                // dependendo se é TreinoDeForca ou TreinoCardio (Polimorfismo).
                Console.WriteLine(treino.ToString());
            }

            // Exemplo de acesso polimórfico a um elemento específico
            var treinoPesado = treinosDoMes[0];
            Console.WriteLine($"\nO treino '{treinoPesado.Nome}' é do tipo: {treinoPesado.GetType().Name}");

            // Se quisermos acessar a propriedade específica, precisamos de um cast (ou 'as')
            if (treinoPesado is TreinoDeForca forca)
            {
                Console.WriteLine($"Detalhe de Força: Volume Total de {forca.VolumeTotalKg} kg.");
            }
        }
    }
}