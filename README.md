# LEGO Dimensions Tag Generator

A comprehensive utility for generating NFC tag data for LEGO Dimensions game characters. This tool produces the cryptographic commands needed to program custom NFC tags that work with the LEGO Dimensions video game.

---

## Part 1: What is LEGO Dimensions and NFC Tags?

### LEGO Dimensions Overview

**LEGO Dimensions** is a toys-to-life video game released in 2015 that combines physical LEGO minifigures with interactive gameplay. Players place LEGO minifigures and vehicles onto a special USB-connected "Toy Pad" to bring them into the game world. The game features characters from numerous franchises including DC Comics, Lord of the Rings, The LEGO Movie, Doctor Who, Ghostbusters, and many more.

### How NFC Tags Work in LEGO Dimensions

Each official LEGO Dimensions minifigure contains an **NFC (Near Field Communication) tag** embedded in its base. These tags store encrypted data that identifies the character to the game console:

- **NFC Chip Type**: NTAG213 (180 bytes of user memory)
- **Unique Identification**: Each tag has a 7-byte UID (Unique Identifier) burned into the chip at manufacture
- **Character Data**: The character ID is encrypted using TEA (Tiny Encryption Algorithm) with keys derived from the tag's UID
- **Security**: LEGO implemented custom cryptography to link each character to its specific tag, preventing simple cloning

### Why Use Custom NFC Tags?

There are several legitimate reasons to create custom tags:

- **Backup**: Create backup tags for lost or damaged figures
- **Testing**: Developers or researchers studying the game's NFC implementation
- **Accessibility**: Create tags for characters you own but may be difficult to physically access
- **Preservation**: As official figures become rare or expensive, preserve game functionality

**Note**: This tool is for educational purposes and personal use. Please respect intellectual property rights and only create tags for characters you legitimately own.

---

## Part 2: How to Use the Utility

### Prerequisites

The utility requires:
- A tag's **UID** (7-byte unique identifier, 14 hexadecimal characters)
- A **Character ID** (numeric identifier for the desired character)

### Step-by-Step Usage

#### 1. Launch the Program

Run the application (see Part 4 for installation instructions). You'll see:

```
=== LEGO Dimensions Tag Generator (C#) ===
```

#### 2. Enter the Tag UID

When prompted, enter your NFC tag's UID as 14 hexadecimal characters:

```
Enter Tag UID (e.g., 5A241D4F054189): 5A241D4F054189
```

**How to get your tag's UID:**
- Use an NFC reader/writer device (like ACR122U, PN532, or smartphone with NFC app)
- Read the tag to display its UID
- The UID may be displayed with colons (e.g., `5A:24:1D:4F:05:41:89`) - the program accepts both formats

**Important**: The UID must be exactly 7 bytes (14 hex characters). Both formats work:
- With colons: `5A:24:1D:4F:05:41:89`
- Without colons: `5A241D4F054189`

#### 3. Choose Character Mode

You have two options:

**Option A: Generate Commands for a Single Character**

Enter the numeric Character ID when prompted:

```
Enter Character ID (or press Enter to show all): 1
```

Output:
```
--- NFC COMMANDS FOR BATMAN (DC COMICS) ---
[Page 03] A2:03:E1101200
[Page 26] A2:26:00000000
[Page 27] A2:27:00000000
[Page 24] A2:24:A7F3E8B2
[Page 25] A2:25:1C9A4F3D
[Page 2B] A2:2B:8E5A9C2F
------------------------------------------
```

**Option B: List All Available Characters**

Press Enter without typing a character ID:

```
Enter Character ID (or press Enter to show all): 
```

This displays NFC commands for every character in the database, organized by ID:

```
--- NFC COMMANDS FOR ALL CHARACTERS ---
[Page 03] A2:03:E1101200  (Common for all)
[Page 26] A2:26:00000000  (Common for all)
[Page 27] A2:27:00000000  (Common for all)
[Page 2B] A2:2B:8E5A9C2F  (Password - Common for all)

ID   1: Batman                   (DC Comics)
        [Page 24] A2:24:A7F3E8B2
        [Page 25] A2:25:1C9A4F3D

ID   2: Gandalf                  (Lord of the Rings)
        [Page 24] A2:24:F2B9C4E1
        [Page 25] A2:25:3D8A7F2C

... (continues for all characters)
```

