namespace DVLD.Shared
{
    /// <summary>
    /// Immutable data transfer object for a country.
    /// </summary>
    public sealed record CountryDto
    {
        /// <summary>
        /// Gets the country identifier.
        /// </summary>
        public int CountryID { get; init; }

        /// <summary>
        /// Gets the country name.
        /// </summary>
        public string CountryName { get; init; } = string.Empty;
    }
}
