<p align="center">
  <img src="assets/x12netcore-decal.png" alt="X12NetCore" width="280" />
</p>

# X12Parser (.NET 10.0)

A .NET 10.0 (`net10.0`) library and WinForms utility for parsing, inspecting, transforming, and serializing ANSI ASC X12 EDI payloads.

Originally forked from [Inteligenz/X12Parser](https://github.com/Inteligenz/X12Parser).

## Features

- **X12 ↔ XML ↔ X12 Round-Tripping**: Parse raw X12 EDI documents into strongly structured `Interchange` object models, serialize to XML, and transform XML back to X12 or HTML.
- **Large Library of Built-in Specifications (323 XML Specs)**: Ships with **323 embedded X12 specification files** in `src/X12Parser.Specifications/Resource/` covering ANSI X12 transaction sets across **4010**, **4050**, **5010**, and **5050**—including healthcare/HIPAA (`270`, `271`, `276`, `277`, `278`, `834`, `835`, `837`, `837D`, `837I`, `837P`), supply chain/logistics/finance (`810`, `820`, `850`, `855`, `856`, `860`, `940`, `945`), acknowledgments (`997`, `999`), and base segment dictionaries (`Ansi-4010Specification.xml`, `Ansi-5010Specification.xml`), plus custom specification support defined by `X12ParserSpecification.xsd`.
- **Specialized Specification Finders**: Includes `SpecificationFinder`, `DentalClaimSpecificationFinder`, and `InstitutionalClaimSpecificationFinder`.
- **Unbundling & Streaming**: Stream-based parsing via `X12StreamReader` and loop/transaction unbundling via `UnbundlingService`.
- **WinForms Workbench**: Includes `X12Parser.WinForms` for loading X12 files, parsing to XML, transforming XML back to X12, and viewing parser warnings interactively.

## Solution Structure

| Project | Target | Root Namespace | Description |
| :--- | :--- | :--- | :--- |
| `src/X12Parser.Parsing` | `net10.0` | `X12Parser.Parsing` | Core `X12Parser`, `X12StreamReader`, `UnbundlingService`, and `X12EdiParsingService` |
| `src/X12Parser.Shared` | `net10.0` | `X12Parser.Shared` | `Interchange`, loops, segments, elements, enumerations, and typed EDI models |
| `src/X12Parser.Specifications` | `net10.0` | `X12Parser.Specifications` | 323 embedded XML transaction/segment specs, XSD schema, and `ISpecificationFinder` implementations |
| `src/X12Parser.Transformations` | `net10.0` | `X12Parser.Transformations` | XSLT-based X12-XML-to-HTML and X12-XML-to-X12 transformation services |
| `src/X12Parser.WinForms` | `net10.0-windows` | `X12Parser.WinForms` | Desktop WinForms UI for testing X12 ↔ XML parsing and serialization |

## Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Build

```powershell
dotnet build X12Parser.sln
```

### Run the WinForms App

```powershell
dotnet run --project src/X12Parser.WinForms/X12Parser.WinForms.csproj
```

## Usage

### Parse an X12 Payload to XML

```csharp
using System.Text;
using X12Parser.Parsing;
using X12Parser.Shared.Models;

var parser = new X12Parser.Parsing.X12Parser();
using var stream = new MemoryStream(Encoding.UTF8.GetBytes(x12Content));

List<Interchange> interchanges = parser.ParseMultiple(stream);
string xml = interchanges[0].Serialize();
```

### Use a Specialized Specification Finder

```csharp
using X12Parser.Specifications.Finders;

var dentalParser = new X12Parser.Parsing.X12Parser(new DentalClaimSpecificationFinder());
var institutionalParser = new X12Parser.Parsing.X12Parser(new InstitutionalClaimSpecificationFinder());
```

### Serialize Back to X12

```csharp
// From an Interchange model
string x12FromModel = interchange.SerializeToX12(includeWhitespace: true);

// From XML
string x12FromXml = parser.TransformToX12(xml);
```