### Character ID Reference

The utility includes a built-in character database (`charactermap.json`) with over 100 characters. Some popular examples:

| ID | Character | Franchise |
|----|-----------|-----------|
| 1 | Batman | DC Comics |
| 2 | Gandalf | Lord of the Rings |
| 3 | Wyldstyle | The LEGO Movie |
| 15 | The Doctor | Doctor Who |
| 21 | Homer | The Simpsons |
| 31 | Marty McFly | Back to the Future |
| 34 | Peter Venkman | Ghostbusters |
| 36 | Scooby Doo | Scooby-Doo |
| 40 | Superman | DC Comics |

For a complete list, run the program and press Enter at the Character ID prompt.

---

## Part 3: How to Program NFC Tags Using the Output

### Required Hardware

To write data to NFC tags, you need:

1. **NFC Reader/Writer** (one of):
   - **ACR122U** - USB NFC reader/writer (~$40, widely compatible)
   - **PN532** - Breakout board for Arduino/Raspberry Pi (~$10-15)
   - **Smartphone with NFC** - Some Android phones with apps like "NFC Tools" or "TagWriter"

2. **Blank NFC Tags**:
   - **Type**: NTAG213 (180 bytes)
   - **Form Factor**: 25mm round stickers, keychains, or cards
   - **Cost**: $0.50-$2.00 per tag in bulk

### Understanding the Output Commands

The program generates commands in this format:

```
[Page 24] A2:24:A7F3E8B2
```

Breaking down the command:
- **Page 24**: The memory page number (NTAG213 has pages 0-39)
- **A2**: NFC command code for "WRITE" operation
- **24**: Page address in hexadecimal
- **A7F3E8B2**: 4 bytes of data to write to that page

### Programming Instructions

#### Method 1: Using ACR122U with NFC Tools (Windows/Mac/Linux)

1. **Install Software**:
   - Download and install **libnfc** tools or **NFC Tools PC/SC**
   - Or use graphical tools like **NFC TagWriter by NXP**

2. **Connect Hardware**:
   - Plug in ACR122U reader via USB
   - Place blank NTAG213 tag on the reader

3. **Write Data Using Command Line** (libnfc):

```bash
# Read the tag UID first
nfc-list

# Write each page using the A2 command format
# For Page 03:
nfc-mfclassic w a u mycard.mfd

# Alternative: Use direct APDU commands
nfc-anticol
```

4. **Write Data Using GUI Tools**:
   - Open NFC TagWriter application
   - Select "Write Tags" → "Manual Write"
   - Enter page numbers and hex values from program output
   - Write each page sequentially (03, 24, 25, 26, 27, 2B)

#### Method 2: Using Android Smartphone

1. **Install App**:
   - **NFC Tools** (free, available on Google Play)
   - Or **TagWriter by NXP**

2. **Read UID**:
   - Open app, tap "Read"
   - Place tag near phone's NFC antenna (usually back of phone)
   - Note the UID shown

3. **Write Memory Pages**:
   - In NFC Tools, go to "Other" → "Memory Editor"
   - Select "Write" mode
   - Enter page addresses and data manually:
     - Page 3: `E1101200`
     - Page 36 (0x24): Character data from output
     - Page 37 (0x25): Character data from output
     - Page 38 (0x26): `00000000`
     - Page 39 (0x27): `00000000`
     - Page 43 (0x2B): Password data from output
   - Tap "Write" and hold tag to phone

#### Method 3: Using PN532 with Arduino

If using a PN532 module with Arduino:

1. **Hardware Setup**:
   - Connect PN532 to Arduino via I2C or SPI
   - Install **Adafruit PN532** library

2. **Arduino Code** (example):

```cpp
#include <Wire.h>
#include <Adafruit_PN532.h>

Adafruit_PN532 nfc(2, 3); // IRQ, RESET pins

void setup() {
  nfc.begin();
  nfc.SAMConfig();
}

void writeTag() {
  uint8_t page24[] = {0xA7, 0xF3, 0xE8, 0xB2}; // From program output
  nfc.mifareultralight_WritePage(24, page24);
  
  uint8_t page25[] = {0x1C, 0x9A, 0x4F, 0x3D};
  nfc.mifareultralight_WritePage(25, page25);
  
  // Continue for other pages...
}
```

