# Contributing

> [<- Back to README](README.md)

Bug fixes, tests, translations of the commands and documentation are welcome. For a new game or a large change, open an issue first so we can agree on it.

## Where to change things

- The rules, menus and screens of the games are in `Assets/Shared`. They have no engine reference, and the [Godot hub](https://github.com/UFeel-dev/ufeel-godot-game-hub) runs a copy, so update it with its `tools/update-shared.sh` when you change them.
- UFeel itself is in [ufeel](https://github.com/UFeel-dev/ufeel), and its Unity package in [ufeel-unity](https://github.com/UFeel-dev/ufeel-unity). `Packages/com.ufcorp.ufeel` is a submodule of it, moved to its latest commit with `git submodule update --remote Packages/com.ufcorp.ufeel`.
- For the rest, see [Architecture](ARCHITECTURE.md).

## Test your change

```sh
dotnet test tests/GameHub.Shared.Tests   # rules and screens of the games
dotnet build tests/GameHub.Shared.Lint   # analyzers, warnings are errors
python3 tests/coverage.py                # needs 95% of lines and 90% of branches
```

They need the .NET SDK 8 or later, without Unity. For everything else, open **Window > General > Test Runner** and run the play mode tests. They load every scene, walk through the doors and fail on any logged error.

To play a build without a camera, start it with `--ufeel-video <path>`. It plays an MJPEG `.avi` video instead.

To run the hub from a script, set `GAMEHUB_AUTOMATED=1`. The privacy screen, the startup check and the welcome screen are skipped, the game goes on without focus, and the mouse stays free.

Add a test for every bug you fix and every rule you add. Name it after the behavior it checks.

## Send it

1. Fork the repository and create a branch from `main`.
2. Run `pre-commit install` once. It formats the C# files you commit.
3. Keep each commit to one change, and follow [Conventional Commits](https://www.conventionalcommits.org/), such as `fix: stop the car while a panel is open`.
4. Commit the `.meta` file of every asset you add, and keep large files in Git LFS.
5. Update `Unreleased` in the [changelog](CHANGELOG.md) when players will notice the change.
6. Open a pull request that says what changed and why.

A pull request to `main` runs three workflows:

- **Lint**: C# formatting, analyzers on the shared code, workflows, the same ufeel version in the hub, package and adapter, and the `.meta` files.
- **Test**: the shared tests with their coverage. The play mode tests only run when the workflow is started by hand, so run them in Unity before you open the pull request.
- **Build**: the game for Linux and Windows. Pull requests from forks skip this build because the Unity credentials are unavailable. Lint and shared tests still run.

The play mode tests and the builds need the `UNITY_EMAIL` and `UNITY_PASSWORD` secrets.

Only add pictures, models, music and fonts whose license allows us to share them, and keep that license next to them. Your contribution is licensed under [Apache 2.0](LICENSE), like the rest of the project.
