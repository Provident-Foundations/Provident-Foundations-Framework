![Provident Foundations banner](PFBanner.png)

# Provident Foundations Framework

Provident Foundations Framework is a general-purpose .NET class library that provides reusable application abstractions, collections, utilities, I/O, logging, networking, validation, and security building blocks.

## Requirements

- .NET 11 SDK or later
- `net11.0` for the class library
- Windows x64 for the Windows Forms showcase application

The library project currently declares x64 as its platform target, while the demo targets `net11.0-windows`. Individual APIs are platform-specific when documented or annotated with a supported operating-system platform.

## Installation

Add the package to a .NET 11 application:

```console
dotnet add package Provident.Foundations
```

The package is also suitable for project-reference use:

```xml
<ProjectReference Include="path/to/Provident.Foundations.csproj" />
```

## Main areas

- **Application abstractions:** `DisposableObjectBase`, `PropertyAwareBase`, `ExceptionTrackingBase`, `BusinessBase`, repository contracts, operation results, and logging bases.
- **Collections and common types:** custom collections, names and addresses, date ranges, operation logs, phone numbers, and type resolution.
- **I/O:** safe binary readers and writers, binary serialization, text files, compression, file-type detection, and most-recently-used file providers.
- **Logging and networking:** structured and text log implementations plus TCP client/server event helpers.
- **Converters, extensions, and utilities:** safe value conversion, collection/date/string/number extensions, byte utilities, and console helpers.
- **Security:** AES and RSA providers, password-based Argon2id/AES-GCM encryption, secure memory types, key stores, and legacy compatibility for `SuperCrypt`.
- **Financial and domain helpers:** BIN rules and tables, U.S. state data, and validation messages.

## Namespace map

| Namespace | Purpose |
| --- | --- |
| `Provident.Foundations.Abstractions` | Disposable, property-aware, entity, business, and exception-tracking contracts and bases |
| `Provident.Foundations.Abstractions.Logging` | Logging contracts and structured-log bases |
| `Provident.Foundations.Abstractions.Repository` | Repository contracts and repository bases |
| `Provident.Foundations.Collections` | Specialized collection implementations |
| `Provident.Foundations.Common` | Shared value types and application helpers |
| `Provident.Foundations.Converters` | Value conversion implementations |
| `Provident.Foundations.Extensions` | Extension methods |
| `Provident.Foundations.IO` | File, compression, serialization, and binary I/O helpers |
| `Provident.Foundations.Logging` | Concrete logging implementations |
| `Provident.Foundations.Networking` | TCP networking event and client/server types |
| `Provident.Foundations.Security` | Cryptography, key stores, password protection, and secure memory |
| `Provident.Foundations.Utility` | General-purpose utility types |
| `Provident.Foundations.Validation` | Validation levels and messages |

## Password protection example

The recommended password-encryption API derives a key with Argon2id and encrypts with AES-256-GCM:

```csharp
using Provident.Foundations.Security;

byte[] plaintext = "Sensitive data"u8.ToArray();
char[] password = "use-a-long-random-password".ToCharArray();

var encryptor = new PasswordEncryptor();
byte[] encrypted = encryptor.Encrypt(plaintext, password);
byte[] decrypted = encryptor.Decrypt(encrypted, password);
```

Use an application-generated secret rather than a short or predictable password. Configure `PasswordEncryptionOptions` and `Argon2idLimits` in environments where untrusted data or constrained memory is possible. Wipe plaintext buffers and password buffers when they are no longer needed. The legacy `SuperCrypt` format is documented in `SECURITY.md` and remains readable for migration purposes, but legacy unauthenticated AES-CBC data is never written by the new format.

## Platform-specific behavior

- `RsaKeyStore` uses Windows CNG and is supported on Windows.
- Windows, macOS, and Linux file-type providers are selected by `FileTypeInfoCollection.LoadFileTypes()` for those operating systems.
- The Windows Forms demo requires Windows and is not a cross-platform application.

Other APIs may have platform-specific behavior documented on their types or members. Consult the generated XML documentation for parameter, return, exception, and platform details.

## Framework showcase demo

The Windows Forms MDI demo (`demo/Provident Foundations Framework Demo Application.csproj`) retains a text editor and opens a framework showcase dashboard. Its Showcase menu includes component and theme examples, customer and work-order workflows, invoices, payments, reports, service and logging catalogs, diagnostics, a data explorer, architecture guidance, and an application-builder preview.

Business records and logs in the demo are sample data held in memory for the lifetime of the process. The service catalog is illustrative and does not imply a configured dependency-injection container or external persistence.

## Building and testing

```console
dotnet build Provident.Foundations.csproj
dotnet test Tests/Provident.Foundations.Tests/Provident.Foundations.Tests.csproj
```

Debug and release builds check for XML documentation warnings. Public API documentation is generated with the assembly and packaged for API tooling.

## License and support

The library is provided under the MIT license in `License.txt`. Security reporting instructions are in `SECURITY.md`. Evaluate the library's suitability and threat model for your application before deployment.
