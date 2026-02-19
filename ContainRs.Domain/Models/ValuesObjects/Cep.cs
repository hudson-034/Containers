using System.Text.RegularExpressions;

namespace ContainRs.Domain.Models.ValuesObjects
{
    public class Cep : BaseStringValue
    {
        public Cep(string value) : base(value)
        {
            if (string.IsNullOrWhiteSpace(value) || !CepRegex.IsMatch(value))
            {
                throw new ArgumentException("Invalid CEP format.");
            }
        }

        private static readonly Regex CepRegex = new(@"^^\d{5}-\d{3}$", RegexOptions.Compiled);
    }
}
