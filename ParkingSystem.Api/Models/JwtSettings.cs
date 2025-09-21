namespace ParkingSystem.Api
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
        public string Issuer { get; set; } = "ParkingSystem";
        public string Audience { get; set; } = "ParkingSystemUsers";
        public int ExpiryHours { get; set; } = 8;
    }
}
