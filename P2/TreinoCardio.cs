namespace trabalho_p2
{
    public class TreinoCardio : Treino
    {
        
        public double DistanciaKm { get; set; }
        public int FrequenciaCardiacaMedia { get; set; }



        public override double CalcularEsforcoPercebido
        {
            get
            {
                {

                    double esforcoBase = DistanciaKm * 0.5;
                    double fatorFC = FrequenciaCardiacaMedia / 20.0;

                    double esforcoFinal = esforcoBase + fatorFC * (DuracaoMinutos / 60.0);

                    this.EsforcoPercebido = (int)Math.Max(1, Math.Min(10, Math.Round(esforcoFinal)));
                    return this.EsforcoPercebido;
                }
            }
        }

        public override string ToString()
        {
            return $"[{Nome} - Cardio] Data: {Data.ToShortDateString()}. Distância: {DistanciaKm:F1} km. Esforço Calculado: {CalcularEsforcoPercebido}/10.";
        }
    }
}
