using System.Globalization;

namespace GildedTros.ConsoleApp
{
    /// <summary>
    /// Tiny hand-written parser for the console app's only option, <c>--days N</c> (or <c>--days=N</c>):
    /// the number of days to simulate. Without arguments the app simulates <see cref="Program.DaysToSimulate"/> days,
    /// exactly as before the option existed. Pure (no console access), so it is unit-testable.
    /// </summary>
    internal static class CommandLineOptions
    {
        public const string DaysOption = "--days";

        public static readonly string Usage =
            $"Usage: GildedTros.ConsoleApp [{DaysOption} N]   N = number of days to simulate, a whole number >= 0 (default {Program.DaysToSimulate}).";

        /// <summary>
        /// Reads the number of days from <paramref name="args"/>.
        /// </summary>
        /// <param name="args">The command-line arguments.</param>
        /// <param name="days">The parsed number of days, or the default when no option is given.</param>
        /// <param name="error">Why the arguments are invalid; <c>null</c> on success.</param>
        /// <returns>
        /// <c>false</c> for an unknown argument, a missing value, a value that is not a whole number, or a negative
        /// value (the core rejects negative days). When the option is given more than once, the last one wins.
        /// </returns>
        public static bool TryParseDays(string[] args, out int days, out string error)
        {
            days = Program.DaysToSimulate;
            error = null;

            for (var i = 0; i < args.Length; i++)
            {
                string value;
                if (args[i] == DaysOption)
                {
                    if (i + 1 >= args.Length)
                    {
                        error = $"Missing value for {DaysOption}.";
                        return false;
                    }
                    value = args[++i];
                }
                else if (args[i].StartsWith(DaysOption + "="))
                {
                    value = args[i].Substring(DaysOption.Length + 1);
                }
                else
                {
                    error = $"Unknown argument '{args[i]}'.";
                    return false;
                }

                if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out days))
                {
                    error = $"'{value}' is not a whole number of days.";
                    return false;
                }
                if (days < 0)
                {
                    error = $"The number of days cannot be negative ({days}).";
                    return false;
                }
            }

            return true;
        }
    }
}