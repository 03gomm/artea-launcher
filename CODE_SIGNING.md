# Code signing policy

**Launcher version 1.0.11 for game 1.0.10 uses a self-signed test certificate.** It is not publicly trusted. Do not install a root certificate or disable Windows security for this release. Artea Launcher is seeking eligibility for the free SignPath Foundation program. Approval has not been granted. The following credit applies only to future releases explicitly marked as signed through the program.

> Free code signing provided by [SignPath.io](https://signpath.io/), certificate by [SignPath Foundation](https://signpath.org/)

- Committer, reviewer and signing approver — [03gomm](https://github.com/03gomm), sole maintainer.
- The maintainer reviews outside contributions before merging, uses multi-factor authentication for GitHub and requires it for SignPath access. Each signing request requires manual approval.
- Only launcher binaries built from reviewed, tagged public sources are candidates for signing. Game files, runtime updates and upstream binaries are outside the request. Verify the version and product metadata and the build origin before approving.
- The RSA key in this repository is a public key for update verification. That mechanism is separate from Windows code signing.

[Privacy policy](PRIVACY.md) · [SignPath Foundation conditions](https://signpath.org/terms)
