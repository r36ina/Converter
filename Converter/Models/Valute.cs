namespace Converter.Models
{
    public class Valute
    {
        public string? CharCode { get; set; }
        public int Nominal { get; set; }
        public string? Name { get; set; }
        public decimal Value { get; set; }

        public string DisplayName
        {
            get { return $"{Name} ({CharCode})"; }
        }

        public decimal Rate
        {
            get { return Value / Nominal; }
        }
    }
}