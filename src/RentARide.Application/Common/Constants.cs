namespace RentARide.Application.Common;

public static class Constants
{
    public static class Cache
    {
        public const string VehicleTypesKey = "VehicleTypes";
        public const int VehicleTypesExpirationMinutes = 60;
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Customer = "Customer";
    }

    public static class Nager
    {
        public const string HttpClientName = "NagerDate";
        public const string CountryCode = "DE";
        public const decimal HolidaySurchargePercent = 10m;
    }
}
