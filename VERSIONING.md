# Versioning

> [<- Back to README](README.md)

The hub follows [Semantic Versioning](https://semver.org/). [`VERSION`](VERSION) holds the current version and Git tags add a `v`, such as `v2.3.0` or `v2.4.0-rc.1`.

- `MAJOR` breaks saved progress or settings, or changes how the hub is played.
- `MINOR` adds games or features.
- `PATCH` only has fixes.

## Publish a release

1. On `main`, set `VERSION` to the new version, such as `2.4.0`.
2. In the [changelog](CHANGELOG.md), rename `Unreleased` to the version with the date, add an empty `Unreleased` above it and update the links at the bottom.
3. Push that commit to the `release` branch.

The [release workflow](.github/workflows/release.yml) builds the game for Linux and Windows, creates the tag and publishes `GameHub-v<VERSION>-linux-x86_64.zip` and `GameHub-v<VERSION>-windows-x86_64.zip` on GitHub. A version with a suffix such as `-rc.1` becomes a pre-release. The workflow stops when the version is not valid or its tag exists. A published tag is never moved or reused.
