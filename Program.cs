using System.Text;
using System.Text.Json;

namespace LegoDimensionsNFC
{
    class Character
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public string world { get; set; } = "";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== LEGO Dimensions Tag Generator (C#) ===\n");

            // Load character map
            List<Character> characters = LoadCharacterMap();
            if (characters.Count == 0)
            {
                Console.WriteLine("Error: Could not load charactermap.json");
                return;
            }

            // Input: UID (14 hex chars)
            Console.Write("Enter Tag UID (e.g., 5A241D4F054189): ");
            string uidHex = Console.ReadLine()?.Replace(":", "").Replace(" ", "") ?? "";

            if (uidHex.Length != 14)
            {
                Console.WriteLine("Error: UID must be 7 bytes (14 hex characters).");
                return;
            }

            // Input: Character ID (Decimal) - empty to show all
            Console.Write("Enter Character ID (or press Enter to show all): ");
            string input = Console.ReadLine() ?? "";

            // Calculate Password (needed for all characters)
            string pwd = CalculatePassword(uidHex);

            if (string.IsNullOrWhiteSpace(input))
            {
                // Display all characters
                Console.WriteLine("\n--- NFC COMMANDS FOR ALL CHARACTERS ---");
                Console.WriteLine($"[Page 03] A2:03:E1101200  (Common for all)");
                Console.WriteLine($"[Page 26] A2:26:00000000  (Common for all)");
                Console.WriteLine($"[Page 27] A2:27:00000000  (Common for all)");
                Console.WriteLine($"[Page 2B] A2:2B:{pwd}      (Password - Common for all)\n");

                foreach (var character in characters)
                {
                    var (page36, page37) = EncryptCharacterId(uidHex, (uint)character.id);
                    Console.WriteLine($"ID {character.id,3}: {character.name,-25} ({character.world})");
                    Console.WriteLine($"        [Page 24] A2:24:{page36}");
                    Console.WriteLine($"        [Page 25] A2:25:{page37}");
                    Console.WriteLine();
                }
            }
            else
            {
                // Single character mode
                if (!uint.TryParse(input, out uint charId))
                {
                    Console.WriteLine("Error: Invalid character ID.");
                    return;
                }

                // Find character info
                var character = characters.FirstOrDefault(c => c.id == charId);
                string charInfo = character != null 
                    ? $"{character.name} ({character.world})" 
                    : $"Character ID {charId}";

                // Encrypt Character ID
                var (page36, page37) = EncryptCharacterId(uidHex, charId);

                // Output Formatting
                Console.WriteLine($"\n--- NFC COMMANDS FOR {charInfo.ToUpper()} ---");
                Console.WriteLine($"[Page 03] A2:03:E1 10 12 00");
                Console.WriteLine($"[Page 26] A2:26:00 00 00 00");
                Console.WriteLine($"[Page 27] A2:27:00 00 00 00");
                Console.WriteLine($"[Page 24] A2:24:{page36.Substring(0, 2)} {page36.Substring(2, 2)} {page36.Substring(4, 2)} {page36.Substring(6, 2)}");
                Console.WriteLine($"[Page 25] A2:25:{page37.Substring(0, 2)} {page37.Substring(2, 2)} {page37.Substring(4, 2)} {page37.Substring(6, 2)}");
                Console.WriteLine($"[Page 2B] A2:2B:{pwd.Substring(0, 2).Substring(0, 2)} {pwd.Substring(2, 2)} {pwd.Substring(4, 2)} {pwd.Substring(6, 2)}");
                Console.WriteLine("------------------------------------------");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static List<Character> LoadCharacterMap()
        {
            try
            {
                string jsonPath = "charactermap.json";
                if (!File.Exists(jsonPath))
                {
                    Console.WriteLine($"Warning: {jsonPath} not found in current directory.");
                    return new List<Character>();
                }

                string jsonContent = File.ReadAllText(jsonPath);
                var characters = JsonSerializer.Deserialize<List<Character>>(jsonContent);
                return characters ?? new List<Character>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading character map: {ex.Message}");
                return new List<Character>();
            }
        }

        static uint RotateRight(uint value, int count) => (value >> count) | (value << (32 - count));

        static string CalculatePassword(string uidHex)
        {
            byte[] uid = Enumerable.Range(0, 14).Where(x => x % 2 == 0)
                                   .Select(x => Convert.ToByte(uidHex.Substring(x, 2), 16)).ToArray();

            byte[] buffer = new byte[32];
            Buffer.BlockCopy(uid, 0, buffer, 0, 7);
            
            // Properly encode the copyright string and padding bytes
            // The string is 23 ASCII bytes + 2 padding bytes (0xAA, 0xAA)
            byte[] copyright = Encoding.ASCII.GetBytes("(c) Copyright LEGO 2014");
            byte[] padding = new byte[] { 0xAA, 0xAA };
            Buffer.BlockCopy(copyright, 0, buffer, 7, 23);
            Buffer.BlockCopy(padding, 0, buffer, 30, 2);

            uint n = 0;
            for (int i = 0; i < 32; i += 4)
            {
                uint chunk = BitConverter.ToUInt32(buffer, i);
                n = chunk + RotateRight(n, 10) + RotateRight(n, 25) - n;
            }
            return BitConverter.ToString(BitConverter.GetBytes(n)).Replace("-", "");
        }

        // Scramble function - generates one 32-bit key component
        static uint Scramble(byte[] uid, int cnt)
        {
            // Base buffer with magic bytes
            byte[] buffer = new byte[24];
            buffer[0] = 0xFF; buffer[1] = 0xFF; buffer[2] = 0xFF; buffer[3] = 0xFF;
            buffer[4] = 0xFF; buffer[5] = 0xFF; buffer[6] = 0xFF; buffer[7] = 0xB7;
            buffer[8] = 0xD5; buffer[9] = 0xD7; buffer[10] = 0xE6; buffer[11] = 0xE7;
            buffer[12] = 0xBA; buffer[13] = 0x3C; buffer[14] = 0xA8; buffer[15] = 0xD8;
            buffer[16] = 0x75; buffer[17] = 0x47; buffer[18] = 0x68; buffer[19] = 0xCF;
            buffer[20] = 0x23; buffer[21] = 0xE9; buffer[22] = 0xFE; buffer[23] = 0xAA;

            // Copy UID to beginning
            Array.Copy(uid, 0, buffer, 0, 7);
            
            // Set the marker byte at position (cnt * 4) - 1
            buffer[(cnt * 4) - 1] = 0xAA;

            // Hash calculation
            uint v2 = 0;
            for (int i = 0; i < cnt; i++)
            {
                uint v4 = RotateRight(v2, 25);
                uint v5 = RotateRight(v2, 10);
                uint b = BitConverter.ToUInt32(buffer, i * 4);
                v2 = b + v4 + v5 - v2;
            }

            return v2;
        }

        static (string, string) EncryptCharacterId(string uidHex, uint charId)
        {
            byte[] uid = Enumerable.Range(0, 14).Where(x => x % 2 == 0)
                                   .Select(x => Convert.ToByte(uidHex.Substring(x, 2), 16)).ToArray();

            // Generate 4 key components using scramble function
            uint[] k = new uint[4];
            k[0] = Scramble(uid, 3);
            k[1] = Scramble(uid, 4);
            k[2] = Scramble(uid, 5);
            k[3] = Scramble(uid, 6);

            // TEA Encryption
            uint v0 = charId, v1 = charId, delta = 0x9E3779B9, sum = 0;
            for (int i = 0; i < 32; i++)
            {
                sum += delta;
                v0 += ((v1 << 4) + k[0]) ^ (v1 + sum) ^ ((v1 >> 5) + k[1]);
                v1 += ((v0 << 4) + k[2]) ^ (v0 + sum) ^ ((v0 >> 5) + k[3]);
            }

            return (BitConverter.ToString(BitConverter.GetBytes(v0)).Replace("-", ""),
                    BitConverter.ToString(BitConverter.GetBytes(v1)).Replace("-", ""));
        }
    }
}
