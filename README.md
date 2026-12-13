<p align="center">
  <img src="assets/x12netcore-decal.png" alt="X12NetCore" width="280" />
</p>


# X12Parser (.NET 10.0)

A .NET 10.0 (`net10.0`) library and WinForms utility for parsing, inspecting, transforming, and serializing ANSI ASC X12 EDI payloads.

Originally forked from [Inteligenz/X12Parser](https://github.com/Inteligenz/X12Parser)[cite: 1].

## Ecosystem & Downstream Usage

- **[SkiaMapper](https://github.com/apeiris/SkiaMapper)**: Uses `X12Parser` to parse raw X12 EDI payloads and automatically infer their structure to extract schemas for visual mapping.

## Features

- **X12 ↔ XML ↔ X12 Round-Tripping**: Parse raw X12 EDI documents into strongly structured `Interchange` object models, serialize to XML, and transform XML back to X12 or HTML.
- **Large Library of Built-in Specifications (323 XML Specs)**: Ships with **323 embedded X12 specification files** in `src/X12Parser.Specifications/Resource/` covering ANSI X12 transaction sets across **4010**, **4050**, **5010**, and **5050**—including healthcare/HIPAA (`270`, `271`, `276`, `277`, `278`, `834`, `835`, `837`, `837D`, `837I`, `837P`), supply chain/logistics/finance (`810`, `820`, `850`, `855`, `856`, `860`, `940`, `945`), acknowledgments (`997`, `999`), and base segment dictionaries (`Ansi-4010Specification.xml`, `Ansi-5010Specification.xml`), plus custom specification support defined by `X12ParserSpecification.xsd`.
- **Specialized Specification Finders**: Includes `SpecificationFinder`, `DentalClaimSpecificationFinder`, and `InstitutionalClaimSpecificationFinder`.
- **Unbundling & Streaming**: Stream-based parsing via `X12StreamReader` and loop/transaction unbundling via `UnbundlingService`.
- **WinForms Workbench**: Includes `X12Parser.WinForms` for loading X12 files, parsing to XML, transforming XML back to X12, and viewing parser warnings interactively[cite: 1].

## Solution Structure
![Architecture Diagram](https://github.com/apeiris/X12Parser/blob/master/assets/architecture.png)

![X12NetCore](https://raw.githubusercontent.com/apeiris/X12Parser/main/assets/architecture.png)
<p align="center">
  <img src="https://raw.githubusercontent.com/apeiris/X12Parser/main/assets/x12netcore-decal.png" alt="X12NetCore" width="280" />
</p>

## Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Build

```powershell
dotnet build X12Parser.sln