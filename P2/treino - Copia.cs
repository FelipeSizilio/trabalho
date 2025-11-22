using System;
using System.Collections.Generic;
using System.Linq;

namespace trabalho_p2
{

    // --- CLASSE BASE ABSTRATA (Fornecida por você) ---

    /// <summary>
    /// Classe base abstrata para todos os tipos de treino, definindo o contrato polimórfico.
    /// </summary>
    public abstract class Treino
    {
        public int TreinoId { get; set; }
        public DateTime Data { get; set; }
        public required string Nome { get; set; }

        public int EsforcoPercebido { get; set; } // Variável para armazenar o valor
        public int DuracaoMinutos { get; set; }

        /// <summary>
        /// Método abstrato que DEVE ser implementado pelas classes filhas (Polimorfismo).
        /// </summary>
        public abstract double CalcularEsforcoPercebido();
    }