using System.Collections.Generic;

namespace GCPro
{
    /// <summary>
    /// Helper class for determining Apple device model names from product type identifiers.
    /// Supports all Apple devices through 2025.
    /// </summary>
    public static class DeviceModelHelper
    {
        // Optional fallback dictionary for custom mappings
        private static readonly Dictionary<string, string> _customMappings = new Dictionary<string, string>();

        /// <summary>
        /// Get a custom model name if one exists in the mapping dictionary.
        /// </summary>
        private static string GetCustomModelName(string productType)
        {
            if (_customMappings.ContainsKey(productType))
            {
                return _customMappings[productType];
            }
            return productType;
        }

        /// <summary>
        /// Add a custom model mapping (useful for future devices before updating the library).
        /// </summary>
        public static void AddCustomMapping(string productType, string modelName)
        {
            _customMappings[productType] = modelName;
        }

        /// <summary>
        /// Determines the human-readable model name from an Apple product type identifier.
        /// Supports iPhone, iPad, iPod, and Apple Watch devices.
        /// </summary>
        /// <param name="productType">The Apple product type identifier (e.g., "iPhone14,5", "iPad13,1")</param>
        /// <returns>The human-readable model name (e.g., "iPhone 13", "iPad Air (4th Gen)")</returns>
        public static string DetermineModel(string productType)
        {
            string modelName = GetCustomModelName(productType);

            // ===================================================================
            //  [DEVICE] IPHONE MODELS
            // ===================================================================

            modelName = modelName.Replace("iPhone1,1", "iPhone Original");
            modelName = modelName.Replace("iPhone1,2", "iPhone 3G");
            modelName = modelName.Replace("iPhone2,1", "iPhone 3GS");
            modelName = modelName.Replace("iPhone3,1", "iPhone 4 (GSM)");
            modelName = modelName.Replace("iPhone3,2", "iPhone 4 (GSM Rev A)");
            modelName = modelName.Replace("iPhone3,3", "iPhone 4 (CDMA)");
            modelName = modelName.Replace("iPhone4,1", "iPhone 4S");
            modelName = modelName.Replace("iPhone5,1", "iPhone 5 (GSM)");
            modelName = modelName.Replace("iPhone5,2", "iPhone 5 (GSM+CDMA)");
            modelName = modelName.Replace("iPhone5,3", "iPhone 5C (GSM)");
            modelName = modelName.Replace("iPhone5,4", "iPhone 5C (Global)");
            modelName = modelName.Replace("iPhone6,1", "iPhone 5S (GSM)");
            modelName = modelName.Replace("iPhone6,2", "iPhone 5S (Global)");
            modelName = modelName.Replace("iPhone7,1", "iPhone 6 Plus");
            modelName = modelName.Replace("iPhone7,2", "iPhone 6");
            modelName = modelName.Replace("iPhone8,1", "iPhone 6s");
            modelName = modelName.Replace("iPhone8,2", "iPhone 6s Plus");
            modelName = modelName.Replace("iPhone8,4", "iPhone SE (1st Gen)");
            modelName = modelName.Replace("iPhone9,1", "iPhone 7 (Global)");
            modelName = modelName.Replace("iPhone9,2", "iPhone 7 Plus (Global)");
            modelName = modelName.Replace("iPhone9,3", "iPhone 7 (GSM)");
            modelName = modelName.Replace("iPhone9,4", "iPhone 7 Plus (GSM)");
            modelName = modelName.Replace("iPhone10,1", "iPhone 8 (Global)");
            modelName = modelName.Replace("iPhone10,2", "iPhone 8 Plus (Global)");
            modelName = modelName.Replace("iPhone10,3", "iPhone X (Global)");
            modelName = modelName.Replace("iPhone10,4", "iPhone 8 (GSM)");
            modelName = modelName.Replace("iPhone10,5", "iPhone 8 Plus (GSM)");
            modelName = modelName.Replace("iPhone10,6", "iPhone X (GSM)");
            modelName = modelName.Replace("iPhone11,2", "iPhone XS");
            modelName = modelName.Replace("iPhone11,4", "iPhone XS Max (China)");
            modelName = modelName.Replace("iPhone11,6", "iPhone XS Max (Global)");
            modelName = modelName.Replace("iPhone11,8", "iPhone XR");
            modelName = modelName.Replace("iPhone12,1", "iPhone 11");
            modelName = modelName.Replace("iPhone12,3", "iPhone 11 Pro");
            modelName = modelName.Replace("iPhone12,5", "iPhone 11 Pro Max");
            modelName = modelName.Replace("iPhone12,8", "iPhone SE (2nd Gen)");
            modelName = modelName.Replace("iPhone13,1", "iPhone 12 Mini");
            modelName = modelName.Replace("iPhone13,2", "iPhone 12");
            modelName = modelName.Replace("iPhone13,3", "iPhone 12 Pro");
            modelName = modelName.Replace("iPhone13,4", "iPhone 12 Pro Max");
            modelName = modelName.Replace("iPhone14,2", "iPhone 13 Pro");
            modelName = modelName.Replace("iPhone14,3", "iPhone 13 Pro Max");
            modelName = modelName.Replace("iPhone14,4", "iPhone 13 Mini");
            modelName = modelName.Replace("iPhone14,5", "iPhone 13");
            modelName = modelName.Replace("iPhone14,6", "iPhone SE (3rd Gen)");
            modelName = modelName.Replace("iPhone14,7", "iPhone 14");
            modelName = modelName.Replace("iPhone14,8", "iPhone 14 Plus");
            modelName = modelName.Replace("iPhone15,2", "iPhone 14 Pro");
            modelName = modelName.Replace("iPhone15,3", "iPhone 14 Pro Max");
            modelName = modelName.Replace("iPhone15,4", "iPhone 15");
            modelName = modelName.Replace("iPhone15,5", "iPhone 15 Plus");
            modelName = modelName.Replace("iPhone16,1", "iPhone 15 Pro");
            modelName = modelName.Replace("iPhone16,2", "iPhone 15 Pro Max");
            modelName = modelName.Replace("iPhone17,1", "iPhone 16 Pro");
            modelName = modelName.Replace("iPhone17,2", "iPhone 16 Pro Max");
            modelName = modelName.Replace("iPhone17,3", "iPhone 16");
            modelName = modelName.Replace("iPhone17,4", "iPhone 16 Plus");
            modelName = modelName.Replace("iPhone17,5", "iPhone 16e");
            
            // iPhone 17 Series (2025)
            modelName = modelName.Replace("iPhone18,1", "iPhone 17 Pro");
            modelName = modelName.Replace("iPhone18,2", "iPhone 17 Pro Max");
            modelName = modelName.Replace("iPhone18,3", "iPhone 17");
            modelName = modelName.Replace("iPhone18,4", "iPhone 17 Air");

            // ===================================================================
            //  [IPOD] IPOD MODELS
            // ===================================================================
            modelName = modelName.Replace("iPod1,1", "iPod Touch (1st Gen)");
            modelName = modelName.Replace("iPod2,1", "iPod Touch (2nd Gen)");
            modelName = modelName.Replace("iPod3,1", "iPod Touch (3rd Gen)");
            modelName = modelName.Replace("iPod4,1", "iPod Touch (4th Gen)");
            modelName = modelName.Replace("iPod5,1", "iPod Touch (5th Gen)");
            modelName = modelName.Replace("iPod7,1", "iPod Touch (6th Gen)");
            modelName = modelName.Replace("iPod9,1", "iPod Touch (7th Gen)");

            // ===================================================================
            //  [DEVICE] IPAD MODELS
            // ===================================================================
            // iPad (Original)
            modelName = modelName.Replace("iPad1,1", "iPad (1st Gen)");
            modelName = modelName.Replace("iPad1,2", "iPad (1st Gen) 3G");
            
            // iPad 2
            modelName = modelName.Replace("iPad2,1", "iPad 2 (WiFi)");
            modelName = modelName.Replace("iPad2,2", "iPad 2 (GSM)");
            modelName = modelName.Replace("iPad2,3", "iPad 2 (CDMA)");
            modelName = modelName.Replace("iPad2,4", "iPad 2 (WiFi, Rev A)");
            modelName = modelName.Replace("iPad2,5", "iPad Mini (1st Gen, WiFi)");
            modelName = modelName.Replace("iPad2,6", "iPad Mini (1st Gen, GSM)");
            modelName = modelName.Replace("iPad2,7", "iPad Mini (1st Gen, Global)");
            
            // iPad 3 & 4
            modelName = modelName.Replace("iPad3,1", "iPad (3rd Gen, WiFi)");
            modelName = modelName.Replace("iPad3,2", "iPad (3rd Gen, CDMA)");
            modelName = modelName.Replace("iPad3,3", "iPad (3rd Gen, GSM)");
            modelName = modelName.Replace("iPad3,4", "iPad (4th Gen, WiFi)");
            modelName = modelName.Replace("iPad3,5", "iPad (4th Gen, GSM)");
            modelName = modelName.Replace("iPad3,6", "iPad (4th Gen, Global)");
            
            // iPad Air & Mini 2/3
            modelName = modelName.Replace("iPad4,1", "iPad Air (WiFi)");
            modelName = modelName.Replace("iPad4,2", "iPad Air (Cellular)");
            modelName = modelName.Replace("iPad4,3", "iPad Air (China)");
            modelName = modelName.Replace("iPad4,4", "iPad Mini 2 (WiFi)");
            modelName = modelName.Replace("iPad4,5", "iPad Mini 2 (Cellular)");
            modelName = modelName.Replace("iPad4,6", "iPad Mini 2 (China)");
            modelName = modelName.Replace("iPad4,7", "iPad Mini 3 (WiFi)");
            modelName = modelName.Replace("iPad4,8", "iPad Mini 3 (Cellular)");
            modelName = modelName.Replace("iPad4,9", "iPad Mini 3 (China)");
            
            // iPad Air 2 & Mini 4
            modelName = modelName.Replace("iPad5,1", "iPad Mini 4 (WiFi)");
            modelName = modelName.Replace("iPad5,2", "iPad Mini 4 (Cellular)");
            modelName = modelName.Replace("iPad5,3", "iPad Air 2 (WiFi)");
            modelName = modelName.Replace("iPad5,4", "iPad Air 2 (Cellular)");
            
            // iPad Pro 1st Gen & iPad 5th Gen
            modelName = modelName.Replace("iPad6,3", "iPad Pro 9.7-inch (WiFi)");
            modelName = modelName.Replace("iPad6,4", "iPad Pro 9.7-inch (Cellular)");
            modelName = modelName.Replace("iPad6,7", "iPad Pro 12.9-inch (WiFi)");
            modelName = modelName.Replace("iPad6,8", "iPad Pro 12.9-inch (Cellular)");
            modelName = modelName.Replace("iPad6,11", "iPad 5 (WiFi)");
            modelName = modelName.Replace("iPad6,12", "iPad 5 (Cellular)");
            
            // iPad Pro 2nd Gen & iPad 6th Gen
            modelName = modelName.Replace("iPad7,1", "iPad Pro 2 (12.9-inch, WiFi)");
            modelName = modelName.Replace("iPad7,2", "iPad Pro 2 (12.9-inch, Cellular)");
            modelName = modelName.Replace("iPad7,3", "iPad Pro (10.5-inch, WiFi)");
            modelName = modelName.Replace("iPad7,4", "iPad Pro (10.5-inch, Cellular)");
            modelName = modelName.Replace("iPad7,5", "iPad 6 (WiFi)");
            modelName = modelName.Replace("iPad7,6", "iPad 6 (Cellular)");
            modelName = modelName.Replace("iPad7,11", "iPad 7 (WiFi)");
            modelName = modelName.Replace("iPad7,12", "iPad 7 (Cellular)");
            
            // iPad Pro 3rd Gen (2018)
            modelName = modelName.Replace("iPad8,1", "iPad Pro 3 (11-inch, WiFi)");
            modelName = modelName.Replace("iPad8,2", "iPad Pro 3 (11-inch, WiFi, 1TB Model)");
            modelName = modelName.Replace("iPad8,3", "iPad Pro 3 (11-inch, Cellular)");
            modelName = modelName.Replace("iPad8,4", "iPad Pro 3 (11-inch, Cellular, 1TB Model)");
            modelName = modelName.Replace("iPad8,5", "iPad Pro 3 (12.9-inch, WiFi)");
            modelName = modelName.Replace("iPad8,6", "iPad Pro 3 (12.9-inch, WiFi, 1TB Model)");
            modelName = modelName.Replace("iPad8,7", "iPad Pro 3 (12.9-inch, Cellular)");
            modelName = modelName.Replace("iPad8,8", "iPad Pro 3 (12.9-inch, Cellular, 1TB Model)");
            
            // iPad Pro 4th Gen (2020)
            modelName = modelName.Replace("iPad8,9", "iPad Pro 4 (11-inch, WiFi)");
            modelName = modelName.Replace("iPad8,10", "iPad Pro 4 (11-inch, Cellular)");
            modelName = modelName.Replace("iPad8,11", "iPad Pro 4 (12.9-inch, WiFi)");
            modelName = modelName.Replace("iPad8,12", "iPad Pro 4 (12.9-inch, Cellular)");
            
            // iPad Mini 5 & Air 3
            modelName = modelName.Replace("iPad11,1", "iPad Mini (5th Gen, WiFi)");
            modelName = modelName.Replace("iPad11,2", "iPad Mini (5th Gen, Cellular)");
            modelName = modelName.Replace("iPad11,3", "iPad Air (3rd Gen, WiFi)");
            modelName = modelName.Replace("iPad11,4", "iPad Air (3rd Gen, Cellular)");
            modelName = modelName.Replace("iPad11,6", "iPad (8th Gen, WiFi)");
            modelName = modelName.Replace("iPad11,7", "iPad (8th Gen, Cellular)");
            
            // iPad (9th Gen)
            modelName = modelName.Replace("iPad12,1", "iPad (9th Gen, WiFi)");
            modelName = modelName.Replace("iPad12,2", "iPad (9th Gen, Cellular)");
            
            // iPad Pro 5th Gen (M1, 2021)
            modelName = modelName.Replace("iPad13,4", "iPad Pro 11\" (3rd Gen, WiFi)");
            modelName = modelName.Replace("iPad13,5", "iPad Pro 11\" (3rd Gen, Cellular)");
            modelName = modelName.Replace("iPad13,6", "iPad Pro 11\" (3rd Gen, Cellular, China)");
            modelName = modelName.Replace("iPad13,7", "iPad Pro 11\" (3rd Gen, Cellular, mmWave)");
            modelName = modelName.Replace("iPad13,8", "iPad Pro 12.9\" (5th Gen, WiFi)");
            modelName = modelName.Replace("iPad13,9", "iPad Pro 12.9\" (5th Gen, Cellular)");
            modelName = modelName.Replace("iPad13,10", "iPad Pro 12.9\" (5th Gen, Cellular, China)");
            modelName = modelName.Replace("iPad13,11", "iPad Pro 12.9\" (5th Gen, Cellular, mmWave)");
            
            // iPad Air 4 & 5
            modelName = modelName.Replace("iPad13,1", "iPad Air (4th Gen, WiFi)");
            modelName = modelName.Replace("iPad13,2", "iPad Air (4th Gen, Cellular)");
            modelName = modelName.Replace("iPad13,16", "iPad Air (5th Gen, WiFi)");
            modelName = modelName.Replace("iPad13,17", "iPad Air (5th Gen, Cellular)");
            
            // iPad Mini 6
            modelName = modelName.Replace("iPad14,1", "iPad Mini (6th Gen, WiFi)");
            modelName = modelName.Replace("iPad14,2", "iPad Mini (6th Gen, Cellular)");
            
            // iPad (10th Gen)
            modelName = modelName.Replace("iPad13,18", "iPad (10th Gen, WiFi)");
            modelName = modelName.Replace("iPad13,19", "iPad (10th Gen, Cellular)");
            
            // iPad Pro 6th Gen (M2, 2022)
            modelName = modelName.Replace("iPad14,3", "iPad Pro 11\" (4th Gen, WiFi)");
            modelName = modelName.Replace("iPad14,4", "iPad Pro 11\" (4th Gen, Cellular)");
            modelName = modelName.Replace("iPad14,5", "iPad Pro 12.9\" (6th Gen, WiFi)");
            modelName = modelName.Replace("iPad14,6", "iPad Pro 12.9\" (6th Gen, Cellular)");
            
            // iPad Air M2 (2024)
            modelName = modelName.Replace("iPad14,8", "iPad Air 11\" (M2, WiFi)");
            modelName = modelName.Replace("iPad14,9", "iPad Air 11\" (M2, Cellular)");
            modelName = modelName.Replace("iPad14,10", "iPad Air 13\" (M2, WiFi)");
            modelName = modelName.Replace("iPad14,11", "iPad Air 13\" (M2, Cellular)");
            
            // iPad Mini 7 (A17 Pro)
            modelName = modelName.Replace("iPad16,1", "iPad Mini (7th Gen, WiFi)");
            modelName = modelName.Replace("iPad16,2", "iPad Mini (7th Gen, Cellular)");
            
            // iPad Pro M4 (2024)
            modelName = modelName.Replace("iPad16,3", "iPad Pro 11\" (M4, WiFi)");
            modelName = modelName.Replace("iPad16,4", "iPad Pro 11\" (M4, Cellular)");
            modelName = modelName.Replace("iPad16,5", "iPad Pro 13\" (M4, WiFi)");
            modelName = modelName.Replace("iPad16,6", "iPad Pro 13\" (M4, Cellular)");
            
            // iPad Air M3 (2025)
            modelName = modelName.Replace("iPad15,3", "iPad Air 11\" (M3, WiFi)");
            modelName = modelName.Replace("iPad15,4", "iPad Air 11\" (M3, Cellular)");
            modelName = modelName.Replace("iPad15,5", "iPad Air 13\" (M3, WiFi)");
            modelName = modelName.Replace("iPad15,6", "iPad Air 13\" (M3, Cellular)");
            
            // iPad A16 (2025)
            modelName = modelName.Replace("iPad15,7", "iPad (A16, WiFi)");
            modelName = modelName.Replace("iPad15,8", "iPad (A16, Cellular)");
            
            // iPad Pro M5 (2025)
            modelName = modelName.Replace("iPad17,1", "iPad Pro 11\" (M5, WiFi)");
            modelName = modelName.Replace("iPad17,2", "iPad Pro 11\" (M5, Cellular)");
            modelName = modelName.Replace("iPad17,3", "iPad Pro 13\" (M5, WiFi)");
            modelName = modelName.Replace("iPad17,4", "iPad Pro 13\" (M5, Cellular)");

            // ===================================================================
            //  ⌚ APPLE WATCH MODELS
            // ===================================================================
            // Series 0 (Original)
            modelName = modelName.Replace("Watch1,1", "Apple Watch 38mm");
            modelName = modelName.Replace("Watch1,2", "Apple Watch 42mm");
            
            // Series 1 & 2
            modelName = modelName.Replace("Watch2,6", "Apple Watch Series 1 38mm");
            modelName = modelName.Replace("Watch2,7", "Apple Watch Series 1 42mm");
            modelName = modelName.Replace("Watch2,3", "Apple Watch Series 2 38mm");
            modelName = modelName.Replace("Watch2,4", "Apple Watch Series 2 42mm");
            
            // Series 3
            modelName = modelName.Replace("Watch3,1", "Apple Watch Series 3 38mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch3,2", "Apple Watch Series 3 42mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch3,3", "Apple Watch Series 3 38mm (GPS)");
            modelName = modelName.Replace("Watch3,4", "Apple Watch Series 3 42mm (GPS)");
            
            // Series 4
            modelName = modelName.Replace("Watch4,1", "Apple Watch Series 4 40mm (GPS)");
            modelName = modelName.Replace("Watch4,2", "Apple Watch Series 4 44mm (GPS)");
            modelName = modelName.Replace("Watch4,3", "Apple Watch Series 4 40mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch4,4", "Apple Watch Series 4 44mm (GPS+Cellular)");
            
            // Series 5
            modelName = modelName.Replace("Watch5,1", "Apple Watch Series 5 40mm (GPS)");
            modelName = modelName.Replace("Watch5,2", "Apple Watch Series 5 44mm (GPS)");
            modelName = modelName.Replace("Watch5,3", "Apple Watch Series 5 40mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch5,4", "Apple Watch Series 5 44mm (GPS+Cellular)");
            
            // SE 1st Gen
            modelName = modelName.Replace("Watch5,9", "Apple Watch SE 40mm (GPS)");
            modelName = modelName.Replace("Watch5,10", "Apple Watch SE 44mm (GPS)");
            modelName = modelName.Replace("Watch5,11", "Apple Watch SE 40mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch5,12", "Apple Watch SE 44mm (GPS+Cellular)");
            
            // Series 6
            modelName = modelName.Replace("Watch6,1", "Apple Watch Series 6 40mm (GPS)");
            modelName = modelName.Replace("Watch6,2", "Apple Watch Series 6 44mm (GPS)");
            modelName = modelName.Replace("Watch6,3", "Apple Watch Series 6 40mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch6,4", "Apple Watch Series 6 44mm (GPS+Cellular)");
            
            // Series 7
            modelName = modelName.Replace("Watch6,6", "Apple Watch Series 7 41mm (GPS)");
            modelName = modelName.Replace("Watch6,7", "Apple Watch Series 7 45mm (GPS)");
            modelName = modelName.Replace("Watch6,8", "Apple Watch Series 7 41mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch6,9", "Apple Watch Series 7 45mm (GPS+Cellular)");
            
            // SE 2nd Gen
            modelName = modelName.Replace("Watch6,10", "Apple Watch SE 2 40mm (GPS)");
            modelName = modelName.Replace("Watch6,11", "Apple Watch SE 2 44mm (GPS)");
            modelName = modelName.Replace("Watch6,12", "Apple Watch SE 2 40mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch6,13", "Apple Watch SE 2 44mm (GPS+Cellular)");
            
            // Series 8
            modelName = modelName.Replace("Watch6,14", "Apple Watch Series 8 41mm (GPS)");
            modelName = modelName.Replace("Watch6,15", "Apple Watch Series 8 45mm (GPS)");
            modelName = modelName.Replace("Watch6,16", "Apple Watch Series 8 41mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch6,17", "Apple Watch Series 8 45mm (GPS+Cellular)");
            
            // Ultra
            modelName = modelName.Replace("Watch6,18", "Apple Watch Ultra 49mm");
            
            // Series 9
            modelName = modelName.Replace("Watch7,1", "Apple Watch Series 9 41mm (GPS)");
            modelName = modelName.Replace("Watch7,2", "Apple Watch Series 9 45mm (GPS)");
            modelName = modelName.Replace("Watch7,3", "Apple Watch Series 9 41mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch7,4", "Apple Watch Series 9 45mm (GPS+Cellular)");
            
            // Ultra 2
            modelName = modelName.Replace("Watch7,5", "Apple Watch Ultra 2 49mm");
            
            // Series 10
            modelName = modelName.Replace("Watch7,8", "Apple Watch Series 10 42mm (GPS)");
            modelName = modelName.Replace("Watch7,9", "Apple Watch Series 10 46mm (GPS)");
            modelName = modelName.Replace("Watch7,10", "Apple Watch Series 10 42mm (GPS+Cellular)");
            modelName = modelName.Replace("Watch7,11", "Apple Watch Series 10 46mm (GPS+Cellular)");

            return modelName;
        }
    }
}
