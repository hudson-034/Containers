using System.Text.RegularExpressions;

namespace ContainRs.Domain.Models.ValuesObjects
{
    public class Cpf : BaseStringValue
    {
        public Cpf(string value) : base(value)
        {
            if (string.IsNullOrWhiteSpace(value) || !CpfRegex.IsMatch(value))
            {
                throw new ArgumentException("Invalid CPF format.", nameof(value));
            }
        }

        private static readonly Regex CpfRegex = new(@"^\d{11}$", RegexOptions.Compiled);
    }
}
