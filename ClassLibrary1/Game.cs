using System.Runtime.CompilerServices;


namespace Info
{
    public class Game
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public string? Studio { get; set; }
        public string? Style { get; set; }
        public DateOnly Date { get; set; }

        public override string ToString()
        {
            return $"{Id} {Name} {Studio} {Style} {Date}";
        }
    }
}
