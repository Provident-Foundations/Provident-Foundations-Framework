# Security Policy

## Supported Versions

Security fixes are provided for the latest 11.98.x release of `Provident.Foundations`.

| Version | Supported          |
| ------- | ------------------ |
| 11.98.x | :white_check_mark: |
| < 11.98 | :x:                |

## Reporting a Vulnerability

Please report vulnerabilities privately through GitHub's private vulnerability reporting
("Report a vulnerability" on the repository's Security tab) rather than in a public issue.
Include the affected version, a description of the issue and, if possible, a minimal reproduction.

Reports are acknowledged as soon as possible and you will be updated once the report has been
assessed. Accepted reports are fixed in the next release and credited unless you ask otherwise.

## Legacy cryptography

`SuperCrypt` encrypts with `PasswordEncryptor` (Argon2id + AES-256-GCM). Its decryption also reads the
legacy unauthenticated AES-CBC format with fixed-salt PBKDF2 key derivation that older versions wrote, so
existing data stays readable. The legacy format is never written; re-encrypt legacy data by decrypting it
and encrypting it again.