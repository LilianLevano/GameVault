namespace GameVault.App.Services
{
    public static class ApiConfiguration
    {
        // The Android emulator reaches the localhost of the PC via 10.0.2.2
#if ANDROID
        public const string BaseUrl = "http://10.0.2.2:5081/";
        // To test on real android phone, use localhost instead of 10.0.2.2
        //public const string BaseUrl = "http://localhost:5081/";
#else
        public const string BaseUrl = "http://localhost:5081/";
#endif
    }
}