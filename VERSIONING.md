# Versioning

> [<- Back to README](README.md)

The Game Hub follows [Semantic Versioning 2.0.0](https://semver.org/).

Versions use the format `MAJOR.MINOR.PATCH`:

* `MAJOR` versions break saved progress or settings, or change how the hub is played.
* `MINOR` versions add games or features.
* `PATCH` versions contain fixes.
* Pre-release versions use standard SemVer identifiers, such as `1.1.0-rc.1`.

Git tags use the `v` prefix, for example `v1.0.0` or `v1.1.0-rc.1`.

Published version tags are annotated and must not be moved or reused.

## Publishing a release

The current version is stored in the [`VERSION`](VERSION) file, without the `v` prefix.

1. Set `VERSION` to the new version on `main`, for example `1.1.0` or `1.1.0-rc.1`.
2. Push that commit to the `release` branch.

The [release workflow](.github/workflows/release.yml) builds the game for Linux and Windows, creates the annotated tag `v<VERSION>` on the pushed commit, and publishes a GitHub release with the builds as `GameHub-v<VERSION>-linux-x86_64.zip` and `GameHub-v<VERSION>-windows-x86_64.zip`. A version with a pre-release identifier is published as a pre-release. The workflow fails before building if `VERSION` is not a valid version or if its tag already exists.
