using UMFIR.Debugging;

namespace UMFIR
{
    public class UMFIRConsts
    {
        public const string LocalizationSourceName = "UMFIR";

        public const string ConnectionStringName = "Default";

        public const bool MultiTenancyEnabled = true;


        /// <summary>
        /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
        /// </summary>
        public static readonly string DefaultPassPhrase =
            DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "77d04c805a5c43349f0a454bdc87a19c";
    }
}
