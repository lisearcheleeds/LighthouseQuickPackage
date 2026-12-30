# Lighthouse

A Unity application framework providing a structured scene management system, dialog stack, and a set of extensible runtime modules — built on [VContainer](https://github.com/hadashiA/VContainer) and [UniTask](https://github.com/Cysharp/UniTask).

---

## Repository

| Repository | Description |
|---|---|
| [Lighthouse](https://github.com/lisearcheleeds/Lighthouse) | Unity Architecture Framework |
| [LighthouseSample](https://github.com/lisearcheleeds/LighthouseSample) | Sample project demonstrating framework usage |
| [LighthouseQuickPackage](https://github.com/lisearcheleeds/LighthouseQuickPackage) | A pre-configured, empty project |

---

# Lighthouse QuickPackage

An empty project with Lighthouse, ready for your own scenes. Steps 1 to 5 of the [setup guide](https://github.com/lisearcheleeds/Lighthouse/blob/master/Docs/en/setup.md) are done, and it has a first scene and the module scene for dialogs.

Made with Unity 6000.3.14f1.

## Start

1. Clone this repository.
2. Replace `YourProduct` with the name of your product (see below).
3. Open the folder `Client` with Unity and press Play. The first scene shows "Welcome to the Lighthouse".
4. Add your own scenes: go on with [step 6](https://github.com/lisearcheleeds/Lighthouse/blob/master/Docs/en/setup/step6.md) of the guide.

### Replace `YourProduct`

The name is part of namespaces, classes, files and folders. Close Unity and run this in the folder of the repository. On Windows, use Git Bash.

```sh
NAME=MyGame
git grep -lI YourProduct -- Client | xargs perl -pi -e "s/YourProduct/$NAME/g"
git ls-files Client | grep YourProduct | while read -r f; do
  n="${f//YourProduct/$NAME}"
  mkdir -p "$(dirname "$n")" && git mv "$f" "$n"
done
find Client/Assets -type d -empty -delete
```

## What Is Already There

The scripts are the ones of the setup guide, so you can look up there what they do.

| Section of the guide | In this project |
|---|---|
| Steps 1 to 5 | Everything. The languages are `en`, `ja`, `ko` and `zh`, each with a font and an empty text file |
| 8-3 | `SceneGroupProvider`. Add every new main scene to `MainSceneGroupList` |
| 8-4 | `LaunchProcess`. The app starts with `FirstScene` |
| 8-5 | Play starts from `Launcher.unity`, whichever scene is open |
| 8-6 | `Assets/link.xml`. The app works with every Managed Stripping Level |
| 9-1, 9-3, 9-4 | The module scene `ScreenStack` |

These are not in the guide:

- `YourProductSceneManager`: inject `IYourProductSceneManager` instead of `ISceneManager`. It reboots the app after a transition that has failed.
- `YourProductCanvasMainSceneBase`, `YourProductCanvasModuleSceneBase` and `YourProductScreenStackBase`: the base classes for main scenes, module scenes and dialogs, with animations, input layers and the Back action. Select them as the base class when you generate a scene or a dialog.
- `ButtonRxExtensions`: `SubscribeOnClick` of a `Button` ignores more clicks for 300 milliseconds.

---

## Author

**Lise** — [GitHub](https://github.com/lisearcheleeds) / [X](https://x.com/archeleeds)

---

## License

This project is licensed under the [MIT License](LICENSE).
