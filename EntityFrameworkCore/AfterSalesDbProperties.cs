namespace IKCO.AfterSales.EntityFrameworkCore
{
    public static class AfterSalesDbProperties
    {
        public static string? Schema { get; set; }
        public static string DbTablePrefix { get; set; } = "IKCO.";
        public static string? DbSchema { get; set; }
        public const string ConnectionStringName = "Default";
    }
}
