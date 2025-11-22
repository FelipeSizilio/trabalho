using trabalho_p2;

public class TreinoDeForca : Treino
{
    // Propriedades específicas para treino de força
    public double VolumeTotalKg { get; set; }
    // Corrigido 'Mediarepeticao' para 'MediaRepeticoes' para resolver ambiguidade e ortografia
    public int MediaRepeticoes { get; set; }

    // Método polimórfico: Implementação específica para Força

    public override double CalcularEsforcoPercebido()
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        // Usando o formato de string que você forneceu
        // Usando VolumeTotalKg:F0 para formatar como número inteiro
        return $"[{treino.Nome} - Força] Data: {Data.ToShortDateString()}. Volume: {VolumeTotalKg:F0} kg. Esforço Calculado: {CalcularEsforcoPercebido}/10.";
    }
} 