### Writing Workflow

Follow this sequence for best results:

1. **Read UID**: Always read the tag first to get its UID
2. **Generate Commands**: Run this program with the UID
3. **Write Common Pages First**:
   - Page 03: `E1101200` (NDEF header)
   - Page 26: `00000000` (metadata)
   - Page 27: `00000000` (metadata)
4. **Write Character Data**:
   - Page 24: Encrypted character ID (first 4 bytes)
   - Page 25: Encrypted character ID (second 4 bytes)
5. **Write Password Last**:
   - Page 2B: Password derived from UID
6. **Verify**: Read the tag back to confirm data was written correctly
7. **Test**: Place tag on LEGO Dimensions Toy Pad and verify character appears in-game

### Common Issues and Solutions

**Problem**: Tag not recognized by game
- **Solution**: Verify all pages were written correctly, especially pages 24 and 25
- **Solution**: Ensure you used the correct UID when generating commands

**Problem**: "Write failed" error
- **Solution**: Tag may be locked - use a fresh, unlocked NTAG213
- **Solution**: Check reader connection and tag placement

**Problem**: Wrong character appears
- **Solution**: Verify you wrote the correct character's data to pages 24 and 25
- **Solution**: Re-run the generator with correct Character ID

---

## Part 4: How to Run the Program (No .NET Experience Required)

### Option A: Windows Pre-Built Release (Easiest)

If a pre-built release is available:

1. **Download**:
   - Download the latest `.zip` release file
   - Extract all files to a folder (e.g., `C:\LegoDimensions\`)

2. **Run**:
   - Double-click `Lego Dimensions NFC.exe`
   - The console window will open automatically
   - **Important**: The `charactermap.json` file must be in the same folder as the .exe

3. **Troubleshooting**:
   - If you see "Could not load charactermap.json", ensure the JSON file is in the same directory
   - If Windows SmartScreen appears, click "More info" → "Run anyway" (the program is safe)

### Option B: Build and Run From Source (All Platforms)

If you want to build from source or no pre-built release exists:

#### Step 1: Install .NET SDK

**Windows:**
1. Visit [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
2. Download **.NET 10.0 SDK** (or latest version)
3. Run the installer
4. Accept defaults and complete installation
5. Open Command Prompt and verify: `dotnet --version`

**macOS:**
1. Install via Homebrew: `brew install dotnet-sdk`
2. Or download from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
3. Verify: `dotnet --version`

**Linux (Ubuntu/Debian):**
```bash
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 10.0
export PATH=$PATH:$HOME/.dotnet
dotnet --version
```

#### Step 2: Download the Project

**If using Git:**
```bash
git clone <repository-url>
cd "Lego Dimensions NFC"
```

**Without Git:**
1. Download the project as a ZIP file
2. Extract to a folder
3. Open terminal/command prompt in that folder

#### Step 3: Build the Project

```bash
# Restore dependencies (first time only)
dotnet restore

# Build the project
dotnet build
```

You should see output ending with:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

#### Step 4: Run the Program

```bash
dotnet run
```

The program will start immediately in your terminal.

**Alternative - Run the compiled executable directly:**

Windows:
```bash
bin\Debug\net10.0\Lego2.exe
```

macOS/Linux:
```bash
./bin/Debug/net10.0/Lego2
```

#### Step 5: Verify Character Map

The `charactermap.json` file should be in the project root. If you see an error about missing character map:

1. Ensure `charactermap.json` is in the same folder as the source code
2. The program automatically copies it to the output directory during build
3. If missing, manually copy it to `bin/Debug/net10.0/`

### Option C: Using Visual Studio or VS Code (For Developers)

**Visual Studio 2022:**
1. Open `Lego2.slnx` solution file
2. Press **F5** to build and run with debugging
3. Or press **Ctrl+F5** to run without debugging

**Visual Studio Code:**
1. Open the project folder in VS Code
2. Install "C# Dev Kit" extension
3. Open terminal (Ctrl+`)
4. Run `dotnet run`

### Building for Distribution

To create a standalone executable that doesn't require .NET to be installed:

