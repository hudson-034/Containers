using System.Text.RegularExpressions;

namespace ContainRs.Domain.Models.ValuesObjects
{
    public class Email : BaseStringValue
    {
        public Email(string value) : base(value)
        {
            if (string.IsNullOrWhiteSpace(value) || !EmailRegex.IsMatch(value))
            {
                throw new ArgumentException("Invalid email format.");
            }
        }

        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    }
}
