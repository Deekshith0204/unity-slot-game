using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Jackpot.Editor
{
    public static class SlotGameTools
    {
        [MenuItem("Jackpot/Build WebGL")]
        public static void BuildWebGL()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new InvalidOperationException("Install WebGL Build Support through Unity Hub first.");
            PlayerSettings.productName = "Jackpot Arcade";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            Directory.CreateDirectory("Build/WebGL");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { "Assets/Scenes/SlotMachine.unity" },
                locationPathName = "Build/WebGL", target = BuildTarget.WebGL, options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("WebGL build failed: " + report.summary.result);
            Debug.Log("WebGL build complete: Build/WebGL");
        }

        private sealed class FixedRandom : ISymbolRandom
        {
            public Symbol Next() => Symbol.Seven;
        }
        [MenuItem("Jackpot/Run rule checks")]
        public static void RunRuleChecks()
        {
            int wins = 0, total = 0;
            for (int a = 0; a < 4; a++)
                for (int b = 0; b < 4; b++)
                    for (int c = 0; c < 4; c++)
                    {
                        int p = SlotRules.Payout(new[] { (Symbol)a, (Symbol)b, (Symbol)c }, 10);
                        Require((p > 0) == (a == b && b == c), "Win condition");
                        if (p > 0) wins++;
                        total += p;
                    }
            Require(wins == 4 && total == 640, "Paytable and all 64 possible outcomes");
            var session = new SlotSession(new FixedRandom());
            Require(session.TrySpin(out var result) && session.Credits == 490, "Bet deduction");
            Require(!session.TrySpin(out _) && !session.SetBet(50) && !session.Reset(), "Spin lock");
            result[0] = Symbol.Bell; // Returned copy must not affect the pending payout.
            Require(session.CompleteSpin() == 250 && session.Credits == 740, "Settle once");
            Require(session.CompleteSpin() == 0 && session.Credits == 740, "No duplicate payout");
            Require(session.Reset() && session.Credits == 500, "Reset");
            Debug.Log("All Jackpot rule checks passed (64 combinations and session state).");
        }
        private static void Require(bool condition, string label)
        {
            if (!condition) throw new Exception("Rule check failed: " + label);
        }
    }
}
