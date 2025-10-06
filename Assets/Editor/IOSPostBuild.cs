/*
#if UNITY_IOS
 
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public static class IOSPostBuild
{
    // Runs after Unity finishes building the iOS Xcode project
    [PostProcessBuild]
    public static void OnPostProcessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target != BuildTarget.iOS)
            return;

        string projPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
        PBXProject proj = new PBXProject();
        proj.ReadFromFile(projPath);

        // Get the main app target and framework target
        string mainTarget = proj.GetUnityMainTargetGuid();
        string frameworkTarget = proj.GetUnityFrameworkTargetGuid();
        
        string teamId = "D4332P6TL5";

        // Apply signing to both main and framework targets
        proj.SetTeamId(mainTarget, teamId);
        proj.SetTeamId(frameworkTarget, teamId);

        // Enable automatic signing
        proj.SetBuildProperty(mainTarget, "CODE_SIGN_STYLE", "Automatic");
        proj.SetBuildProperty(frameworkTarget, "CODE_SIGN_STYLE", "Automatic");

        // Save changes
        proj.WriteToFile(projPath);

        // Update Info.plist
        string plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
        PlistDocument plist = new PlistDocument();
        plist.ReadFromFile(plistPath);
        plist.root.SetString("CFBundleIdentifier", "me.mcginley.spike");
        plist.WriteToFile(plistPath);
    }
}
#endif
*/
