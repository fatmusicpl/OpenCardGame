using System.Text.Json.Serialization;

namespace OpenCardGame.Core.Models; // dostosuj namespace jeśli trzeba

public class WorkerCard : Card
{
    [JsonIgnore]
    public override CardType CardType => CardType.Worker; // Upewnij się, że masz "Worker" w enumie CardType
}