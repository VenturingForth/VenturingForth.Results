# Changelog

All notable changes to this project are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- `Error` describes a failure with a code, a description, an `ErrorType` and optional metadata (#TBC).
- `ErrorType` gives the category of an error: `Failure`, `Validation`, `NotFound`, `Conflict`, `Unauthorised`, `Forbidden` or `Unexpected` (#TBC).
- `Error` has a static factory method for each `ErrorType`, for example `Error.NotFound(code, description)` (#TBC).
- `ValidationError` collects several errors into one validation failure (#TBC).
- Errors compare by value. Equality ignores metadata, and `ValidationError` compares its errors in order (#TBC).