**Windows (self-contained):**
```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

Output: `bin\Release\net10.0\win-x64\publish\Lego2.exe`

**macOS (self-contained):**
```bash
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=true
```

**Linux (self-contained):**
```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=true
```

The resulting executable can be distributed to others without requiring .NET installation.

### System Requirements

- **OS**: Windows 10/11, macOS 10.15+, or Linux (Ubuntu 20.04+)
- **.NET Runtime**: 10.0 or later (if using pre-built release)
- **RAM**: 50 MB minimum
- **Disk Space**: 100 MB for .NET SDK (5 MB for runtime only)

---

## Technical Details

### Cryptographic Operations

This tool implements LEGO's proprietary NFC security:

1. **Password Generation**:
   - Combines tag UID with copyright string `(c) Copyright LEGO 2014`
   - Uses custom hash function with rotate-right operations
   - Produces 4-byte password unique to each tag

2. **Key Derivation**:
   - Generates 4 encryption keys using "scramble" function
   - Each key incorporates tag UID and magic constants
   - Uses rotate-right hash with 24-byte buffer

3. **TEA Encryption**:
   - Implements Tiny Encryption Algorithm (TEA)
   - 32 rounds of encryption
   - Character ID encrypted with UID-derived keys
   - Produces 8 bytes of ciphertext (pages 24-25)

### Security Considerations

- Each tag's UID is burned into hardware at manufacture (cannot be changed)
- Character data is cryptographically bound to specific UID
- Simple cloning won't work - encryption keys derived from source tag's UID
- To create working tag, you must generate data for target tag's specific UID

### NFC Memory Layout (NTAG213)

```
Page 00-02: UID and checksums (read-only)
Page 03:    NDEF header (E1101200)
Page 04-23: General storage (unused by LEGO Dimensions)
Page 24-25: Encrypted character ID (8 bytes)
Page 26-27: Metadata (00000000)
Page 28-2A: Reserved
Page 2B:    Password (4 bytes)
Page 2C-29: Reserved/Lock bytes
```

---

## Troubleshooting

### Program Issues

**"Error: Could not load charactermap.json"**
- Ensure `charactermap.json` is in the same folder as the executable
- Check file permissions (must be readable)
- Verify JSON syntax is valid

**"Error: UID must be 7 bytes"**
- UID must be exactly 14 hexadecimal characters
- Remove colons, spaces, or other separators (or let the program do it automatically)
- Valid example: `5A241D4F054189`

**Program closes immediately**
- Run from command prompt/terminal to see error messages
- Don't double-click - use `dotnet run` command

### Tag Writing Issues

**Tag not detected by reader**
- Ensure tag is NTAG213 type (not NTAG215, Mifare Classic, etc.)
- Check tag placement - NFC has ~2cm range
- Try different tag - some may be defective

**Game doesn't recognize tag**
- Verify exact UID was used to generate commands
- Confirm all pages written successfully
- Try reading tag back to verify data
- Check Toy Pad is working with official tags first

---

## License and Legal

This tool is provided for **educational and research purposes only**. 

- LEGO Dimensions is a trademark of The LEGO Group
- Character properties belong to their respective copyright holders
- This is an independent project, not affiliated with or endorsed by The LEGO Group or Warner Bros. Interactive Entertainment
- Users are responsible for compliance with local laws regarding NFC technology and intellectual property

**Recommended ethical usage:**
- Only create tags for characters you legitimately own
- Do not distribute or sell custom tags
- Respect intellectual property rights
- Support official LEGO products when possible

---

## Contributing

Contributions are welcome! Areas for improvement:

- Additional character IDs and franchise data
- GUI interface for easier use
- Direct NFC writing integration (ACR122U support)
- Cross-platform NFC writer tools
- Verification/testing utilities

---

## Credits

- Reverse engineering of LEGO Dimensions NFC protocol by the homebrew community
- TEA (Tiny Encryption Algorithm) by David Wheeler and Roger Needham
- Character database compiled from LEGO Dimensions game data

---

## Support

For issues, questions, or contributions:
- Check existing issues in the repository
- Create a new issue with detailed description
- Include .NET version, OS, and error messages

---

**Made with ❤️ for the LEGO Dimensions community**
