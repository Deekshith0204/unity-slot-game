# Publish your project
1. Test the game and generate the genuine WebGL build in Unity.
2. On GitHub, create a new empty public repository called `unity-slot-game` (do not initialize with README, license or .gitignore).
3. In PowerShell inside this project folder, run the commands below. The ZIP includes the local .git directory so do not initialize another repository.

```powershell
git status
git log --oneline
git add Assets Packages ProjectSettings
git commit -m "Verify Unity scene and address import issues"
git add Build/WebGL
git commit -m "Add tested Unity WebGL build"
git remote add origin https://github.com/YOUR_USERNAME/unity-slot-game.git
git push -u origin main
```

Only commit actual changes; skip a commit if nothing changed. If Git requests an identity, set your own `git config user.name` and `git config user.email` in this project before committing. The initial source assembly commits are credited to Assignment scaffold; do not misrepresent them as your independent work. If a generated file exceeds GitHub's file limit, review Git LFS or your submission instructions before pushing. Submit the actual repository URL after verifying the remote contents and visibility.
