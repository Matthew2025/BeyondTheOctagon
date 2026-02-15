// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class BeyondTheOctagon : ModuleRules
{
	public BeyondTheOctagon(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"BeyondTheOctagon",
			"BeyondTheOctagon/Variant_Platforming",
			"BeyondTheOctagon/Variant_Platforming/Animation",
			"BeyondTheOctagon/Variant_Combat",
			"BeyondTheOctagon/Variant_Combat/AI",
			"BeyondTheOctagon/Variant_Combat/Animation",
			"BeyondTheOctagon/Variant_Combat/Gameplay",
			"BeyondTheOctagon/Variant_Combat/Interfaces",
			"BeyondTheOctagon/Variant_Combat/UI",
			"BeyondTheOctagon/Variant_SideScrolling",
			"BeyondTheOctagon/Variant_SideScrolling/AI",
			"BeyondTheOctagon/Variant_SideScrolling/Gameplay",
			"BeyondTheOctagon/Variant_SideScrolling/Interfaces",
			"BeyondTheOctagon/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
