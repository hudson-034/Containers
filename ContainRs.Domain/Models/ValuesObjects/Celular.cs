using System.Text.RegularExpressions;

namespace ContainRs.Domain.Models.ValuesObjects
{
    public class Celular : BaseStringValue
    {
        public Celular(string value) : base(value)
        {
            if (string.IsNullOrWhiteSpace(value) || !CelularRegex.IsMatch(value))
            {
                throw new ArgumentException("Invalid celular format.", nameof(value));
            }
        }

        private static readonly Regex CelularRegex = new(@"^\(\d{2}\) \d{10}$", RegexOptions.Compiled);
    }
}
