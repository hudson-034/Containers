namespace ContainRs.Domain.Models.ValuesObjects
{
    public static class UfConverter
    {
        public static UnidadeFederativa? Converter(string? uf)
        {
            if (uf == null)
            {
                return null;
            }

            return Enum.TryParse(uf, true, out UnidadeFederativa unidadeFederativa) 
                ? unidadeFederativa 
                : null;
        }
    }
    
    public enum UnidadeFederativa
    {
        AC,
        AL,
        AP,
        AM,
        BA,
        CE,
        DF,
        ES,
        GO,
        MA,
        MT,
        MS,
        MG,
        PA,
        PB,
        PR,
        PE,
        PI,
        RJ,
        RN,
        RS,
        RO,
        RR,
        SC,
        SP,
        SE,
        TO
    }
}
